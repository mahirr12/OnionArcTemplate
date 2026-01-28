using System.ComponentModel.DataAnnotations;
using AutoMapper;
using MHS.OnionArcTemplate.Contracts.DTOs;
using MHS.OnionArcTemplate.Domain.Abstraction.Common;
using MHS.OnionArcTemplate.Domain.Entities;
using MHS.OnionArcTemplate.Domain.Types;
using Microsoft.EntityFrameworkCore;

namespace MHS.OnionArcTemplate.Application.Pagination
{
    public static class PaginationService
    {
        /// <summary>
        /// CreatedDate'e göre azalan sıralamada sayfalama yapar.
        /// </summary>
        public static Task<PagedResult<TDest>> PaginateOrderedByModifiedDateAsync<TSource, TDest>(
            this IQueryable<TSource> query,
            [Required] PageOptions pageOptions,
            IMapper mapper,
            IFilter<TSource> filter,
            ISort<TSource> sorting,
            CancellationToken cancellationToken)
            where TSource : BaseEntity
            where TDest : class, new()
        {
            return query
                .OrderByDescending(r => r.CreatedDate)
                .PaginateAsync<TSource, TDest>(pageOptions, mapper, filter, sorting, cancellationToken);
        }

        /// <summary>
        /// Generic sayfalama metodu
        /// </summary>
        public static async Task<PagedResult<TDest>> PaginateAsync<TSource, TDest>(
            this IQueryable<TSource> query,
            [Required] PageOptions pageOptions,
            IMapper mapper,
            IFilter<TSource> filter,
                   ISort<TSource> sorting,
            CancellationToken cancellationToken)
            where TSource : class
            where TDest : class, new()
        {
            if (pageOptions == null)
                throw new ArgumentNullException(nameof(pageOptions));

            var offset = (pageOptions.Page - 1) * pageOptions.Size;

            // Filtreyi uygula
            var filteredQuery = query.ApplyFilter(pageOptions.Filter, filter)
                                     .ApplySorting(pageOptions.Sort, sorting);


            // Toplam kayıt sayısı
            var totalCount = await filteredQuery.LongCountAsync(cancellationToken);

            // Sayfalama
            var pagedQuery = pageOptions.Size != -1
                ? filteredQuery.Skip(offset).Take(pageOptions.Size)
                : filteredQuery;

            var dataList = await pagedQuery.ToListAsync(cancellationToken);

            return new PagedResult<TDest>
            {
                PageInfo = GeneratePageInfo(pageOptions, totalCount),
                Data = mapper.Map<List<TDest>>(dataList)
            };
        }

        /// <summary>
        /// Sayfalama bilgilerini oluşturur.
        /// </summary>
        private static PageInfo GeneratePageInfo(PageOptions pageOptions, long totalCount)
        {
            var lastPage = pageOptions.Size == -1
                ? 1
                : (int)Math.Ceiling((double)totalCount / pageOptions.Size);

            return new PageInfo
            {
                Count = totalCount,
                CurrentPage = pageOptions.Page,
                Size = pageOptions.Size,
                LastPage = lastPage,
                HasNextPage = pageOptions.Size != -1 && pageOptions.Page < lastPage,
                HasPreviousPage = pageOptions.Size != -1 && pageOptions.Page > 1
            };
        }
    }
}
