using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using MimeKit.Cryptography;
using Org.BouncyCastle.Utilities.Net;
using System;
using System.Data;
using System.Net;
using System.Net.Mail;
using System.Transactions;
using VertexERP.Common.Attributes;
using VertexERP.Common.Response;
using VertexERP.Domain;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.AwsService;
using VertexERP.Service.EmailService;
using VertexERP.Service.Vacancy;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using OfficeOpenXml;
using System.ComponentModel.DataAnnotations;
namespace VertexERP.Service.EmployeeService
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IDesignationRepository _designationRepository;
        private readonly IProvinceRepository _provinceRepository;
        private readonly IDistrictRepository _districtRepository;
        private readonly ILocalLevelRepository _localLevelRepository;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly IEmailSender _emailSender;
        private readonly IGenderRepository _genderRepository;
        private readonly IEmployeeFileRepository _employeeFileRepository;
        private readonly IEmployeeAddressRepository _employeeAddressRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly string _connectionString;
        private readonly ISupervisorRepository _supervisorRepository;
        private readonly IAwsService _awsService;
        private readonly IWorkShiftRepository _workShiftRepository;
        private readonly IAssetRequestRepository _assetRequestRepository;
        private readonly VertexERPDbContext _vertexERPDbContext;
        private readonly IReferenceMaterialRepository _referenceMaterialRepository;
        private readonly INotificationRepository _notificationRepository;
        public EmployeeService(
            IEmployeeRepository employeeRepository,
            IDesignationRepository designationRepository,
            IProvinceRepository provinceRepository,
            IDistrictRepository districtRepository,
            ILocalLevelRepository localLevelRepository,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IEmployeeAddressRepository employeeAddressRepository,
            IGenderRepository genderRepository,
            IConfiguration configuration,
            IEmailSender emailSender,
            IEmployeeFileRepository employeeFileRepository,
            IDepartmentRepository departmentRepository,
            IMapper mapper,
            ISupervisorRepository supervisorRepository,
            IAwsService awsService,
            IWorkShiftRepository workShiftRepository,
            IAssetRequestRepository assetRequestRepository,
            VertexERPDbContext vertexERPDbContext,
            IReferenceMaterialRepository referenceMaterialRepository,
            INotificationRepository notificationRepository)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
            _employeeRepository = employeeRepository;
            _designationRepository = designationRepository;
            _provinceRepository = provinceRepository;
            _districtRepository = districtRepository;
            _localLevelRepository = localLevelRepository;
            _mapper = mapper;
            _userManager = userManager;
            _roleManager = roleManager;
            _employeeAddressRepository = employeeAddressRepository;
            _configuration = configuration;
            _emailSender = emailSender;
            _departmentRepository = departmentRepository;
            _genderRepository = genderRepository;
            _employeeFileRepository = employeeFileRepository;
            _supervisorRepository = supervisorRepository;
            _awsService = awsService;
            _workShiftRepository = workShiftRepository;
            _assetRequestRepository = assetRequestRepository;
            _vertexERPDbContext = vertexERPDbContext;
            _referenceMaterialRepository = referenceMaterialRepository;
            _notificationRepository = notificationRepository;
        }
        public async Task DeleteUser(ApplicationUser user)
        {
            await _userManager.DeleteAsync(user);
        }

        public async Task RegisterEmployeeAsync(RegisterEmployeeDto dto, List<string> errors, string loggedInUserId)
        {
            try
            {

                var designation = await _designationRepository.GetById(dto.DesignationId);
                if (designation == null)
                {
                    AddError(errors, "Invalid Designation ID");
                    return;
                }
                if (dto.WorkshiftId != null)
                {
                    var workshift = await _workShiftRepository.GetById(dto.WorkshiftId.Value);
                    if (workshift == null)
                    {
                        AddError(errors, "Invalid Workshift Id");
                        return;
                    }
                }
                var department = await _departmentRepository.GetById(dto.DepartmentId);
                if (department == null)
                {
                    AddError(errors, "Invalid Department ID");
                    return;
                }
                var gender = await _genderRepository.GetById(dto.GenderId);
                if (gender == null)
                {
                    AddError(errors, "Invalid Gender ID");
                    return;
                }
                if (dto.PhoneNumber.Length > 15)
                {
                    AddError(errors, "Phone Number should be less than 15 digits.");
                    return;
                }
                foreach (var addressDto in dto.Addresses)
                {
                    if (!await ValidateAddressAsync(addressDto, errors))
                        return;
                }
                var userExists = await _userManager.FindByEmailAsync(dto.Email);
                if (userExists != null)
                {
                    AddError(errors, "User already exists!");
                    return;
                }
                var createApplicationUser = new CreateApplicationUserDto()
                {
                    FullName = dto.FullName,
                    Email = dto.Email,
                    PhoneNumber = dto.PhoneNumber,
                };
                var user = CreateApplicationUser(createApplicationUser);

                var password = GenerateRandomPassword(_userManager);
                var result = await _userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    errors.AddRange(result.Errors.Select(e => e.Description));
                    return;
                }
                var role = await _roleManager.FindByIdAsync(dto.RoleId);
                var addToRoleResult = await _userManager.AddToRoleAsync(user, role.Name);
                if (!addToRoleResult.Succeeded)
                {
                    await _userManager.DeleteAsync(user);
                    errors.AddRange(addToRoleResult.Errors.Select(e => e.Description));
                    throw new Exception("Failed to add user to role");
                }

                var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
                user.PasswordResetToken = resetToken;
                await _userManager.UpdateAsync(user);
                var welcomeEmailDto = new SendWelcomeEmailDto
                {
                    Email = dto.Email,
                    FullName = dto.FullName,
                    ClientUrl = dto.ClientUrl
                };
                SendWelcomeEmailAsync(welcomeEmailDto, user, password);
                SendReferenceMaterialEmailAsync(welcomeEmailDto);
                await SendReferenceMaterialNotification(user, dto.DepartmentId);
                var employee = _mapper.Map<Employee>(dto);
                employee.Designation = designation;
                employee.UserId = user.Id;
                employee.CreatedOn = DateTimeOffset.Now;
                employee.CreatedBy = loggedInUserId;
                employee.ReviewDate = dto.ReviewDate;
                employee.BankAccountName = dto.BankAccountHolderName;
                employee.DateOfJoining = dto.JoiningDate;
                await _employeeRepository.Create(employee);
                await _employeeRepository.SaveChanges();
                await HandleEmployeeFilesAsync(dto, employee);
                foreach (var addressDto in dto.Addresses)
                {
                    var address = await CreateEmployeeAddressAsync(addressDto, employee.Id);
                    if (address != null)
                    {
                        await _employeeAddressRepository.Create(address);
                        await _employeeAddressRepository.SaveChanges();
                    }
                }
                if (dto.SupervisorId != null)
                {
                    var supervisor = new Supervisor
                    {
                        EmployeeId = employee.Id,
                        SupervisorId = dto.SupervisorId.Value
                    };
                    await _supervisorRepository.Create(supervisor);
                    await _supervisorRepository.SaveChanges();
                }
            }
            catch (Exception e)
            {
                errors.Add(e.Message);

            }
        }
        public async Task HandleEmployeeFilesAsync(RegisterEmployeeDto dto, Employee employee)
        {
            if (dto.CitizenshipFrontFile != null)
                await UploadEmployeeFileAsync(dto.CitizenshipFrontFile, EmployeeFileType.CitizenshipFront, employee.Id);
            if (dto.CitizenshipBackFile != null)
                await UploadEmployeeFileAsync(dto.CitizenshipBackFile, EmployeeFileType.CitizenshipBack, employee.Id);
            if (dto.PanCardFrontFile != null)
                await UploadEmployeeFileAsync(dto.PanCardFrontFile, EmployeeFileType.PANCardFront, employee.Id);
            if (dto.PanCardBackFile != null)
                await UploadEmployeeFileAsync(dto.PanCardBackFile, EmployeeFileType.PANCardBack, employee.Id);
            if (dto.NationalCardFrontFile != null)
                await UploadEmployeeFileAsync(dto.NationalCardFrontFile, EmployeeFileType.NationalIdCardFront, employee.Id);
            if (dto.NationalCardBackFile != null)
                await UploadEmployeeFileAsync(dto.NationalCardBackFile, EmployeeFileType.NationalIdCardBack, employee.Id);
            if (dto.Photo != null)
                await UploadEmployeeFileAsync(dto.Photo, EmployeeFileType.Photo, employee.Id);
        }
        private async Task UploadEmployeeFileAsync(IFormFile file, EmployeeFileType fileType, int employeeId)
        {
            if (file != null)
            {
                var employeeFile = new EmployeeFiles();
                var s3BucketFilepath = "EmployeeFiles/" + Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
                var uploadResponse = await _awsService.UploadFileAsync(file, s3BucketFilepath);
                employeeFile.FilePath = s3BucketFilepath;
                employeeFile.FileType = fileType;
                employeeFile.EmployeeId = employeeId;

                await _employeeFileRepository.Create(employeeFile);
                await _employeeFileRepository.SaveChanges();
            }
        }




        private void AddError(List<string> errors, string message)
        {
            errors.Add(message);
        }

        private async Task<bool> ValidateAddressAsync(EmployeeAddressDto addressDto, List<string> errors)
        {
            if (addressDto.LocalLevelId != null)
            {
                var localLevel = await _localLevelRepository.GetById(addressDto.LocalLevelId.Value);
                if (localLevel == null)
                {
                    AddError(errors, "Invalid Local Level ID");
                    return false;
                }

            }

            if (addressDto.DistrictId != null)
            {
                var district = await _districtRepository.GetById(addressDto.DistrictId.Value);
                if (district == null)
                {
                    AddError(errors, "Invalid District ID");
                    return false;
                }
            }

            if (addressDto.ProvinceId != null)
            {
                var province = await _provinceRepository.GetById(addressDto.ProvinceId.Value);
                if (province == null)
                {
                    AddError(errors, "Invalid Province ID");
                    return false;
                }
            }



            return true;
        }

        private ApplicationUser CreateApplicationUser(CreateApplicationUserDto dto)
        {
            return new ApplicationUser
            {
                SecurityStamp = Guid.NewGuid().ToString(),
                UserName = dto.Email,
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumberConfirmed = true,
                EmailConfirmed = true,
                PhoneNumber = dto.PhoneNumber,
                HasTempPasswordChanged = false,
                PasswordResetTokenSentAt = DateTimeOffset.UtcNow
            };
        }


        private void SendWelcomeEmailAsync(SendWelcomeEmailDto dto, ApplicationUser user, string password)
        {
            var encodedPassword = System.Net.WebUtility.UrlEncode(user.PasswordResetToken);
            var subject = "Welcome to Vertex - Account Successfully Created!";
            var body = $@"<html>
                <body style='font-family: Arial, sans-serif; background-color: #f4f4f4; padding: 40px;'>
                    <div style='max-width: 800px; margin: 0 auto; padding: 40px; background-color: #ffffff; border: 1px solid #ddd; border-radius: 8px;'>
                        <h1 style='color: #333; font-size: 32px; margin-bottom: 20px;'>Welcome, {dto.FullName}!</h1>
                        <p style='font-size: 20px; color: #555; line-height: 1.6;'>Your account has been successfully created. We are excited to have you on board!</p>
                        <p style='font-size: 20px; color: #555; line-height: 1.6;'>Here are your account details:</p>
                        <ul style='font-size: 20px; color: #555; list-style: none; padding: 0; margin-bottom: 30px;'>
                            <li style='margin-bottom: 10px;'><strong>Email:</strong> {dto.Email}</li>
                            <li><strong>Temporary Password:</strong> {password}</li>
                        </ul>
                        <p style='font-size: 20px; color: #555; line-height: 1.6;'>To set your permanent password and access your account, please click the button below:</p>
                        <p style='text-align: center; margin-top: 30px; margin-bottom: 40px;'>
                            <a href='{dto.ClientUrl ?? _configuration["EmailSettings:FrontEndApplicationUrl"]}?token={encodedPassword}&Id={user.Id}' 
                               style='display: inline-block; padding: 18px 30px; font-size: 24px; color: #fff; background-color: #007bff; text-decoration: none; border-radius: 6px; font-weight: bold;'>
                               Set Your Password and Log In
                            </a>
                        </p>
                        <p style='font-size: 20px; color: #555; line-height: 1.6;'>If you didn’t create this account, please ignore this email.</p>
                        <p style='font-size: 20px; color: #555; line-height: 1.6;'>Thank you for joining us!</p>
                        <p style='font-size: 20px; color: #555; line-height: 1.6;'>Best Regards,<br/><strong>Vertex Special Technologies</strong></p>
                    </div>
                </body>
                </html>";

            var message = new Message(new List<string> { dto.Email }, subject, body, null);
            _ = Task.Run(() => _emailSender.SendEmailAsync(message));
        }

        private async Task<EmployeeAddress> CreateEmployeeAddressAsync(EmployeeAddressDto addressDto, int employeeId)
        {
            var address = _mapper.Map<EmployeeAddress>(addressDto);
            if (addressDto.LocalLevelId != null)
            {
                var localLevel = await _localLevelRepository.GetById(addressDto.LocalLevelId.Value);
                address.LocalLevel = localLevel;
            }
            if (addressDto.DistrictId != null)
            {
                var district = await _districtRepository.GetById(addressDto.DistrictId.Value);
                address.District = district;
            }
            if (addressDto.ProvinceId != null)
            {
                var province = await _provinceRepository.GetById(addressDto.ProvinceId.Value);
                address.Province = province;
            }
            address.EmployeeId = employeeId;
            return address;
        }

        public async Task UpdateEmployeeAsync(HRUpdateEmployeeDto dto, List<string> errors, string loggedInUserId)
        {
            var userExists = await _userManager.FindByIdAsync(dto.Id);
            await UserValidation(dto, errors, userExists);
            if (errors.Any())
            {
                return;
            }
            var loggedInUser = await _userManager.FindByIdAsync(loggedInUserId);
            var loggedInUserRole = (await _userManager.GetRolesAsync(loggedInUser)).FirstOrDefault();
            if (loggedInUserRole == RoleHelper.HR)
            {
                using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    var employee = (await _employeeRepository.FindByCondition(e => e.UserId == dto.Id)).FirstOrDefault();
                    if (employee == null)
                    {
                        errors.Add("Employee not found.");
                        return;
                    }
                    var supervisor = (await _supervisorRepository.FindByCondition(s => s.EmployeeId == employee.Id)).FirstOrDefault();
                    if (dto.SupervisorId != null)
                    {
                        if (supervisor != null)
                        {
                            supervisor.SupervisorId = dto.SupervisorId.Value;
                            supervisor.UpdatedBy = loggedInUserId;
                            supervisor.UpdatedOn = DateTimeOffset.Now;
                            await _supervisorRepository.Update(supervisor);
                            await _supervisorRepository.SaveChanges();
                        }
                    }
                    if (!string.IsNullOrEmpty(dto.RoleId))
                    {
                        var existingRoles = await _userManager.GetRolesAsync(userExists);
                        var result = await _userManager.RemoveFromRolesAsync(userExists, existingRoles);
                        var role = await _roleManager.FindByIdAsync(dto.RoleId);
                        if (role == null)
                        {
                            errors.Add("Role not found.");
                            return;
                        }
                        var addToRoleResult = await _userManager.AddToRoleAsync(userExists, role.Name);
                    }
                    userExists.FullName = dto.FullName ?? userExists.FullName;
                    employee.DateOfJoining = dto.JoiningDate ?? employee.DateOfJoining;
                    employee.EmployeeType = dto.EmployeeType ?? employee.EmployeeType;
                    employee.DesignationId = dto.DesignationId ?? employee.DesignationId;
                    employee.DepartmentId = dto.DepartmentId ?? employee.DepartmentId;
                    employee.BankAccountNumber = dto.BankAccountNumber ?? employee.BankAccountNumber;
                    employee.BankBranch = dto.BankBranch ?? employee.BankBranch;
                    employee.BankName = dto.BankName ?? employee.BankName;
                    employee.WorkshiftId = dto.WorkshiftId ?? employee.WorkshiftId;
                    employee.BankAccountName = dto.BankAccountHolderName ?? employee.BankAccountName;
                    employee.UpdatedOn = DateTimeOffset.Now;
                    employee.UpdatedBy = loggedInUserId;
                    employee.JobDescription = dto.JobDescription ?? employee.JobDescription;
                    await _userManager.UpdateAsync(userExists);
                    await _employeeRepository.Update(employee);
                    await _employeeRepository.SaveChanges();
                    scope.Complete();
                    return;
                }
            }
            else
            {
                errors.Add("Invalid Role.");
                return;
            }
        }

        public async Task UpdateMyDetails(SelfUpdateDTO updateDTO, string loggedInUserId)
        {
            var userExists = await _userManager.FindByIdAsync(loggedInUserId) ?? throw new Exception("User doesnot exist.");
            var employee = (await _employeeRepository.FindByCondition(e => e.UserId == loggedInUserId)).FirstOrDefault() ?? throw new Exception("Invalid User.");
            var employeeFiles = (await _employeeFileRepository.FindByCondition(ef => ef.EmployeeId == employee.Id)).ToList();
            using (var transaction = _vertexERPDbContext.Database.BeginTransaction())
            {
                try
                {
                    userExists.PhoneNumber = string.IsNullOrEmpty(updateDTO.PhoneNumber) ? null : updateDTO.PhoneNumber;
                    employee.DateOfBirth = updateDTO.DateOfBirth;
                    employee.BloodGroup = updateDTO.BloodGroup;
                    employee.EmergencyContactNumber = updateDTO.EmergencyContactNumber;
                    employee.EmergencyContactPerson = string.IsNullOrEmpty(updateDTO.EmergencyContactPerson) ? null : updateDTO.EmergencyContactPerson;
                    employee.PanCardNumber = string.IsNullOrEmpty(updateDTO.PanCardNumber) ? null : updateDTO.PanCardNumber;
                    employee.NationalCardNumber = string.IsNullOrEmpty(updateDTO.NationalCardNumber) ? null : updateDTO.NationalCardNumber;
                    employee.CitizenshipNumber = string.IsNullOrEmpty(updateDTO.CitizenshipNumber) ? null : updateDTO.CitizenshipNumber;
                    await UpdateEmployeeFilesAsync(updateDTO, employee);
                    await _userManager.UpdateAsync(userExists);
                    await _employeeRepository.Update(employee);
                    await _employeeRepository.SaveChanges();
                    if (updateDTO.Addresses.Any())
                    {
                        var addresses = (await _employeeAddressRepository.FindByCondition(ea => ea.EmployeeId == employee.Id));
                        _employeeAddressRepository.DeleteRange(addresses);
                        var updatedAddresses = new List<EmployeeAddress>();
                        foreach (var addressDto in updateDTO.Addresses)
                        {
                            var address = await CreateEmployeeAddressAsync(addressDto, employee.Id);
                            if (address != null)
                            {
                                updatedAddresses.Add(address);

                            }
                        }
                        await _employeeAddressRepository.AddRange(updatedAddresses);
                        await _employeeAddressRepository.SaveChanges();
                    }
                    transaction.Commit();
                    return;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw ex;
                }
            }
        }
        public async Task UpdateEmployeeFilesAsync(SelfUpdateDTO dto, Employee employee)
        {
            if (dto.CitizenshipFrontFile != null)
                await UploadEmployeeFileAsyncForUpdate(dto.CitizenshipFrontFile, EmployeeFileType.CitizenshipFront, employee.Id);
            if (dto.CitizenshipBackFile != null)
                await UploadEmployeeFileAsyncForUpdate(dto.CitizenshipBackFile, EmployeeFileType.CitizenshipBack, employee.Id);
            if (dto.PanCardFrontFile != null)
                await UploadEmployeeFileAsyncForUpdate(dto.PanCardFrontFile, EmployeeFileType.PANCardFront, employee.Id);
            if (dto.PanCardBackFile != null)
                await UploadEmployeeFileAsyncForUpdate(dto.PanCardBackFile, EmployeeFileType.PANCardBack, employee.Id);
            if (dto.NationalCardFrontFile != null)
                await UploadEmployeeFileAsyncForUpdate(dto.NationalCardFrontFile, EmployeeFileType.NationalIdCardFront, employee.Id);
            if (dto.NationalCardBackFile != null)
                await UploadEmployeeFileAsyncForUpdate(dto.NationalCardBackFile, EmployeeFileType.NationalIdCardBack, employee.Id);
        }
        private async Task UploadEmployeeFileAsyncForUpdate(IFormFile file, EmployeeFileType fileType, int employeeId)
        {
            if (file != null)
            {
                var employeeFile = (await _employeeFileRepository.FindByCondition(ef => ef.EmployeeId == employeeId && ef.FileType == fileType)).FirstOrDefault();
                var s3BucketFilepath = "EmployeeFiles/" + Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
                var uploadResponse = await _awsService.UploadFileAsync(file, s3BucketFilepath);
                if (employeeFile == null)
                {
                    var newfile = new EmployeeFiles
                    {
                        EmployeeId = employeeId,
                        FilePath = s3BucketFilepath,
                        FileType = fileType,
                        CreatedOn = DateTimeOffset.Now
                    };
                    await _employeeFileRepository.Create(newfile);
                }
                else
                {
                    employeeFile.FilePath = s3BucketFilepath;
                    employeeFile.CreatedOn = DateTimeOffset.Now;
                    await _employeeFileRepository.Update(employeeFile);
                }
                await _employeeFileRepository.SaveChanges();
            }
        }
        private async Task UserValidation(HRUpdateEmployeeDto dto, List<string> errors, ApplicationUser userExists)
        {
            if (userExists == null)
            {
                AddError(errors, "User doesn't exist!");
                return;
            }
            if (userExists.IsActive == false)
            {
                AddError(errors, "User doesn't exist!");
                return;
            }
            if (dto.DesignationId.HasValue)
            {
                var designation = await _designationRepository.GetById(dto.DesignationId.Value);
                if (designation == null)
                {
                    AddError(errors, "Invalid Designation ID");
                    return;
                }
            }
            if (dto.DepartmentId.HasValue)
            {
                var department = await _departmentRepository.GetById(dto.DepartmentId.Value);
                if (department == null)
                {
                    AddError(errors, "Invalid Department ID");
                    return;
                }
            }
            if (dto.SupervisorId.HasValue)
            {
                var supervisorExists = (await _employeeRepository.FindByCondition(e => e.Id == dto.SupervisorId)).FirstOrDefault();
                if (supervisorExists == null)
                {
                    AddError(errors, "Supervisor Department ID");
                    return;
                }
            }
        }

        public async Task DeleteEmployeeAsync(string id, List<string> errors)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null || user.IsActive == false)
            {
                AddError(errors, "User doesn't exist!");
                return;
            }
            user.IsActive = false;
            await _userManager.UpdateAsync(user);
        }
        public async Task<EmployeeDetailResponseDto> GetEmployees(
          string filterQuery = null,
          int pageSize = 10,
          int pageCount = 1
            )
        {
            var employeeResponses = await _employeeRepository.GetEmployeesAsync(filterQuery, pageSize, pageCount);
            return employeeResponses;
        }

        public async Task<EmployeeDetailedDto?> GetEmployeeDetailsAsync(int id, List<string> errors)
        {
            //var user = await _userManager.FindByIdAsync(id);
            var employeeDomain = (await _employeeRepository.FindByCondition(e => e.Id == id))
                .Include(e => e.User)
                .Include(employees => employees.Department)
                   .Include(employees => employees.Designation)
                   .Include(employees => employees.EmployeeFiles)
                   .Include(employees => employees.EmployeeAddresses)
                        .ThenInclude(addresses => addresses.District)
                   .Include(employees => employees.EmployeeAddresses)
                        .ThenInclude(addresses => addresses.Province)
                    .Include(employees => employees.EmployeeAddresses)
                        .ThenInclude(addresses => addresses.LocalLevel)
                   .Include(employees => employees.Gender)
                   .Include(employees => employees.User)
                   .Include(employees => employees.Workshift)
                .FirstOrDefault();
            var user = employeeDomain.User;
            if (employeeDomain == null || user == null || user.IsActive == false)
            {
                AddError(errors, "Employee doesn't exist!");
                return null;
            }

            var employeeDto = _mapper.Map<EmployeeDetailedDto>(employeeDomain);
            employeeDto.Files = (await Task.WhenAll(employeeDomain.EmployeeFiles.Select(async item => new EmployeeFileDetailedDto
            {
                FilePath = await _awsService.GetDocumentUrl(item.FilePath),
                FileType = item.FileType,
                FileTypeName = item.FileType.ToString(),
            }))).ToList();

            employeeDto.Address = employeeDomain.EmployeeAddresses.Select(item => new EmployeeAddressDetailedDto
            {
                DistrictId = item.DistrictId,
                LocalLevelId = item.LocalLevelId,
                ProvinceId = item.ProvinceId,
                DistrictName = item.District.DistrictName,
                LocalLevelName = item.LocalLevel.LocalLevelName,
                ProvinceName = item.Province.Name,
                Street = item.Street,
                AddressType = item.AddressType,
                AddressTypeName = item.AddressType.ToString(),
                HouseNumber = item.HouseNumber
            }).ToList();
            var supervisorDetails = (await _supervisorRepository.FindByCondition(s => s.EmployeeId == id)).Include(s => s.Employee).ThenInclude(s => s.User).FirstOrDefault();
            employeeDto.SupervisorId = supervisorDetails?.SupervisorId ?? null;
            employeeDto.SupervisorName = supervisorDetails?.Employee.User.FullName ?? null;
            var role = (await _userManager.GetRolesAsync(user)).First();
            var roleId = await _roleManager.FindByNameAsync(role);
            employeeDto.RoleId = roleId.Id;
            employeeDto.Role = role;
            employeeDto.UserId = user.Id;
            employeeDto.FullName = user.FullName;
            employeeDto.Email = user.Email;
            employeeDto.PhoneNumber = user.PhoneNumber;
            employeeDto.GenderType = employeeDomain.Gender.Type ?? null;
            employeeDto.EmployeeId = employeeDomain.Id;
            employeeDto.BankAccountHolderName = employeeDomain.BankAccountName;
            if (employeeDomain.Department != null)
                employeeDto.DepartmentName = employeeDomain.Department.DepartmentName;
            if (employeeDomain.Designation != null)
                employeeDto.DesignationType = employeeDomain.Designation.Type ?? null;
            if (employeeDomain.Workshift != null)
                employeeDto.WorkShiftType = employeeDomain.Workshift.Name ?? null;
            employeeDto.BloodGroupName = employeeDomain.BloodGroup.ToString();
            employeeDto.JobDescription = employeeDomain.JobDescription;
            return employeeDto;
        }
        public async Task<List<EmployeeDropDownDto>> GetEmployeeDropDownAsync()
        {
            var employee = await (await _employeeRepository.FindAll()).Include(e => e.Designation).Include(e => e.User).Where(e => e.User.IsActive).ToListAsync();
            List<EmployeeDropDownDto> employeeDropDownDtos = new List<EmployeeDropDownDto>();
            employeeDropDownDtos = employee.Select(emp => new EmployeeDropDownDto
            {
                EmployeeId = emp.Id,
                EmployeeName = emp.User.FullName,
                DesignationName = emp.Designation.Type.ToString()
            }).ToList();
            return employeeDropDownDtos;
        }
        private string GenerateRandomPassword(UserManager<ApplicationUser> userManager)
        {
            var options = userManager.Options.Password;
            var randomChars = new[]
            {
                "ABCDEFGHJKLMNOPQRSTUVWXYZ",    // Uppercase
                "abcdefghijklmnopqrstuvwxyz",    // Lowercase
                "0123456789",                    // Digits
                "!@#$%^&*?-_=+"                  // Special characters
            };
            var rand = new Random();
            var passwordChars = new List<char>();

            if (options.RequireUppercase)
                passwordChars.Add(randomChars[0][rand.Next(randomChars[0].Length)]);

            if (options.RequireLowercase)
                passwordChars.Add(randomChars[1][rand.Next(randomChars[1].Length)]);

            if (options.RequireDigit)
                passwordChars.Add(randomChars[2][rand.Next(randomChars[2].Length)]);

            if (options.RequireNonAlphanumeric)
                passwordChars.Add(randomChars[3][rand.Next(randomChars[3].Length)]);

            while (passwordChars.Count < options.RequiredLength)
            {
                var rcs = randomChars[rand.Next(randomChars.Length)];
                passwordChars.Add(rcs[rand.Next(rcs.Length)]);
            }

            return new string(passwordChars.OrderBy(_ => rand.Next()).ToArray());
        }

        public async Task<int> GetEmployeeIdByUserId(string userId)
        {
            var employee = (await _employeeRepository.FindByCondition(e => e.UserId == userId)).FirstOrDefault();
            return employee.Id;
        }

        public async Task<string> EmployeeOffBoarding(int employeeId)
        {
            var employeeDetail = (await _employeeRepository.FindByCondition(e => e.Id == employeeId)).FirstOrDefault() ?? throw new Exception("Employee not found.");
            var userDetail = await _userManager.FindByIdAsync(employeeDetail.UserId) ?? throw new Exception("User not found.");
            if (userDetail.IsActive == false)
            {
                throw new Exception("Employee already off-boarded.");
            }
            var assetRequsetedDetails = (await _assetRequestRepository.FindByCondition(ar => ar.RequestedBy == employeeDetail.UserId && ar.Status == AssetRequestStatus.Approved && ar.Quantity > 0))
                .Include(ar => ar.Asset)
                .Where(ar => ar.Asset.Type == AssetType.Fix)
                .Count();
            if (assetRequsetedDetails == 0)
            {
                userDetail.IsActive = false;
                await _userManager.UpdateAsync(userDetail);
                employeeDetail.UpdatedOn = DateTimeOffset.Now;
                return "Employee off-boarded successfully.";
            }
            throw new Exception("Assets still assigned to the employee.");
        }

        public async Task<List<UnreturnedAssetsDTO>> GetUnreturnedAssets(int employeeId)
        {
            var employeeDetail = (await _employeeRepository.FindByCondition(e => e.Id == employeeId)).FirstOrDefault() ?? throw new Exception("Employee not found.");
            var assetRequsetedDetails = (await _assetRequestRepository.FindByCondition(ar => ar.RequestedBy == employeeDetail.UserId && ar.Status == AssetRequestStatus.Approved && ar.Quantity > 0))
                .Include(ar => ar.Asset)
                .Where(ar => ar.Asset.Type == AssetType.Fix || ar.Asset.Type == AssetType.Service)
                .ToList();
            return assetRequsetedDetails.Select(ar => new UnreturnedAssetsDTO
            {
                AssetId = ar.AssetId,
                AssetName = ar.Asset.Name,
                Description = ar.Asset.Description,
                Quantity = ar.Quantity,
                Type = Enum.GetName(typeof(AssetType), ar.Asset.Type),
                RequestedOn = ar.RequestedOn,
                Approver = ar.Approver,
                ApprovedOn = ar.ApprovedOn,
                Approvalremarks = ar.ApprovalRemarks
            }).ToList();
        }

        public async Task<PagedList<OffBoardedEmployeeDTO>> GetOffBoardedEmployees(int? employeeId, BaseFilter filter)
        {
            var employeeDetail = (await _employeeRepository.FindByCondition(e => employeeId == null || e.Id == employeeId))
                    .Include(e => e.User).Where(e => !e.User.IsActive)
                    .Include(e => e.Designation)
                    .Include(e => e.Department)
                    .AsQueryable();
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var searchTerm = filter.SearchTerm.ToLower();
                employeeDetail = employeeDetail.Where(x =>
                    x.User.FullName.ToLower().Contains(searchTerm) ||
                    x.Department.DepartmentName.ToLower().Contains(searchTerm) ||
                    x.Designation.Type.ToLower().Contains(searchTerm)
                );
            }
            int recordsTotal = await employeeDetail.CountAsync();
            var pagedEmployeeDetails = employeeDetail
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .AsEnumerable()
                .Select(e => new OffBoardedEmployeeDTO
                {
                    Name = e.User.FullName,
                    Department = e.Department.DepartmentName,
                    Designation = e.Designation.Type,
                    OffBoardingDate = e.UpdatedOn.HasValue ? DateOnly.FromDateTime(e.UpdatedOn.Value.DateTime) : null
                }).ToList();
            return new PagedList<OffBoardedEmployeeDTO>(pagedEmployeeDetails, recordsTotal, filter.PageNumber, filter.PageSize);
        }

        public async Task DeleteEmployeeFile(EmployeeFileType fileType, string loggedInUserId)
        {
            var employee = (await _employeeRepository.FindByCondition(e => e.UserId == loggedInUserId)).FirstOrDefault() ?? throw new Exception("Employee not found.");
            var employeeFile = (await _employeeFileRepository.FindByCondition(ef => ef.EmployeeId == employee.Id && ef.FileType == fileType)).FirstOrDefault() ?? throw new Exception("File not found.");
            await _employeeFileRepository.Delete(employeeFile);
            await _employeeFileRepository.SaveChanges();
            return;
        }

        public async Task BulkAddEmployee(BulkAddEmployeeRequestDto requestDto, List<string> errors, string loggedInUserId)
        {

            using var stream = new MemoryStream();
            await requestDto.ExcelFile.CopyToAsync(stream);
            using var package = new ExcelPackage(stream);
            var worksheet = package.Workbook.Worksheets[0];
            List<string> expectedHeaders;
            try
            {
                expectedHeaders = GetExpectedHeadersFromTemplate();
            }
            catch (Exception ex)
            {
                errors.Add($"Failed to load template headers: {ex.Message}");
                return;
            }

            if (!ValidateExcelHeaders(worksheet, expectedHeaders, errors))
                return;
            List<BulkAddEmployeeDto> employeesToAdd = new();
            List<BulkAddEmployeeDto> employeesToUpdate = new();

            for (var row = 2; row <= worksheet.Dimension.End.Row; row++)
            {
                await ProcessEmployeeRow(worksheet, row, errors, employeesToAdd, employeesToUpdate);
            }

            if (errors.Any()) return;

            await using var transaction = await _vertexERPDbContext.Database.BeginTransactionAsync();
            try
            {
                await AddEmployeesAsync(employeesToAdd, loggedInUserId);
                await UpdateEmployeesAsync(employeesToUpdate, loggedInUserId);
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                errors.Add($"Transaction failed: {ex.Message}");
            }
        }


        private string GetCellValue(ExcelWorksheet worksheet, int row, int col)
    => worksheet.Cells[row, col].Text.Trim();

        private T? ParseEnum<T>(ExcelWorksheet worksheet, int row, int col, List<string> errors) where T : struct
        {
            var value = GetCellValue(worksheet, row, col);
            if (string.IsNullOrEmpty(value)) return null;

            if (Enum.TryParse<T>(value, true, out var result)) return result;

            errors.Add($"Invalid {typeof(T).Name} value: '{value}'");
            return null;
        }

        private DateOnly? ParseDate(ExcelWorksheet worksheet, int row, int col, List<string> errors)
        {
            var cell = worksheet.Cells[row, col];
            try
            {
                if (cell.Value == null) return null;

                if (cell.Value is DateTime dt)
                {
                    return DateOnly.FromDateTime(dt);
                }

                var cellText = cell.Text?.Trim();

                if (DateOnly.TryParse(cellText, out var parsedDate))
                {
                    return parsedDate;
                }

                errors.Add($"Invalid date format in column {col}: '{cellText}'");
                return null;
            }
            catch (Exception ex)
            {
                errors.Add($"Error parsing date in column {col}: {ex.Message}");
                return null;
            }
        }


        private DateOnly ParseDateRequired(ExcelWorksheet worksheet, int row, int col, List<string> errors)
        {
            var date = ParseDate(worksheet, row, col, errors);
            if (!date.HasValue)
            {
                errors.Add($"Required date missing in column {col}");
                return default;
            }
            return date.Value;
        }

        private int? ParseInt(ExcelWorksheet worksheet, int row, int col, List<string> errors)
        {
            var value = GetCellValue(worksheet, row, col);
            if (string.IsNullOrEmpty(value)) return null;

            if (int.TryParse(value, out var result)) return result;

            errors.Add($"Invalid integer value: '{value}'");
            return null;
        }
        private List<string> GetExpectedHeadersFromTemplate()
        {
            var templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Employee", "BulkAddEmployeeTemplate.xlsx");

            if (!System.IO.File.Exists(templatePath))
                throw new FileNotFoundException("Template file not found.", templatePath);

            using var stream = new FileStream(templatePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var package = new ExcelPackage(stream);
            var worksheet = package.Workbook.Worksheets[0];
            var headers = new List<string>();

            for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
            {
                var header = worksheet.Cells[1, col].Text?.Trim();
                headers.Add(header);
            }

            return headers;
        }
        private async Task AddEmployeesAsync(List<BulkAddEmployeeDto> employeesToAdd, string loggedInUserId)
        {
            foreach (var dto in employeesToAdd)
            {
                var createApplicationUser = new CreateApplicationUserDto
                {
                    FullName = dto.FullName,
                    Email = dto.Email,
                    PhoneNumber = dto.PhoneNumber,
                };
                var user = CreateApplicationUser(createApplicationUser);
                var password = GenerateRandomPassword(_userManager);

                var createResult = await _userManager.CreateAsync(user, password);
                if (!createResult.Succeeded)
                    throw new Exception($"User creation failed: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");

                var role = await _roleManager.FindByIdAsync(dto.RoleId);
                var roleResult = await _userManager.AddToRoleAsync(user, role.Name);
                if (!roleResult.Succeeded)
                {
                    await _userManager.DeleteAsync(user);
                    throw new Exception($"Role assignment failed: {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");
                }

                var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
                user.PasswordResetToken = resetToken;
                await _userManager.UpdateAsync(user);

                var welcomeEmailDto = new SendWelcomeEmailDto
                {
                    Email = dto.Email,
                    FullName = dto.FullName,
                    ClientUrl = dto.ClientUrl,
                };
                SendWelcomeEmailAsync(welcomeEmailDto, user, password);
                SendReferenceMaterialEmailAsync(welcomeEmailDto);
                await SendReferenceMaterialNotification(user, dto.DepartmentId);
                var employee = _mapper.Map<Employee>(dto);
                employee.UserId = user.Id;
                employee.DesignationId = dto.DesignationId;
                employee.CreatedBy = loggedInUserId;
                employee.CreatedOn = DateTimeOffset.Now;

                await _vertexERPDbContext.Employees.AddAsync(employee);
                await _vertexERPDbContext.SaveChangesAsync();

                if (dto.SupervisorId.HasValue)
                {
                    var supervisor = new Supervisor
                    {
                        EmployeeId = employee.Id,
                        SupervisorId = dto.SupervisorId.Value
                    };
                    await _vertexERPDbContext.Supervisors.AddAsync(supervisor);
                    await _vertexERPDbContext.SaveChangesAsync();
                }
            }
        }
        private async Task UpdateEmployeesAsync(List<BulkAddEmployeeDto> employeesToUpdate, string loggedInUserId)
        {
            foreach (var dto in employeesToUpdate)
            {
                var existingUser = await _userManager.FindByEmailAsync(dto.Email);
                if (existingUser == null)
                    throw new Exception($"User with email {dto.Email} not found for update.");

                existingUser.FullName = dto.FullName;
                existingUser.PhoneNumber = dto.PhoneNumber;

                var updateUserResult = await _userManager.UpdateAsync(existingUser);
                if (!updateUserResult.Succeeded)
                    throw new Exception($"User update failed: {string.Join(", ", updateUserResult.Errors.Select(e => e.Description))}");

                var employee = await _vertexERPDbContext.Employees.FirstOrDefaultAsync(e => e.UserId == existingUser.Id);
                if (employee == null)
                    throw new Exception($"Employee not found for user {existingUser.Email}");

                employee.DateOfJoining = dto.JoiningDate;
                employee.EmployeeType = dto.EmployeeType ?? employee.EmployeeType;
                employee.BankAccountNumber = dto.BankAccountNumber ?? employee.BankAccountNumber;
                employee.BankBranch = dto.BankBranch ?? employee.BankBranch;
                employee.BankName = dto.BankName ?? employee.BankName;
                employee.BankAccountName = dto.BankAccountHolderName ?? employee.BankAccountName;
                employee.UpdatedOn = DateTimeOffset.Now;
                employee.UpdatedBy = loggedInUserId;
                employee.JobDescription = dto.JobDescription ?? employee.JobDescription;
                employee.ReviewDate = dto.ReviewDate;
                employee.LeaveCount = dto.LeaveCount ?? employee.LeaveCount;
                employee.CitizenshipNumber = dto.CitizenshipNumber ?? employee.CitizenshipNumber;
                employee.NationalCardNumber = dto.NationalCardNumber ?? employee.NationalCardNumber;
                employee.PanCardNumber = dto.PanCardNumber ?? employee.PanCardNumber;
                employee.GenderId = dto.GenderId;
                employee.DepartmentId = dto.DepartmentId;
                employee.DesignationId = dto.DesignationId;
                employee.WorkshiftId = dto.WorkshiftId ?? employee.WorkshiftId;
                employee.EmergencyContactNumber = dto.EmergencyContactNumber ?? employee.EmergencyContactNumber;
                employee.EmergencyContactPerson = dto.EmergencyContactPerson ?? employee.EmergencyContactPerson;
                employee.BloodGroup = dto.BloodGroup ?? employee.BloodGroup;
                employee.DateOfBirth = dto.DateOfBirth ?? employee.DateOfBirth;

                _vertexERPDbContext.Employees.Update(employee);

                if (dto.SupervisorId.HasValue)
                {
                    var supervisorEntry = await _vertexERPDbContext.Supervisors.FirstOrDefaultAsync(s => s.EmployeeId == employee.Id);
                    if (supervisorEntry != null)
                    {
                        supervisorEntry.SupervisorId = dto.SupervisorId.Value;
                        _vertexERPDbContext.Supervisors.Update(supervisorEntry);
                    }
                    else
                    {
                        var newSupervisor = new Supervisor
                        {
                            EmployeeId = employee.Id,
                            SupervisorId = dto.SupervisorId.Value
                        };
                        await _vertexERPDbContext.Supervisors.AddAsync(newSupervisor);
                    }
                }

                await _vertexERPDbContext.SaveChangesAsync();
            }
        }
        private bool ValidateExcelHeaders(ExcelWorksheet worksheet, List<string> expectedHeaders, List<string> errors)
        {
            for (int col = 1; col <= expectedHeaders.Count; col++)
            {
                var actualHeader = worksheet.Cells[1, col].Text?.Trim();
                if (!string.Equals(actualHeader, expectedHeaders[col - 1], StringComparison.OrdinalIgnoreCase))
                {
                    errors.Add($"Column {col} header mismatch. Expected: '{expectedHeaders[col - 1]}', Found: '{actualHeader}'");
                }
            }

            // Check for extra columns
            if (worksheet.Dimension.End.Column > expectedHeaders.Count)
            {
                errors.Add("Uploaded file contains more columns than expected.");
            }

            return !errors.Any();
        }
        public async Task ProcessEmployeeRow(ExcelWorksheet worksheet, int row, List<string> errors,
            List<BulkAddEmployeeDto> employeesToAdd, List<BulkAddEmployeeDto> employeesToUpdate)
        {
            var rowErrors = new List<string>();
            var dto = new BulkAddEmployeeDto();

            try
            {
                // Parse fields
                dto.FullName = GetCellValue(worksheet, row, 1);
                dto.DateOfBirth = ParseDate(worksheet, row, 2, rowErrors);
                dto.BloodGroup = ParseEnum<BloodGroup>(worksheet, row, 3, rowErrors);
                dto.PhoneNumber = GetCellValue(worksheet, row, 4);
                dto.Email = GetCellValue(worksheet, row, 5);
                var overwrite = GetCellValue(worksheet, row, 27);

                if (dto.PhoneNumber.Length > 15)
                    rowErrors.Add("Phone number should be less than 15 digits.");

                var existingUser = await _userManager.FindByEmailAsync(dto.Email);
                if (existingUser != null && overwrite != "T")
                    rowErrors.Add($"User with the email {dto.Email} already exists.");

                var roleName = GetCellValue(worksheet, row, 6);
                var role = await _roleManager.FindByNameAsync(roleName);
                if (role == null)
                    rowErrors.Add($"Role '{roleName}' doesn't exist.");
                else
                    dto.RoleId = role.Id;

                dto.EmergencyContactNumber = GetCellValue(worksheet, row, 7);
                dto.EmergencyContactPerson = GetCellValue(worksheet, row, 8);

                var department = await _vertexERPDbContext.Department
                    .FirstOrDefaultAsync(d => d.DepartmentName.ToLower() == GetCellValue(worksheet, row, 9).ToLower());
                if (department == null)
                    rowErrors.Add("Invalid Department.");
                else
                    dto.DepartmentId = department.Id;

                var workshiftName = GetCellValue(worksheet, row, 10);
                if (!string.IsNullOrWhiteSpace(workshiftName))
                {
                    var workshift = await _vertexERPDbContext.Workshifts
                        .FirstOrDefaultAsync(w => w.Name.ToLower() == workshiftName.ToLower());
                    if (workshift == null)
                        rowErrors.Add($"Workshift '{workshiftName}' not found.");
                    else
                        dto.WorkshiftId = workshift.Id;
                }

                var designation = await _vertexERPDbContext.Designations
                    .FirstOrDefaultAsync(d => d.Type.ToLower() == GetCellValue(worksheet, row, 11).ToLower());
                if (designation == null)
                    rowErrors.Add("Invalid Designation.");
                else
                    dto.DesignationId = designation.Id;

                var gender = await _vertexERPDbContext.Genders
                    .FirstOrDefaultAsync(g => g.Type.ToLower() == GetCellValue(worksheet, row, 12).ToLower());
                if (gender == null)
                    rowErrors.Add("Invalid Gender.");
                else
                    dto.GenderId = gender.Id;

                dto.PanCardNumber = GetCellValue(worksheet, row, 13);
                dto.NationalCardNumber = GetCellValue(worksheet, row, 14);
                dto.CitizenshipNumber = GetCellValue(worksheet, row, 15);
                dto.LeaveCount = ParseInt(worksheet, row, 16, rowErrors);
                dto.EmployeeType = ParseEnum<EmployeeType>(worksheet, row, 17, rowErrors);
                dto.ClientUrl = GetCellValue(worksheet, row, 18);
                dto.BankName = GetCellValue(worksheet, row, 19);
                dto.BankAccountNumber = GetCellValue(worksheet, row, 20);
                dto.BankBranch = GetCellValue(worksheet, row, 21);
                dto.BankAccountHolderName = GetCellValue(worksheet, row, 22);
                dto.ReviewDate = ParseDateRequired(worksheet, row, 23, rowErrors);
                dto.JoiningDate = ParseDateRequired(worksheet, row, 24, rowErrors);
                dto.JobDescription = GetCellValue(worksheet, row, 25);
                var supervisorEmail = GetCellValue(worksheet, row, 26);

                if (overwrite == "T")
                {
                    var user = await _userManager.FindByEmailAsync(dto.Email);
                    var userNotExistingErrorMessage = $"User with the email {dto.Email} doesn't exist, while overwriting.";
                    if (user == null)
                        rowErrors.Add(userNotExistingErrorMessage);
                    else
                    {
                        var overwritingEmployee = (await _employeeRepository.FindByCondition(e => e.UserId == user.Id)).FirstOrDefault();
                        if (overwritingEmployee == null)
                        {
                            rowErrors.Add(userNotExistingErrorMessage);
                        }
                    }
                    dto.Overwrite = true;
                }

                if (!string.IsNullOrWhiteSpace(supervisorEmail))
                {
                    var supervisorUser = await _userManager.FindByEmailAsync(supervisorEmail);
                    if (supervisorUser == null)
                        rowErrors.Add($"Supervisor with email {supervisorEmail} doesn't exist.");
                    else
                    {
                        var supervisorEmployee = await _vertexERPDbContext.Employees
                            .FirstOrDefaultAsync(e => e.UserId == supervisorUser.Id);
                        if (supervisorEmployee == null)
                            rowErrors.Add("Supervisor employee not found.");
                        else
                            dto.SupervisorId = supervisorEmployee.Id;
                    }
                }

                var validationContext = new ValidationContext(dto);
                var validationResults = new List<ValidationResult>();
                Validator.TryValidateObject(dto, validationContext, validationResults, true);
                rowErrors.AddRange(validationResults.Select(v => v.ErrorMessage));

                if (rowErrors.Any())
                    errors.Add($"Row {row} errors: {string.Join("; ", rowErrors)}");
                else
                {
                    if (dto.Overwrite == true)
                        employeesToUpdate.Add(dto);
                    else
                        employeesToAdd.Add(dto);
                }
            }
            catch (Exception ex)
            {
                errors.Add($"Row {row} failed: {ex.Message}");
            }
        }

        private void SendReferenceMaterialEmailAsync(SendWelcomeEmailDto dto)
        {
            var subject = "Reference Material Available - Please Review";
            var body = $@"<html>
        <body style='font-family: Arial, sans-serif; background-color: #f4f4f4; padding: 40px;'>
            <div style='max-width: 800px; margin: 0 auto; padding: 40px; background-color: #ffffff; border: 1px solid #ddd; border-radius: 8px;'>
                <h1 style='color: #333; font-size: 32px; margin-bottom: 20px;'>Hello, {dto.FullName}!</h1>
                <p style='font-size: 20px; color: #555; line-height: 1.6;'>A new reference material has been shared with you and is pending your review.</p>
                <p style='font-size: 20px; color: #555; line-height: 1.6;'>To access the material and proceed, please click the button below:</p>
                <p style='text-align: center; margin-top: 30px; margin-bottom: 40px;'>
                    <a href='{dto.ClientUrl ?? _configuration["EmailSettings:FrontEndApplicationUrl"]}' 
                       style='display: inline-block; padding: 18px 30px; font-size: 24px; color: #fff; background-color: #17a2b8; text-decoration: none; border-radius: 6px; font-weight: bold;'>
                       View Reference Material
                    </a>
                </p>
                <p style='font-size: 20px; color: #555; line-height: 1.6;'>If you were not expecting this, feel free to ignore this email.</p>
                <p style='font-size: 20px; color: #555; line-height: 1.6;'>Best regards,<br/><strong>Vertex Special Technologies</strong></p>
            </div>
        </body>
        </html>";
            var message = new Message(new List<string> { dto.Email }, subject, body, null);
            _ = Task.Run(() => _emailSender.SendEmailAsync(message));
        }
        private async Task SendReferenceMaterialNotification(ApplicationUser user, int departmentId)
        {
            var referenceMaterial = (await _referenceMaterialRepository.FindByCondition(x => x.DepartmentId == departmentId)).FirstOrDefault();
            if (referenceMaterial == null)
            {
                return;
            }
            await _notificationRepository.Create(new Domain.Entities.Notifications()
            {
                Title = "Leave Request",
                Message = $"{user!.FullName} requested a leave",
                UserId = user.Id,
                NotificationType = Domain.Enum.NotificationType.Alert,
                Source = Domain.Enum.NotificationSource.LeaveRequest,
                SourceId = referenceMaterial.Id.ToString(),
                RedirectionUrl = $"api/ReferenceMaterial",
            });
            await _notificationRepository.SaveChanges();
        }

    }
}
