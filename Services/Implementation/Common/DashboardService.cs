using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using OfficeOpenXml;
using System.Text;
using System.Threading.Tasks;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.Common;
using System.IO;
using Microsoft.AspNetCore.Http;
using WebAPI.Respository.Implementation.MainMaster;
using WebAPI.Respository.Contracts.Common;

namespace WebAPI.Services.Implementation.MainMaster
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepo _dashboardRepo;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public DashboardService(AppDbContext context, IDashboardRepo dashboardRepo, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _dashboardRepo = dashboardRepo;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }
        public async Task<Result> GetFavouritePages(long LoginUserId)
        {
            try
            {                
                await _eventLogService.LogEventAsync(0, "", 0, 0, "Favourite Pages", "Favourite Pages - Service", (long)LoginUserId);

                var output = await _dashboardRepo.GetFavouritePages(LoginUserId);

                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = output
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(0, 0, "Favourite Pages", "Favourite Pages - Service", ex.Message, (long)LoginUserId);

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> GetHomeDashboardTilesCount(HomePageDashboardParam homePageDashboardParam)
        {
            try
            {                
                //await _eventLogService.LogEventAsync(0, "", 0, 0, "Dashboard Menu", "Dashboard Menu - Service", 0);

                var output = await _dashboardRepo.GetHomeDashboardTilesCount(homePageDashboardParam);

                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = output
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(1, 1, "Dashboard Menu", "GetHomeDashboardTilesCount - Service", ex.Message, homePageDashboardParam.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

    }
}
