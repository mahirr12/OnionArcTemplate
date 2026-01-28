using System.Linq.Expressions;
using MHS.OnionArcTemplate.Contracts.DTOs;
using MHS.OnionArcTemplate.Contracts.Utils;
using MHS.OnionArcTemplate.Domain.Entities;
using MHS.OnionArcTemplate.Domain.Types;

namespace MHS.OnionArcTemplate.Contracts.Abstraction.Common
{
    public interface IGenericService<TDto, TEntity>
    where TDto : BaseDto
    where TEntity : BaseEntity, new()
    {
        Task<ServiceResponseDto<TDto>> GetByIdAsync(Guid id);
        Task<ServiceResponseDto<IEnumerable<TDto>>> GetAllAsync();
        Task<ServiceResponseDto<PagedResult<TDto>>> GetPagedAllAsync(PageOptions pageOptions);
        Task<ServiceResponseDto<TDto>> AddAsync(TDto dto);
        Task<ServiceResponseDto<NoContentDto>> AddRangeAsync(IEnumerable<TDto> dtos);
        Task<ServiceResponseDto<NoContentDto>> UpdateAsync(TDto dto);
        Task<ServiceResponseDto<NoContentDto>> DeleteAsync(Guid id);
        Task<ServiceResponseDto<TDto>> FindOneAsync(Expression<Func<TEntity, bool>> predicate);


    }
}
