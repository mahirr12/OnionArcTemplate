using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHS.OnionArcTemplate.Contracts.DTOs
{
    /// <summary>
    /// The response data with Page information.
    /// </summary>
    /// <typeparam name="T">Can be any model.</typeparam>
    public class PagedResult<T>
    {
        /// <summary>
        /// Information about returned page.
        /// </summary>
        public PageInfo PageInfo { get; set; }

        /// <summary>
        /// The list of the items
        /// </summary>
        public IEnumerable<T> Data { get; set; }
    }
}
