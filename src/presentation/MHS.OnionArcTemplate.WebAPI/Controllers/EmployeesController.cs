
using MHS.OnionArcTemplate.Contracts.Abstraction.Services;
using MHS.OnionArcTemplate.Contracts.DTOs.Employee;
using MHS.OnionArcTemplate.Contracts.Utils;
using MHS.OnionArcTemplate.Domain.Types;
using Microsoft.AspNetCore.Mvc;

namespace MHS.OnionArcTemplate.WebAPI.Controllers
{

    [Route("api/[controller]")]
    public class EmployeesController : CustomBaseController
    {

        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService ?? throw new ArgumentNullException(nameof(employeeService));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _employeeService.GetAllAsync();
            return CreateActionResult(response);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var response = await _employeeService.GetByIdAsync(id);
            return CreateActionResult(response);
        }
        [HttpGet("detail/{id:guid}")]
        public async Task<IActionResult> GetDetailByIdAsync(Guid id)
        {
            var response = await _employeeService.GetDetailByIdAsync(id);
            return CreateActionResult(response);
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetPageOrgAsync([FromQuery] PageOptions pageOptions)
        {
            if (pageOptions == null)
                return FailResponse<string>("Page options cannot be null", 400);

            var response = await _employeeService.GetPagedAllAsync(pageOptions); // pageOptions parametresi kullanılmalı
            return CreateActionResult(response);
        }
        /// <summary>
        /// Creates a new employee with an associated AppUser account.
        /// </summary>
        [HttpPost("with-user")]
        [ProducesResponseType(typeof(ServiceResponseDto<EmployeeResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateEmployeeWithUser([FromBody] EmployeeRequestDto dto)
        {
            var response = await _employeeService.CreateEmployeeWithUser(dto);
            return CreateActionResult(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EmployeeResponseDto dto)
        {
            var response = await _employeeService.AddAsync(dto);
            return CreateActionResult(response);
        }

        [HttpPost("bulk")]
        public async Task<IActionResult> AddRange([FromBody] IEnumerable<EmployeeResponseDto> dtos)
        {
            var response = await _employeeService.AddRangeAsync(dtos);
            return CreateActionResult(response);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] EmployeeResponseDto dto)
        {
            if (id != dto.Id)
                return FailResponse<string>("Mismatched ID", 400);

            var response = await _employeeService.UpdateAsync(dto);
            return CreateActionResult(response);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await _employeeService.DeleteAsync(id);
            return CreateActionResult(response);
        }
    }
}
