// File: Services/IJwtTokenGenerator.cs
using System.Collections.Generic;
using BiteBell.AuthAPI.Models;

namespace BiteBell.AuthAPI.Services
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(ApplicationUser user, IList<string> roles);
    }
}
