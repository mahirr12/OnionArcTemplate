using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace MHS.OnionArcTemplate.Domain.Entities
{
    public class AppRole:IdentityRole<Guid>
    {
        public string Descripton { get; set; }
    }
}
