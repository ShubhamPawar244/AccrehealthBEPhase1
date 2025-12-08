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

namespace WebAPI.Services.Contracts.MainMaster
{
    public interface IHomePageSettingsService
    {
        Task<APIResult> PageLoadData(long LoginUserId);
        Task<APIResult> GetOrganizationMenu(long LoginUserId);
        Task<APIResult> GetUserMenu(long LoginUserId);        
        Task<APIResult> CreateOrganizationMenus(List<MM_HomePageSetting_Organization> organizations);
        Task<APIResult> CreateUserLevelMenus([FromBody] List<MM_HomePageSetting_User> userLevels);        
        Task<APIResult> GetPendingTasks(long LoginUserId);
        Task<APIResult> UpdatePendingTasks([FromBody] HomePageList homePageList);
    }
}
