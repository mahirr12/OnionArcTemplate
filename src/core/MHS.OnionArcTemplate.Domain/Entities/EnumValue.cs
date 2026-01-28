using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHS.OnionArcTemplate.Domain.Entities
{
    public class EnumValue : BaseEntity
    {


        public string Name { get; set; }
        public string Code { get; set; }
        public Guid EnumCategoryId { get; set; }
        public EnumCategory EnumCategory { get; set; }
    }
}
