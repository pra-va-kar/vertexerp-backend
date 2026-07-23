using Amazon.S3;
using VertexERP.API;
using VertexERP.API.AutomapperConfig;
using VertexERP.Common.Response;
using VertexERP.Domain;
using VertexERP.Domain.Entities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Text;
using VertexERP.Service.AwsService;
using VertexERP.API.Attributes;
using Microsoft.AspNetCore.Mvc.Controllers;
using VertexERP.Service.RealTimeCommunication;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Policy;
using Microsoft.Extensions.FileProviders;
using OfficeOpenXml;
using VertexERP.Service.RevokedToken;

public static class Program
{
    static DateTime startTime = DateTime.Now;
    static DateTime endTime;
    public static async Task Main(string[] args)
    {
        try
        {
            // For EPPlus package (Used for Excels)
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var builder = WebApplication.CreateBuilder(args);
            var sourceFolder = FileHelper.GetSourceFolder();

            string destinationFolder = AppContext.BaseDirectory;
            
            if (!string.IsNullOrEmpty(sourceFolder) && Directory.Exists(sourceFolder))
            {
                Directory.CreateDirectory(destinationFolder);
                FileHelper.CopyFilesRecursively(sourceFolder, destinationFolder);
                Console.WriteLine("Files copied successfully.");
            }
            else
            {
                Console.WriteLine("Source folder does not exist.");
            }
            builder.Services.AddDefaultAWSOptions(builder.Configuration.GetAWSOptions());
            builder.Services.Configure<AwsConfiguration>(builder.Configuration.GetSection("AwsConfiguration"));
            builder.Services.AddAWSService<IAmazonS3>();
            builder.Services.AddDefaultAWSOptions(builder.Configuration.GetAWSOptions());
            builder.Services.AddSignalR();
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", builder =>
                    builder.AllowAnyMethod()
                     .AllowAnyHeader()
                     .SetIsOriginAllowed(origin => true)
                     .AllowCredentials());
            });

            // Adding Auto Mapper
            builder.Services.AddAutoMapper(typeof(MappingProfile));

            builder.Services.AddControllers(options =>
            {
                options.Filters.Add<ValidateModelAttribute>();
            }).
            ConfigureApiBehaviorOptions(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            //Add support to logging with SERILOG
            builder.Host.UseSerilog((context, configuration) =>
                configuration.ReadFrom.Configuration(context.Configuration));

            builder.Services.AddAuthorization();

            // Add services to the container.
            builder.Services.AddDbContext<VertexERPDbContext>(opts => opts.UseSqlServer(builder.Configuration.GetConnectionString(ApplicationConstants.DefaultConnection), options =>
            {
                options.CommandTimeout(600); // Set command timeout to 60 seconds (or adjust as needed)
                options.MigrationsAssembly("VertexERP.Domain");
            }));

            var serviceProvider = builder.Services.BuildServiceProvider();
            var dbContext = serviceProvider.GetRequiredService<VertexERPDbContext>();

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequiredUniqueChars = 1;
            })
            .AddEntityFrameworkStores<VertexERPDbContext>()
            .AddDefaultTokenProviders();

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })

            // Adding Jwt Bearer
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["JWT:ValidAudience"],
                    ValidIssuer = builder.Configuration["JWT:ValidIssuer"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Secret"])),
                    ValidateLifetime = true, // Enable lifetime validation
                };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        try
                        {
                            var authHeader = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();

                            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                            {
                                var token = authHeader.Substring("Bearer ".Length).Trim();

                                var revokedTokenService = context.HttpContext.RequestServices.GetRequiredService<IRevokedTokenService>();

                                bool isRevoked = await revokedTokenService.IsTokenRevoked(token);

                                if (isRevoked)
                                {
                                    context.Fail("This token has been revoked.");
                                }
                            }
                            else
                            {
                                context.Fail("No bearer token found in Authorization header.");
                            }
                        }
                        catch (Exception ex)
                        {
                            context.Fail($"An error occurred while validating the token: {ex.Message}");
                        }
                    }
                };
            });

            // Adding Swagger
            builder.Services.AddSwaggerGen(option =>
            {
                option.EnableAnnotations();
                option.SwaggerDoc("v1", new OpenApiInfo { Title = "VertexERP API", Version = "v1" });
                option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please enter a valid token",
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    BearerFormat = "JWT",
                    Scheme = "Bearer"
                });
                option.TagActionsBy(api =>
                {
                    if (api.GroupName != null)
                    {
                        return new[] { api.GroupName };
                    }
                    if (api.ActionDescriptor is ControllerActionDescriptor controllerActionDescriptor)
                    {
                        return new[] { controllerActionDescriptor.ControllerName };
                    }
                    throw new InvalidOperationException("Unable to determine tag for endpoint.");
                });
                option.DocInclusionPredicate((name, api) => true);

                option.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type=ReferenceType.SecurityScheme,
                                Id="Bearer"
                            }
                        },
                        new string[]{}
                    }
                });
            });
            // Auto register dependencies
            builder.RegisterServiceLayerDI();

            var app = builder.Build();

            app.UseSwagger();
            app.UseSwaggerUI(async o =>
            {
                o.SwaggerEndpoint("/swagger/v1/swagger.json", "VertexERP API v1");

                // Introduce a delay of 2 seconds (2000 milliseconds)
                await Task.Delay(2000);

                o.InjectJavascript("/swagger/custom-collapse.js");
            });


            app.UseHttpsRedirection();


            app.UseCors("CorsPolicy");
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseExceptionHandleMiddleware();
            app.UseStaticFiles();
            app.MapControllers();
            
            //app.UseMiddleware<CheckRevokedTokenMiddleware>();
            app.UseSerilogRequestLogging();
            endTime = DateTime.Now;
            app.MapHub<RealTimeCommunicationHub>("/notification").RequireAuthorization();
            app.Run();
        }
        catch (Exception ex)
        {
            Console.WriteLine("An unhandled exception occurred during application startup");
            Console.WriteLine(ex.ToString());
        }
    }

    public static TimeSpan GetUpTime()
    {
        return (DateTime.Now - endTime);
    }

    public static TimeSpan GetRestartTime()
    {
        TimeSpan restartTime = startTime - endTime;
        return restartTime;
    }
}