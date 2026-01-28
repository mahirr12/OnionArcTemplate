using MHS.OnionArcTemplate.Contracts.Abstraction.Services;
using MHS.OnionArcTemplate.Contracts.Abstraction.Services.Enum;
using MHS.OnionArcTemplate.Contracts.DTOs;
using MHS.OnionArcTemplate.Contracts.DTOs.Enums;
using MHS.OnionArcTemplate.Domain.Types;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MHS.OnionArcTemplate.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnumCategoriesController : CustomBaseController
    {
        private readonly IEnumCategoryService _service;

        public EnumCategoriesController(IEnumCategoryService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            CreateActionResult(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id) =>
            CreateActionResult(await _service.GetByIdAsync(id));

        [HttpGet("paged")]
        public async Task<IActionResult> GetPageOrgAsync([FromQuery] PageOptions pageOptions) =>
         pageOptions is null
        ? FailResponse<string>("Page options cannot be null", 400)
        : CreateActionResult(await _service.GetPagedAllAsync(pageOptions));


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EnumCategoryDto dto) =>
            CreateActionResult(await _service.AddAsync(dto));

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] EnumCategoryDto dto) =>
            CreateActionResult(await _service.UpdateAsync(dto));

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id) =>
            CreateActionResult(await _service.DeleteAsync(id));
    }
}
