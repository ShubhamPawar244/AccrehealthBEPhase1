using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIResult = WebAPI.Models.Common.Result;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Implementation.MainMaster;
using WebAPI.Models.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Services.Contracts.Common
{
    public interface IDashboardService
    {
        Task<APIResult> GetFavouritePages(long LoginUserId);
        Task<APIResult> GetHomeDashboardTilesCount(HomePageDashboardParam homePageDashboardParam);
    }
}
