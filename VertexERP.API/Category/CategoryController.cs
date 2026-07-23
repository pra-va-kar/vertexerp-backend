using AutoMapper;
using VertexERP.Common.Response;
using VertexERP.Domain.Response;
using VertexERP.Service.Category;
using VertexERP.Service.Vender;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.ComponentModel.DataAnnotations;

namespace VertexERP.API.Category
{
    [ApiExplorerSettings(GroupName = "Procurement")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IMapper _mapper;
        private readonly Serilog.ILogger _logger;
        public CategoryController(ICategoryService categoryService, IMapper mapper, Serilog.ILogger logger)
        {
            _categoryService = categoryService;
            _mapper = mapper;
            _logger = logger;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] BaseFilter filter)
        {
            var category = await _categoryService.FilterCategory(filter);
            var result = _mapper.Map<List<CategoryDto>>(category.Items);
            return Ok(new ApiResponse() { Data = new PagedList<CategoryDto>(result, category.TotalCount, category.CurrentPage, category.PageSize) });
        }
        [HttpPost]
        public async Task<IActionResult> AddOrEdit([FromBody] CategoryDto request)
        {
            var errors = new List<string>();
            try
            {
                await Validate(request, errors);
                if (errors.Count > 0) return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors });
                var category = _mapper.Map<CategoryDto>(request);
                await _categoryService.AddEditCategory(category);
                return Ok(new ApiResponse() { Data = category });
            }
            catch (ValidationException ex)
            {
                _logger.Error("Validation Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { ex.Message } });
            }
            catch (Exception ex)
            {
                _logger.Error("Exception", ex);
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = new List<string> { "Error while saving category." } });

            }

        }
        [HttpDelete("id")]
        public async Task<IActionResult> Delete([Required]int id)
        {
            await _categoryService.DeleteCategory(id);
            return Ok(new ApiResponse() { Data = "Category Deleted Successfully." });
        }
        private async Task Validate(CategoryDto request, List<string> errors)
        {
            if (!await _categoryService.IsNameUnique(request.Name, request.Id > 0 ? request.Id : null))
            {
                errors.Add("Category Name must be unique");
            }
        }
    }
}
