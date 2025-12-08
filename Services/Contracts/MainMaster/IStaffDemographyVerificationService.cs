using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIResult = WebAPI.Models.Common.Result;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Implementation.MainMaster;
using WebAPI.Models.Common;
using Microsoft.AspNetCore.Http;
using WebAPI.Models.Incident;
namespace WebAPI.Services.Contracts.MainMaster
{
    public interface IStaffDemographyVerificationService
    {
        Task<APIResult> PageLoadStaffDemographyVerificationData(long MenuId, long LoginUserId, int HeaderFacilityId);

    }
}
