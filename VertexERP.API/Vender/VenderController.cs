using AutoMapper;
using VertexERP.Common.Response;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.Vender;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Mail;
using VertexAccounting.Api.Attributes;

namespace VertexERP.API.Vendor
{
    [ApiExplorerSettings(GroupName = "Procurement")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VenderController : ControllerBase
    {
        private readonly Serilog.ILogger _logger;
        private readonly IHttpContextProvider _httpContextProvider;
        private readonly IMapper _mapper;
        private readonly IVenderService _venderService;
        private readonly IVenderCategoryRepository _venderCategorizationRepository;
        private readonly ICountryRepository _countryRepository;

        public VenderController(Serilog.ILogger logger, IHttpContextProvider httpContextProvider, IMapper mapper,
            IVenderService venderService, IVenderCategoryRepository venderCategorizationRepository, ICountryRepository countryRepository)
        {
            _logger = logger;
            _httpContextProvider = httpContextProvider;
            _mapper = mapper;
            _venderService = venderService;
            _venderCategorizationRepository = venderCategorizationRepository;
            _countryRepository = countryRepository;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll([FromQuery] BaseFilter filter)
        {
            var pagedVender = await _venderService.FilterVenders(filter);
            var venders = _mapper.Map<List<VenderResponseDto>>(pagedVender.Items);
            foreach (var vendor in venders)
            {
                var country = await _countryRepository.GetById(vendor.CountryCode.Value);
                vendor.CountryDialCode = country.DialCode;
            }
            return Ok(new ApiResponse() { Data = new PagedList<VenderResponseDto>(venders, pagedVender.TotalCount, pagedVender.CurrentPage, pagedVender.PageSize) });
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin, Admin")]
        [SuppressModelStateInvalidFilter]
        public async Task<IActionResult> AddOrEdit([FromBody] VenderDto request)
        {
            var errors = new List<string>();
            try
            {
                if(string.IsNullOrWhiteSpace(request.Email))
                {
                    errors.Add("Email is required!");
                    return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors });
                }
                
                if (!string.IsNullOrWhiteSpace(request.ContactPersonNumber))
                {
                    if (request.ContactPersonNumber?.Trim().Length != 10)
                    {
                        errors.Add("Invalid Contact Person Phone Number.");
                    }
                }
                if (!ModelState.IsValid)
                {
                    errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                }
                await Validate(request, errors);
                if (errors.Count > 0) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors });

                var asset = _mapper.Map<VenderDto>(request);
                var savedAsset = await _venderService.AddEditVender(asset);
                return Ok(_mapper.Map<VenderDto>(asset));
            }
            catch (ValidationException ex)
            {
                _logger.Error("Validation Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                _logger.Error("Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Error while saving inventory." } });

            }
        }

        [HttpDelete]
        [Authorize(Roles = "SuperAdmin, Admin")]
        public async Task<IActionResult> DeleteAsset([Required]int id)
        {
            try
            {
                await _venderService.DeleteVender(id);
            }
            catch (ValidationException ex)
            {
                _logger.Error("Validation Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                _logger.Error("Error while deleting vender.", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Error while deleting vender." } });
            }
            return Ok(new ApiResponse() { Data = "Vender Deleted Successfully." });
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([Required] int id)
        {
            try
            {
                var response = await _venderService.Find(id);
                var country = await _countryRepository.GetById(response.CountryCode.Value);
                response.CountryDialCode = country.DialCode;
                return Ok(new ApiResponse() { Data = _mapper.Map<VenderResponseDto>(response) });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
        }

        private async Task Validate(VenderDto request, List<string> errors)
        {
            try
            {
                var address = new MailAddress(request.Email).Address;
            }
            catch
            {
                errors.Add("Invalid Email Address. ");
            }
            try
            {
                if (!string.IsNullOrEmpty(request.ContactPersonEmail))
                {
                    var address = new MailAddress(request.ContactPersonEmail).Address;
                }
            }
            catch
            {
                errors.Add("Invalid Contact Person Email.");
            }

            if (!await _venderService.IsNameUnique(request.Name, request.Id > 0 ? request.Id : null))
            {
                errors.Add("Vender Name must be unique");
            }
            if (!await _venderService.IsEmailUnique(request.Email, request.Id > 0 ? request.Id : null))
            {
                errors.Add("Vendor Email must be unique");
            }
        }
    }
}