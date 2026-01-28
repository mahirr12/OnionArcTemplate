using AutoMapper;
using MHS.OnionArcTemplate.Application.Services.Common;
using MHS.OnionArcTemplate.Contracts.Abstraction.Services;
using MHS.OnionArcTemplate.Contracts.DTOs;
using MHS.OnionArcTemplate.Domain.Abstraction.Repository;
using MHS.OnionArcTemplate.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace MHS.OnionArcTemplate.Application.Services
{
    public class DepartmentService : GenericService<DepartmentDto, Department>, IDepartmentService
    {
        public DepartmentService(IGenericRepository<Department> repository,
            IUnitOfWork unitOfWork, IMapper mapper, ILogger<GenericService<DepartmentDto, Department>> _logger)
            : base(repository, unitOfWork, mapper, _logger)

        {
        }


    }
}
