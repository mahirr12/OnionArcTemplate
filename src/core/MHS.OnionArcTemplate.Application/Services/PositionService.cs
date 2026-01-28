using AutoMapper;
using MHS.OnionArcTemplate.Application.Pagination;
using MHS.OnionArcTemplate.Application.Pagination.Filter;
using MHS.OnionArcTemplate.Application.Pagination.Sorting;
using MHS.OnionArcTemplate.Application.Services.Common;
using MHS.OnionArcTemplate.Contracts.Abstraction.Services;
using MHS.OnionArcTemplate.Contracts.DTOs;
using MHS.OnionArcTemplate.Contracts.Utils;
using MHS.OnionArcTemplate.Domain.Abstraction.Repository;
using MHS.OnionArcTemplate.Domain.Entities;
using MHS.OnionArcTemplate.Domain.Types;
using Microsoft.Extensions.Logging;

namespace MHS.OnionArcTemplate.Application.Services
{
    public class PositionService : GenericService<PositionDto, Position>, IPositionService
    {
        public PositionService(IGenericRepository<Position> repository,
            IUnitOfWork unitOfWork, IMapper mapper, ILogger<GenericService<PositionDto, Position>> _logger)
            : base(repository, unitOfWork, mapper, _logger)

        {
        }

        public async Task<ServiceResponseDto<PagedResult<PositionDto>>> GetPagedAllAsync(PageOptions pageOptions)
        {
            // 1. Repository'dən IQueryable<Employee> alınır
            var query = _repository.GetAll();

            // 2. Dinamik filter yaradılır
            var filter = new BaseFilter<Position>();

            var sorting = new BaseSort<Position>();

            // 3. PaginationService istifadə edilir
            var pagedResult = await query.PaginateOrderedByModifiedDateAsync<Position, PositionDto>(
                pageOptions,
                _mapper,
                filter,
                sorting,
                CancellationToken.None);

            // 4. Nəticə ServiceResponseDto olaraq qaytarılır
            return ServiceResponseDto<PagedResult<PositionDto>>.Success(pagedResult);
        }

    }
}
