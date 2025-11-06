using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomerSupport.Domain.Entities;

namespace CustomerSupport.Infrastructure.ITokenServices
{
    public interface IJwtTokenService
    {
        string GenerateToken(AppUser user, IEnumerable<string> roles);
    }
}
