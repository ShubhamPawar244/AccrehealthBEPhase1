using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using WebAPI.Services.Contracts.Common;

namespace WebAPI.Services.Implementation.Common
{
    public class TokenService : ITokenService
    {
        private readonly string _secretKey;
        private readonly string _issuer;
        private readonly string _audience;
        private readonly string _expiryHour;

        public TokenService(IConfiguration configuration)
        {
            _secretKey = configuration["Jwt:Secret"];
            _issuer = configuration["Jwt:Issuer"];
            _audience = configuration["Jwt:Audience"];
            _expiryHour = configuration["Jwt:ExpirationHours"];
        }


        public async Task<string> ValidateAndRefreshTokenAsync(string token)
        {
            // Validate the token
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token) as JwtSecurityToken;

            // Check if the token is expired
            if (jsonToken.ValidTo < DateTime.UtcNow)
            {
                // Refresh the token
                var newToken = await RefreshTokenAsync(token);
                return newToken;
            }

            return token;
        }

        private async Task<string> RefreshTokenAsync(string expiredToken)
        {
            try
            {
                var principal = await GetPrincipalFromExpiredToken(expiredToken);
                var newAccessToken = await GenerateAccessToken(principal.Claims);

                return newAccessToken.ToString();
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }

        public async Task<ClaimsPrincipal> GetPrincipalFromExpiredToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = false, // We are checking for an expired token here
                ValidateIssuerSigningKey = true,
                ValidIssuer = _issuer,
                ValidAudience = _audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey))
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            SecurityToken securityToken;
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out securityToken);

            return principal;
        }

        public async Task<string> GenerateAccessToken(IEnumerable<Claim> claims)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(_issuer, _audience, claims,
                expires: DateTime.Now.AddHours(Convert.ToInt16( _expiryHour)), // Token expiration time
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    //public class TokenService : ITokenService
    //{
    //    private readonly string _secretKey = "KaniVilasTechnologyServicesPrivateLimited_2015Year"; // This should be stored securely
    //    private readonly string _issuer = "https://localhost:44383/"; // Replace with your issuer
    //    private readonly string _audience = "https://localhost:44383/"; // Replace with your audience

    //    public ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
    //    {
    //        var tokenValidationParameters = new TokenValidationParameters
    //        {
    //            ValidateIssuer = true,
    //            ValidateAudience = true,
    //            ValidateLifetime = false, // We are checking for an expired token here
    //            ValidateIssuerSigningKey = true,
    //            ValidIssuer = _issuer,
    //            ValidAudience = _audience,
    //            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey))
    //        };

    //        var tokenHandler = new JwtSecurityTokenHandler();
    //        SecurityToken securityToken;
    //        var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out securityToken);

    //        return principal;
    //    }

    //    public string GenerateAccessToken(IEnumerable<Claim> claims)
    //    {
    //        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
    //        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    //        var token = new JwtSecurityToken(_issuer, _audience, claims,
    //            expires: DateTime.Now.AddMinutes(1), // Token expiration time
    //            signingCredentials: creds);

    //        return new JwtSecurityTokenHandler().WriteToken(token);
    //    }

    //    public string GenerateRefreshToken()
    //    {
    //        return Guid.NewGuid().ToString(); // Implement a more secure way to generate refresh tokens in a real application
    //    }
    //}
    //public interface ITokenService
    //{
    //    ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    //    string GenerateAccessToken(IEnumerable<Claim> claims);
    //    string GenerateRefreshToken();
    //}
    //public class TokenResponse
    //{
    //    public string AccessToken { get; set; }
    //    public string RefreshToken { get; set; }
    //}
}
