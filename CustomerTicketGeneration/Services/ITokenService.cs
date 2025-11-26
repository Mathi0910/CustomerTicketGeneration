// Services/ITokenService.cs
using System;
using System.Collections.Generic;

namespace CustomerTicketGeneration.Services
{
    public interface ITokenService
    {
        /// <summary>
        /// Creates a JWT for the given user and roles.
        /// Returns the token string and outputs expiration DateTime (UTC).
        /// </summary>
        string CreateToken(CustomerTicketGeneration.Models.ApplicationUser user, IList<string> roles, out DateTime expiration);
    }
}
