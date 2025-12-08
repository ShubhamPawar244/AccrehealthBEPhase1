using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq.Expressions;
using System.Linq;
using System;
using WebAPI.Models.Common;
using WebAPI.Services.Contracts.Common;
using WebAPI.Models.MainMaster;
using Microsoft.EntityFrameworkCore;
using WebAPI.Respository.Contracts.MainMaster;

namespace WebAPI.Respository.Implementation.MainMaster
{
    public class MailCredentialsRepo : IMailCredentialsRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;

        public MailCredentialsRepo(AppDbContext context, IErrorLogService errorLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
        }
        public async Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId)
        {
            try
            {
               

                // Facility List
                var facilityList = await (from F in _context.Facility
                                          join C in _context.Company on F.CompanyId equals C.CompanyId
                                          where F.IsDelete == false && F.FacilityId != 1
                                          select new
                                          {
                                              F.FacilityId,
                                              FacilityName = C.CompanyName+"-"+F.FacilityName,
                                              F.FacilityCode
                                          }).OrderBy(f => f.FacilityName).ToListAsync();


                var moduleList = await (from M in _context.ModuleList
                                        where M.IsDelete == false && M.IsDeployed == true
                                        select new
                                        { 
                                        M.ModuleId,
                                        M.ModuleName,
                                        M.DisplayName
                                        }).OrderBy(f => f.ModuleName).ToListAsync();

                var mailCredentialList = await (from M in _context.MailCredentials
                                                where M.IsDelete == false
                                                select new
                                                {
                                                    M.MailCredentialId,
                                                    M.FacilityId,
                                                    M.ModuleId,
                                                    M.MailId,
                                                    M.Password,
                                                    M.MailHeader
                                                }).OrderBy(f => f.MailId).ToListAsync();
                // Construct the final JSON response
                var response = new
                {
                    ModuleList = moduleList,
                    FacilityList = facilityList,
                    MailCredentials=mailCredentialList
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<MM_MailCredentials> SubmitMailCredentials(MM_MailCredentials mailCredentials)
        {
            try
            {
                var existingMailCredentials = await _context.MailCredentials.Where(x => x.IsDelete == false && x.FacilityId == mailCredentials.FacilityId && x.ModuleId == mailCredentials.ModuleId).FirstOrDefaultAsync();

                if (existingMailCredentials != null)
                {

                    existingMailCredentials.MailId = mailCredentials.MailId;
                    existingMailCredentials.Password = mailCredentials.Password;
                    existingMailCredentials.MailHeader = mailCredentials.MailHeader;

                    //existingMailCredentials.CreatedDate = existingMailCredentials.CreatedDate;
                    //existingMailCredentials.CreatedBy = existingMailCredentials.CreatedBy;
                    existingMailCredentials.ModifiedBy = mailCredentials.LoginUserId;
                    existingMailCredentials.ModifiedDate = DateTime.Now;
                    //existingMailCredentials.ScreenName = existingMailCredentials.ScreenName;

                    await _context.SaveChangesAsync();
                    return existingMailCredentials;


                }
                else
                {
                    mailCredentials.CreatedDate = DateTime.Now;
                    mailCredentials.CreatedBy = mailCredentials.LoginUserId;
                    mailCredentials.ModifiedBy = mailCredentials.LoginUserId;
                    mailCredentials.ModifiedDate = DateTime.Now;
                    mailCredentials.IsDelete = false;
                    mailCredentials.ScreenName = "Mail Credentials";
                    _context.MailCredentials.Add(mailCredentials);
                    await _context.SaveChangesAsync();
                    return mailCredentials;
                }

               
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(mailCredentials.MCModuleId, mailCredentials.MenuId, "Submited Mail Credentials - Repository", ex.Message, ex.StackTrace, mailCredentials.LoginUserId);
                throw;
            }

        }


        public async Task<MM_MailCredentials> GetMailCredentials(long FacilityId, int ModuleId)
        {
            try
            {
                var existingMailCredentials = await _context.MailCredentials.Where(x => x.IsDelete == false && x.FacilityId == FacilityId && x.ModuleId == ModuleId).FirstOrDefaultAsync();

                return existingMailCredentials;
            }
            catch (DbUpdateException ex)
            {
                return null;
            }

        }
    }
}
