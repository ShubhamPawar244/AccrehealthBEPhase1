using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Services;

namespace WebAPI.Controllers.Common
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        //private readonly ITokenService _tokenService;

        //public AuthController(ITokenService tokenService)
        //{
        //    _tokenService = tokenService;
        //}

        //[HttpPost("refresh")]
        //public async Task<IActionResult> Refresh(TokenRequest tokenRequest)
        //{
        //    //var principal = await _tokenService.GetUsernameFromExpiredToken("eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJhZG1pbiIsImp0aSI6Ijg1NGE2ZGY2LWJiMWQtNDk4My1iY2QxLWE5MjNmMmYwMzQyZCIsImV4cCI6MTcxNjAzMDcxMywiaXNzIjoiaHR0cHM6Ly9sb2NhbGhvc3Q6NDQzODMvIiwiYXVkIjoiaHR0cHM6Ly9sb2NhbGhvc3Q6NDQzODMvIn0.5cxeAb-pX9QXCjqkPEw91AE1_cnQubwL7PXN28yPkm4");
        //    var newTokens = await _tokenService.GenerateNewTokens("admin", tokenRequest.RefreshToken);

        //    if (newTokens == null || newTokens.AccessToken == null)
        //    {
        //        return Unauthorized();
        //    }

        //    return Ok(newTokens);
        //}
    }

    public class TokenRequest
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
    }
}
