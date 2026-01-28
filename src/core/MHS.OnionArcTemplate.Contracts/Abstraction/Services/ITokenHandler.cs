using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MHS.OnionArcTemplate.Domain.Entities;

namespace MHS.OnionArcTemplate.Contracts.Abstraction.Services
{
    public interface ITokenHandler
    {
        string CreateAccessToken(AppUser user);
        RefreshToken CreateRefreshToken(Guid userId);
    }
}
