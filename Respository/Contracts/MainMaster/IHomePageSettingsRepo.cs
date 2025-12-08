using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Implementation.MainMaster;

namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface IHomePageSettingsRepo
    {
        public Task<object> PageLoadData(long LoginUserId);
        public Task<object> GetOrganizationMenu(long LoginUserId);
        public Task<object> GetUserMenu(long LoginUserId);        
        public Task<List<MM_HomePageSetting_Organization>> CreateOrganizationMenus(List<MM_HomePageSetting_Organization> organizations);
        public Task<List<MM_HomePageSetting_User>> CreateUserLevelMenus(List<MM_HomePageSetting_User> userLevels);
        public Task<object> GetPendingTasks(long LoginUserId);
        public Task<bool> UpdatePendingTasks(HomePageList homePageList);
    }
}
