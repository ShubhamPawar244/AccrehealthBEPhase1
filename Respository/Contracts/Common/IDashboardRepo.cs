using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Implementation.MainMaster;

namespace WebAPI.Respository.Contracts.Common
{
    public interface IDashboardRepo
    {        
        public Task<object> GetFavouritePages(long LoginUserId);
        public Task<object> GetHomeDashboardTilesCount(HomePageDashboardParam homePageDashboardParam);
    }
}
