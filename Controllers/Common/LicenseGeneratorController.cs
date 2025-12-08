using Microsoft.AspNetCore.Mvc;
using WebAPI.Helpers.Common;
using System;
using System.Collections.Generic;

namespace WebAPI.Controllers.Common
{
    [Route("api/[controller]")]
    [ApiController]
    public class LicenseGenerateController : ControllerBase
    {
        private readonly LicenseGenerator _licenseHelper;

        public LicenseGenerateController()
        {
            _licenseHelper = new LicenseGenerator();
        }

        [HttpPost("GenerateLicense")]
        public IActionResult GenerateLicense([FromBody] LicenseRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.CompanyCode) || request.ValidityDate == default)
            {
                return BadRequest(new { Status = "Failure", Message = "Invalid request data" });
            }

            try
            {
                var licenseData = new Dictionary<string, string>
                {
                    { "CompanyCode", request.CompanyCode },
                    { "ValidityDate", request.ValidityDate.ToString("dd-MM-yyyy") }
                };

                var licenseKey = _licenseHelper.GenerateLicenseKey(licenseData);

                return Ok(new { Status = "Success", LicenseKey = licenseKey });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "Failure", Message = ex.Message });
            }
        }

        [HttpPost("VerifyLicense")]
        public IActionResult VerifyLicense([FromBody] VerifyLicenseRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.LicenseKey))
            {
                return BadRequest(new { Status = "Failure", Message = "Invalid license key" });
            }

            try
            {
                var decryptedData = _licenseHelper.DecryptLicenseKey(request.LicenseKey);

                return Ok(new { Status = "Success", Data = decryptedData });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "Failure", Message = "Invalid License Key or Decryption Error", Details = ex.Message });
            }
        }
    }

    // Request payload for generating a license
    public class LicenseRequest
    {
        public string CompanyCode { get; set; }
        public DateTime ValidityDate { get; set; }
    }

    // Request payload for verifying a license
    public class VerifyLicenseRequest
    {
        public string LicenseKey { get; set; }
    }
}
