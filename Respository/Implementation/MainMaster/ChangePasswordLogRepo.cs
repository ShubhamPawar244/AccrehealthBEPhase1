using System.Linq;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace WebAPI.Respository.Implementation.MainMaster
{
    public class ChangePasswordLogRepo : IChangePasswordLogRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        protected IEventLogService _eventLogService;

        public ChangePasswordLogRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<bool> GetExistPassword(PasswordMaster passwordMaster)
        {
            bool isExist = false;
            try
            {
                var filterData = await _context.ChangePasswordLog.OrderByDescending(x => x.ChangePasswordId).Where(u => u.UserId == passwordMaster.UserId).Take(5).ToListAsync();

                var pwd = Encoding.UTF8.GetBytes(passwordMaster.password);
                var encryptPassword = Convert.ToBase64String(pwd);

                var ExistPassword = filterData.Where(x => x.OldPassword == encryptPassword).FirstOrDefault();

                if (ExistPassword != null) isExist = true;
                return isExist;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(passwordMaster.ModuleId, passwordMaster.MenuId, "GetExistPassword - Repository", ex.Message, ex.StackTrace, (int)passwordMaster.LoginUserId);
                throw;
            }
        }
    }
}
