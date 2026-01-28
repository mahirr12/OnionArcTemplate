using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace MHS.OnionArcTemplate.Domain.Entities
{
    public class AppUser : IdentityUser<Guid>
    {
        public int UserType { get; set; } = 1;
        public int ChannelId { get; set; } = 1;
        public DateTime InsertDate { get; set; } = DateTime.Now;
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
