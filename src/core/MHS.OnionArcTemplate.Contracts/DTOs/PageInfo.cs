using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHS.OnionArcTemplate.Contracts.DTOs
{
    /// <summary>
    /// Information about returned page.
    /// </summary>
    public class PageInfo
    {
        /// <summary>
        /// Total count of the rows in query.
        /// </summary>
        /// <example>100</example>
        public long Count { get; set; }

        /// <summary>
        /// If there is a next page
        /// </summary>
        /// <example>true</example>
        public bool HasNextPage { get; set; }

        /// <summary>
        /// If there is a previous page
        /// </summary>
        /// <example>true</example>
        public bool HasPreviousPage { get; set; }

        /// <summary>
        /// The next page url
        /// </summary>
        /// <example>/users?page=3&amp;perPage=10</example>
        public Uri? NextPageUrl { get; set; }

        /// <summary>
        /// The next page url
        /// </summary>
        /// <example>/users?page=1&amp;perPage=10</example>
        public Uri? PreviousPageUrl { get; set; }

        /// <summary>
        /// The next page url
        /// </summary>
        /// <example>/users?page=10&amp;perPage=10</example>
        public Uri? FirstPageUrl { get; set; }

        /// <summary>
        /// The next page url
        /// </summary>
        /// <example>/users?page=10&amp;perPage=10</example>
        public Uri? LastPageUrl { get; set; }

        /// <summary>
        /// Gets or sets current page number
        /// </summary>
        /// <example>1</example>
        public int CurrentPage { get; set; }

        /// <summary>
        /// Gets or sets last page number
        /// </summary>
        /// <example>25</example>
        public int LastPage { get; set; }

        /// <summary>
        /// Get or sets page size number
        /// </summary>
        public int Size { get; set; }
    }
}
