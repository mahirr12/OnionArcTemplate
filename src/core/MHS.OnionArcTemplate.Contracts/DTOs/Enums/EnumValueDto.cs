using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHS.OnionArcTemplate.Contracts.DTOs.Enums
{
    public record EnumValueDto:BaseDto
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public Guid EnumCategoryId { get; set; }
    }
}
