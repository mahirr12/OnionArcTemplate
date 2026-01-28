using MHS.OnionArcTemplate.Contracts.Abstraction.Services;
using MHS.OnionArcTemplate.Contracts.DTOs;
using MHS.OnionArcTemplate.Domain.Types;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MHS.OnionArcTemplate.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PositionsController : CustomBaseController
    {

        private readonly IPositionService _positionService;

        public PositionsController(IPositionService positionService)
        {
            _positionService = positionService ?? throw new ArgumentNullException(nameof(positionService));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _positionService.GetAllAsync();
            return CreateActionResult(response);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var response = await _positionService.GetByIdAsync(id);
            return CreateActionResult(response);
        }


        [HttpGet("paged")]
        public async Task<IActionResult> GetPageOrgAsync([FromQuery] PageOptions pageOptions)
        {
            if (pageOptions == null)
                return FailResponse<string>("Page options cannot be null", 400);

            var response = await _positionService.GetPagedAllAsync(pageOptions); // pageOptions parametresi kullanılmalı
            return CreateActionResult(response);
        }



        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PositionDto dto)
        {
            var response = await _positionService.AddAsync(dto);
            return CreateActionResult(response);
        }

        [HttpPost("bulk")]
        public async Task<IActionResult> AddRange([FromBody] IEnumerable<PositionDto> dtos)
        {
            var response = await _positionService.AddRangeAsync(dtos);
            return CreateActionResult(response);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] PositionDto dto)
        {
            if (id != dto.Id)
                return FailResponse<string>("Mismatched ID", 400);

            var response = await _positionService.UpdateAsync(dto);
            return CreateActionResult(response);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await _positionService.DeleteAsync(id);
            return CreateActionResult(response);
        }
    }
}
