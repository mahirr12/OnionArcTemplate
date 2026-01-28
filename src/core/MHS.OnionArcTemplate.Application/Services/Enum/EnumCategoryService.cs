using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MHS.OnionArcTemplate.Application.Services.Common;
using MHS.OnionArcTemplate.Contracts.Abstraction.Services;
using MHS.OnionArcTemplate.Contracts.Abstraction.Services.Enum;
using MHS.OnionArcTemplate.Contracts.DTOs;
using MHS.OnionArcTemplate.Contracts.DTOs.Enums;
using MHS.OnionArcTemplate.Domain.Abstraction.Repository;
using MHS.OnionArcTemplate.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace MHS.OnionArcTemplate.Application.Services.Enum
{
    public class EnumCategoryService : GenericService<EnumCategoryDto, EnumCategory>, IEnumCategoryService
    {
        public EnumCategoryService(IGenericRepository<EnumCategory> repository,
            IUnitOfWork unitOfWork, IMapper mapper, ILogger<GenericService<EnumCategoryDto, EnumCategory>> _logger)
            : base(repository, unitOfWork, mapper, _logger)

        {
        }


    }
}
