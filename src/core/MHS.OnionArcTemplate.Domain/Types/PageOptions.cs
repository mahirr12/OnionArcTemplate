using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHS.OnionArcTemplate.Domain.Types
{
    /// <summary>
    /// Page Options.
    /// </summary>
    public class PageOptions
    {
        /// <summary>
        /// AddressNumber of page (default:1)
        /// </summary>
        /// <example>1</example>
        public int Page { get; set; } = 1;

        /// <summary>
        /// AddressNumber of items per page (default: 25) 
        /// </summary>
        /// <example>25</example>
        public int Size { get; set; } = 25;

        /// <summary>
        /// Sort by columns
        /// </summary>
        /// <example>username desc,modified</example>
        public string? Sort { get; set; }

        /// <summary>
        /// Filter by column
        /// </summary>
        /// <example>username[=]aliyev,email[like]aba.com</example>
        public string? Filter { get; set; }

        public override string ToString()
        {
            var options = $"page={Page}&size={Size}";

            if (Sort != null)
            {
                options += "&sort={Sort}";
            }

            if (Filter != null)
            {
                options += "&filter={Filter}";
            }

            return options;
        }
    }
}
