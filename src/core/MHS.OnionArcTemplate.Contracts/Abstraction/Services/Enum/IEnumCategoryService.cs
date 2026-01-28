using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MHS.OnionArcTemplate.Contracts.Abstraction.Common;
using MHS.OnionArcTemplate.Contracts.DTOs;
using MHS.OnionArcTemplate.Contracts.DTOs.Enums;
using MHS.OnionArcTemplate.Domain.Entities;

namespace MHS.OnionArcTemplate.Contracts.Abstraction.Services.Enum
{
    public interface IEnumCategoryService : IGenericService<EnumCategoryDto, EnumCategory>
    {
    }
}
