using AutoMapper;
using VertexERP.Common.Response;
using VertexERP.Domain.Response;
using VertexERP.Service.Country;
using VertexERP.Service.Vender;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace VertexERP.API.Country
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CountryController : ControllerBase
    {
        private readonly ICountryService _countryService;
        private readonly IMapper _mapper;
        public CountryController(ICountryService countryService, IMapper mapper)
        {
            _countryService = countryService;
            _mapper = mapper;
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAll([FromQuery] BaseFilter filter)
        {
            var pagedCountry = await _countryService.FilterCountry(filter);
            var countries = _mapper.Map<List<Domain.Entities.Country>>(pagedCountry.Items);
            return Ok(new ApiResponse() { Data = new PagedList<Domain.Entities.Country>(countries, pagedCountry.TotalCount, pagedCountry.CurrentPage, pagedCountry.PageSize) });
        }
    }
}
