using MHS.OnionArcTemplate.Contracts.DTOs.Employee;
using MHS.OnionArcTemplate.Contracts.Mapper;
using MHS.OnionArcTemplate.Domain.Abstraction.Repository;
using MHS.OnionArcTemplate.Domain.Entities;

namespace MHS.OnionArcTemplate.Application.Mapper.Employees
{
    public class EmployeeMapper : IMapper<Employee, EmployeeDetailReponseDto>
    {
        private readonly IGenericRepository<Employee> _repository;
        public EmployeeMapper(IGenericRepository<Employee> repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }
        public async Task<EmployeeDetailReponseDto> MapAsyc(Employee source)
        {
            if (source == null) return null;

            var dbItem = await _repository.GetByIdAsync(source.Id, e => e.Department, e => e.User, e => e.Position);

            if (dbItem == null) return null;

            return new EmployeeDetailReponseDto
            {
                Id = dbItem.Id,
                Name = dbItem.Name,
                Surname = source.Surname,
                FatherName = dbItem.FatherName,
                FullName = $"{dbItem.Name} {dbItem.Surname} {dbItem.Surname}",
                Address = dbItem.Address,
                Username = dbItem.User?.UserName,
                Email = dbItem.User?.Email,
                PhoneNumber = dbItem.User?.PhoneNumber,
                DateOfBirth = dbItem.DateOfBirth,
                DepartmentId = dbItem.DepartmentId,
                Department = dbItem.Department?.Name,
                PositionId = dbItem.PositionId,
                Position = dbItem.Position?.Title,
            };
        }

        public IEnumerable<EmployeeDetailReponseDto> Map(IEnumerable<Employee> sourceList)
        {
            throw new NotImplementedException();
        }


    }
}
