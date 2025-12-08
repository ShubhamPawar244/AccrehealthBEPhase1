using System.Linq;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models.MainMaster;
using DocumentFormat.OpenXml.Bibliography;
using System.Diagnostics;

namespace WebAPI.Respository.Implementation.MainMaster
{
    public class PasswordPolicyRepo : IPasswordPolicyRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public PasswordPolicyRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<object> GetPasswordPolicy()
        {
            try
            {
                var resultList = await _context.PasswordPolicy.FirstOrDefaultAsync();

                return resultList;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<PasswordPolicy> CreatePasswordPolicy(PasswordPolicy passwordPolicy)
        {
            try
            {
                passwordPolicy.CreatedDate = DateTime.Now;
                passwordPolicy.CreatedBy = passwordPolicy.LoginUserId; passwordPolicy.IsDelete = false;
                passwordPolicy.ModifiedDate = null; passwordPolicy.ModifiedBy = null;
                _context.PasswordPolicy.Add(passwordPolicy);
                await _context.SaveChangesAsync();
                return passwordPolicy;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(passwordPolicy.ModuleId, passwordPolicy.MenuId, "CreatePasswordPolicy - Repository", ex.Message, ex.StackTrace, passwordPolicy.LoginUserId);
                return null;
            }
        }

        public async Task<PasswordPolicy> UpdatePasswordPolicy(PasswordPolicy passwordPolicy)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var existingPasswordPolicy = await _context.PasswordPolicy.FirstOrDefaultAsync();
            long eventId = _eventLogService.LogEvent(passwordPolicy.FacilityId, "", passwordPolicy.ModuleId, passwordPolicy.MenuId, "Update", $"Update Password Policy Button Clicked", passwordPolicy.LoginUserId);
            if (existingPasswordPolicy == null)
            {
                return null; // Password Policy not found
            }

            var originalPasswordPolicy = existingPasswordPolicy.Clone(); // Cloning original for comparison           

            // Set metadata for tracking
            passwordPolicy.ModifiedBy = passwordPolicy.LoginUserId;
            passwordPolicy.ModifiedDate = DateTime.Now;
            passwordPolicy.IsDelete = false;
            passwordPolicy.CreatedBy = existingPasswordPolicy.CreatedBy;
            passwordPolicy.CreatedDate = existingPasswordPolicy.CreatedDate;

            // Update the values from the provided passwordPolicy object
            _context.Entry(existingPasswordPolicy).CurrentValues.SetValues(passwordPolicy);
            try
            {

                await _context.SaveChangesAsync();

                await _context.SaveChangesAsync();

                _context.AddAuditLogs(eventId, passwordPolicy.FacilityId, "", passwordPolicy.ModuleId, passwordPolicy.MenuId, passwordPolicy.LoginUserId, originalPasswordPolicy, passwordPolicy);
                await transaction.CommitAsync();

                return passwordPolicy;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await _errorLogService.LogErrorAsync(passwordPolicy.ModuleId, passwordPolicy.MenuId, "UpdatePasswordPolicy - Repository", ex.Message, ex.StackTrace, passwordPolicy.LoginUserId);

                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<string> CheckPasswordPolicy(PasswordMaster passwordMaster)
        {
            string message = "";
            try
            {
                var passwordPolicy = await _context.PasswordPolicy.FirstOrDefaultAsync();

                if (passwordPolicy != null && passwordMaster.password != null)
                {
                    int lowerAlphabetCount = 0, upperAlphabetCount = 0, digitCount = 0;

                    foreach (char c in passwordMaster.password)
                    {
                        if (char.IsLower(c))
                        {
                            lowerAlphabetCount += 1;
                        }
                        if (char.IsUpper(c))
                        {
                            upperAlphabetCount += 1;
                        }
                        if (char.IsNumber(c))
                        {
                            digitCount += 1;
                        }
                    }

                    if (passwordMaster.password.Count() < passwordPolicy.MinLength) { message = "Password Length Requirement Not Met"; }
                    else if (lowerAlphabetCount < passwordPolicy.MinLowerAlphabets) { message = "Password Lower Alphabets Requirement Not Met"; }
                    else if (upperAlphabetCount < passwordPolicy.MinUpperAlphabets) { message = "Password Upper Alphabets Requirement Not Met"; }
                    else if (digitCount < passwordPolicy.MinDigits) { message = "Password Digit Requirement Not Met"; }
                    else { message = "Success"; }
                }
                else { message = "Fill Password Policy"; }

                return message;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(passwordMaster.ModuleId, passwordMaster.MenuId, "CheckPasswordPolicy - Repository", ex.Message, ex.StackTrace, (int)passwordMaster.LoginUserId);
                throw;
            }
        }
    }
}
