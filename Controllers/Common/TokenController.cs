using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Implementation.Common;

namespace WebAPI.Controllers.Common
{
    [ApiController]
    [Route("api/[controller]")]
    public class TokenController : ControllerBase
    {
        private readonly ITokenService _tokenService;

        public TokenController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        private bool IsTokenExpired(string token)
        {
            var jwtToken = new JwtSecurityTokenHandler().ReadToken(token) as JwtSecurityToken;
            return jwtToken?.ValidTo < DateTime.UtcNow;
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(TokenRequest refreshToken)
        {

            if (string.IsNullOrEmpty(refreshToken.AccessToken))
            {
                return BadRequest("Invalid refresh token");
            }

            if (IsTokenExpired(refreshToken.AccessToken))
            {
                var newAccessToken = _tokenService.ValidateAndRefreshTokenAsync(refreshToken.AccessToken);
                // var newRefreshToken = _tokenService.GenerateRefreshToken();

                // Save the new refresh token to the database or cache

                return Ok(new
                {
                    accessToken = newAccessToken,
                    refreshToken = ""
                });
            }
            else
            {
                return Ok(new
                {
                    accessToken = refreshToken.AccessToken,
                });
            }
        }

    }



}
