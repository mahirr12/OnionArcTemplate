using System.Linq.Expressions;
using AutoMapper;
using MHS.OnionArcTemplate.Application.Pagination;
using MHS.OnionArcTemplate.Application.Pagination.Filter;
using MHS.OnionArcTemplate.Application.Pagination.Sorting;
using MHS.OnionArcTemplate.Contracts.Abstraction.Common;
using MHS.OnionArcTemplate.Contracts.DTOs;
using MHS.OnionArcTemplate.Contracts.Utils;
using MHS.OnionArcTemplate.Domain.Abstraction.Repository;
using MHS.OnionArcTemplate.Domain.Entities;
using MHS.OnionArcTemplate.Domain.Types;
using Microsoft.Extensions.Logging;

namespace MHS.OnionArcTemplate.Application.Services.Common
{
    public class GenericService<TDto, TEntity> : IGenericService<TDto, TEntity>
     where TDto : BaseDto, new()
     where TEntity : BaseEntity, new()
    {
        protected readonly IGenericRepository<TEntity> _repository;
        protected readonly IUnitOfWork _unitOfWork;
        protected readonly IMapper _mapper;
        private readonly ILogger<GenericService<TDto, TEntity>> _logger;

        public GenericService(IGenericRepository<TEntity> repository, IUnitOfWork unitOfWork, IMapper mapper, ILogger<GenericService<TDto, TEntity>> logger)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ServiceResponseDto<TDto>> AddAsync(TDto dto)
        {
            var entity = _mapper.Map<TEntity>(dto);
            await _repository.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            var resultDto = _mapper.Map<TDto>(entity);
            _logger.LogInformation("Entity added successfully with ID: {Id}", entity.Id);
            return ServiceResponseDto<TDto>.Success(resultDto, 201);
        }

        public Task<ServiceResponseDto<NoContentDto>> AddRangeAsync(IEnumerable<TDto> dtos)
        {
            throw new NotImplementedException();
        }

        public Task<ServiceResponseDto<NoContentDto>> DeleteAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<ServiceResponseDto<IEnumerable<TDto>>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<TDto>>(entities);
            return ServiceResponseDto<IEnumerable<TDto>>.Success(dtos);
        }


        public virtual async Task<ServiceResponseDto<PagedResult<TDto>>> GetPagedAllAsync(PageOptions pageOptions)
        {
            // 1. Repository'dən IQueryable<Employee> alınır
            var query = _repository.GetAll();

            // 2. Dinamik filter yaradılır
            var filter = new BaseFilter<TEntity>();


            var sorting = new BaseSort<TEntity>();


            // 3. PaginationService istifadə edilir
            var pagedResult = await query.PaginateOrderedByModifiedDateAsync<TEntity, TDto>(
                pageOptions,
                _mapper,
                filter,
                sorting,
                CancellationToken.None);

            // 4. Nəticə ServiceResponseDto olaraq qaytarılır
            return ServiceResponseDto<PagedResult<TDto>>.Success(pagedResult);
        }

        public async Task<ServiceResponseDto<TDto>> GetByIdAsync(Guid id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
            {
                return ServiceResponseDto<TDto>.Fail(404, "Entity not found");
            }
            var dto = _mapper.Map<TDto>(entity);
            return ServiceResponseDto<TDto>.Success(dto);
        }

        public async Task<ServiceResponseDto<TDto>> FindOneAsync(Expression<Func<TEntity, bool>> predicate)
        {
            var entity = await _repository.FirstOrDefaultAsync(predicate);

            if (entity == null)
                return ServiceResponseDto<TDto>.Fail(404, "Entity not found");

            var dto = _mapper.Map<TDto>(entity);
            return ServiceResponseDto<TDto>.Success(dto);
        }

        public async Task<ServiceResponseDto<NoContentDto>> UpdateAsync(TDto dto)
        {
            if (dto == null)
                return ServiceResponseDto<NoContentDto>.Fail(400, "Entity cannot be null");

            var mappedEntity = _mapper.Map<TEntity>(dto);
            await _repository.UpdateAsync(mappedEntity);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResponseDto<NoContentDto>.Success(204);
        }
    }
}
