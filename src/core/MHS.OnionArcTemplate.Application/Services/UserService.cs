using AutoMapper;
using MHS.OnionArcTemplate.Application.Services.Common;
using MHS.OnionArcTemplate.Contracts.Abstraction.Services;
using MHS.OnionArcTemplate.Contracts.DTOs;
using MHS.OnionArcTemplate.Domain.Abstraction.Repository;
using MHS.OnionArcTemplate.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace MHS.OnionArcTemplate.Application.Services
{
    public class UserService : GenericService<UserDto, User>, IUserService
    {
        public UserService(IGenericRepository<User> userRepository, IUnitOfWork unitOfWork, IMapper mapper,
            ILogger<GenericService<UserDto, User>> _logger)
            : base(userRepository, unitOfWork, mapper, _logger)
        {
        }
    }
}
