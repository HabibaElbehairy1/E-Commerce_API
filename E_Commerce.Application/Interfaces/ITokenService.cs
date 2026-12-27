using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(string userId, string email, IEnumerable<string> roles);
    }
}
