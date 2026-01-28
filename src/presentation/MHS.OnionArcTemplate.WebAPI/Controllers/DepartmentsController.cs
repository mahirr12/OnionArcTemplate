using MHS.OnionArcTemplate.Application.Services;
using MHS.OnionArcTemplate.Contracts.Abstraction.Services;
using MHS.OnionArcTemplate.Contracts.DTOs;
using MHS.OnionArcTemplate.Domain.Types;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MHS.OnionArcTemplate.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : CustomBaseController
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentsController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            CreateActionResult(await _departmentService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id) =>
            CreateActionResult(await _departmentService.GetByIdAsync(id));

        [HttpGet("paged")]
        public async Task<IActionResult> GetPageOrgAsync([FromQuery] PageOptions pageOptions) =>
         pageOptions is null
        ? FailResponse<string>("Page options cannot be null", 400)
        : CreateActionResult(await _departmentService.GetPagedAllAsync(pageOptions));


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DepartmentDto dto) =>
            CreateActionResult(await _departmentService.AddAsync(dto));

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] DepartmentDto dto) =>
            CreateActionResult(await _departmentService.UpdateAsync(dto));

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id) =>
            CreateActionResult(await _departmentService.DeleteAsync(id));

    }
}
