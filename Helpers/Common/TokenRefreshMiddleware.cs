using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WebAPI.Controllers;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Implementation.Common;

namespace WebAPI.Helpers.Common
{
    public class TokenRefreshMiddleware
    {
        //private readonly RequestDelegate _next;
        //private readonly IHttpClientFactory _httpClientFactory;

        //public TokenRefreshMiddleware(RequestDelegate next, IHttpClientFactory httpClientFactory)
        //{
        //    _next = next;
        //    _httpClientFactory = httpClientFactory;
        //}

        //public async Task Invoke(HttpContext context)
        //{
        //    // Process the request
        //    await _next(context);

        //    if (context.Response.StatusCode == 401)
        //    {
        //        string bearerToken = context.Request.Headers["Authorization"].ToString();
        //        if (!(string.IsNullOrEmpty(bearerToken)) && bearerToken.StartsWith("Bearer"))
        //        {
        //            string accessToken = bearerToken.Substring("Bearer ".Length);
        //            var newTokens = await RefreshTokenAsync(accessToken);

        //            if (newTokens != null)
        //            {
        //                // Update the request with the new access token and retry the original request
        //                context.Request.Headers["Authorization"] = "Bearer " + newTokens;
        //                context.Response.StatusCode = 200; // Reset the status code
        //               // return context.Response.WriteAsJsonAsync
        //                await _next(context); // Retry the original request
        //                return;
        //            }
        //        }
        //    }
        //}

        //private async Task<string> RefreshTokenAsync(string refreshToken)
        //{
        //    var client = _httpClientFactory.CreateClient("Apiclient");
        //     var requestData = new TokenRequest{ AccessToken = refreshToken };
        //    var response = await client.PostAsJsonAsync("https://localhost:44354/api/Token/refresh", requestData);

        //    if (response.IsSuccessStatusCode)
        //    {
        //        var responseString = await response.Content.ReadAsStringAsync();
        //        dynamic json = JsonConvert.DeserializeObject(responseString);
        //        string accessToken = json.accessToken;
        //        await Task.Delay(100);
        //        //TokenResponse r=  System.Text.Json.JsonSerializer.Deserialize<TokenResponse>(responseString);
        //        return accessToken;
        //    }

        //    return null;
        //}

        //private class TokenResponse
        //{
        //    public string AccessToken { get; set; }
        //    public string RefreshToken { get; set; }
        //}

        private readonly RequestDelegate _next;
        private readonly ITokenService _tokenService;

        public TokenRefreshMiddleware(RequestDelegate next, ITokenService tokenService)
        {
            _next = next;
            _tokenService = tokenService;
        }

        public async Task Invoke(HttpContext context)
        {

            var authorizationHeader = context.Request.Headers["Authorization"].ToString();


            if (!string.IsNullOrEmpty(authorizationHeader) && authorizationHeader.StartsWith("Bearer "))
            {
                var tokenPart = authorizationHeader.Substring("Bearer ".Length);
                if (IsTokenExpired(tokenPart))
                {

                    var newToken = await _tokenService.ValidateAndRefreshTokenAsync(tokenPart);
                    if (newToken != tokenPart)
                    {
                        // Update the Authorization header with the new token
                        context.Request.Headers["Authorization"] = "Bearer " + newToken;
                    }
                }
            }
            await _next(context);
        }

        //private string ExtractTokenFromObject(string tokenObject)
        //{
        //    // Example of extracting token from an object
        //    // This would need to be adjusted based on how the object is structured

        //    // Assuming the object is JSON and you can deserialize it
        //    //var tokenObject = context.Request.Headers["Authorization-Object"].FirstOrDefault();
        //    //if (!string.IsNullOrEmpty(tokenObject))
        //    //{
        //        try
        //        {
        //            var jsonObject = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, string>>(tokenObject);
        //            if (jsonObject != null && jsonObject.ContainsKey("token"))
        //            {
        //                return jsonObject["token"];
        //            }
        //        }
        //        catch (System.Text.Json.JsonException)
        //        {
        //            // Handle JSON deserialization error
        //        }
        //   // }

        //    return null;
        //}


        private bool IsTokenExpired(string token)
        {
            var jwtToken = new JwtSecurityTokenHandler().ReadToken(token) as JwtSecurityToken;
            return jwtToken?.ValidTo < DateTime.UtcNow;
        }

    }
}
