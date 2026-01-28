using AutoMapper;
using MHS.OnionArcTemplate.Application.Pagination;
using MHS.OnionArcTemplate.Application.Pagination.Filter;
using MHS.OnionArcTemplate.Application.Pagination.Sorting;
using MHS.OnionArcTemplate.Application.Services.Common;
using MHS.OnionArcTemplate.Contracts.Abstraction.Services;
using MHS.OnionArcTemplate.Contracts.DTOs;
using MHS.OnionArcTemplate.Contracts.DTOs.Employee;
using MHS.OnionArcTemplate.Contracts.Mapper;
using MHS.OnionArcTemplate.Contracts.Utils;
using MHS.OnionArcTemplate.Domain.Abstraction.Repository;
using MHS.OnionArcTemplate.Domain.Entities;
using MHS.OnionArcTemplate.Domain.Types;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace MHS.OnionArcTemplate.Application.Services
{
    public class EmployeeService : GenericService<EmployeeResponseDto, Employee>, IEmployeeService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper<Employee, EmployeeDetailReponseDto> _localMapper;


        public EmployeeService(IGenericRepository<Employee> repository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GenericService<EmployeeResponseDto, Employee>> logger,
            UserManager<AppUser> userManager,
            IMapper<Employee, EmployeeDetailReponseDto> localMapper)
            : base(repository, unitOfWork, mapper, logger)
        {
            _userManager = userManager;
            _localMapper = localMapper;
        }

        public async Task<ServiceResponseDto<EmployeeDetailReponseDto>> CreateEmployeeWithUser(EmployeeRequestDto dto)
        {

            try
            {
                // 1. Employee map edilir və yeni ID verilir
                var employee = _mapper.Map<Employee>(dto);

                // 2. AppUser yaradılır
                var user = new AppUser
                {
                    Email = dto.Email,
                    PhoneNumber = dto.PhoneNumber,
                    UserName = dto.Email.Split('@')[0], // yalnız @-ə qədər olan hissə              
                    EmailConfirmed = true,
                    InsertDate = DateTime.UtcNow,
                    UserType = 1,
                    ChannelId = 1
                };

                // 3. Default şifrə ilə yarat (və ya dto.Password varsa onu istifadə et)
                var password = string.IsNullOrWhiteSpace(dto.Password) ? "DefaultPassword123!" : dto.Password;
                var result = await _userManager.CreateAsync(user, password);


                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    return ServiceResponseDto<EmployeeDetailReponseDto>.Fail(400, errors);
                }

                employee.UserId = user.Id; // AppUser ID'si Employee'a əlavə olunur

                // 4. Employee əlavə olunur
                await _repository.AddAsync(employee);

                // 5. Database update olunur
                await _unitOfWork.SaveChangesAsync();


                var mappedEmployee = await _localMapper.MapAsyc(employee);

                return ServiceResponseDto<EmployeeDetailReponseDto>.Success(mappedEmployee);
            }
            catch (Exception ex)
            {
                var errors = new List<string>
                {
                    $"Error creating employee with user: {ex.Message}",
                    ex.InnerException?.Message != null ? $"Inner Exception: {ex.InnerException.Message}" : null
                }.Where(e => !string.IsNullOrEmpty(e)).ToList();

                return ServiceResponseDto<EmployeeDetailReponseDto>.Fail(400, errors);
            }
        }


        public async Task<ServiceResponseDto<EmployeeDetailReponseDto>> GetDetailByIdAsync(Guid id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
            {
                return ServiceResponseDto<EmployeeDetailReponseDto>.Fail(404, "Entity not found");
            }
            var dto = await _localMapper.MapAsyc(entity);
            return ServiceResponseDto<EmployeeDetailReponseDto>.Success(dto);
        }
        public async Task<ServiceResponseDto<PagedResult<EmployeeResponseDto>>> GetPagedAllAsync(PageOptions pageOptions)
        {
            // 1. Repository'dən IQueryable<Employee> alınır
            var query = _repository.GetAll();

            // 2. Dinamik filter yaradılır
            var filter = new EmployeeFilter(new BaseFilter<Employee>());

            var sorting = new BaseSort<Employee>();

            // 3. PaginationService istifadə edilir
            var pagedResult = await query.PaginateOrderedByModifiedDateAsync<Employee, EmployeeResponseDto>(
                pageOptions,
                _mapper,
                filter,
                sorting,
                CancellationToken.None);

            // 4. Nəticə ServiceResponseDto olaraq qaytarılır
            return ServiceResponseDto<PagedResult<EmployeeResponseDto>>.Success(pagedResult);
        }

    }
}
