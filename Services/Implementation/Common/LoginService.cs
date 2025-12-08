using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Org.BouncyCastle.Utilities.Encoders;
using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Configuration;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;

namespace WebAPI.Services.Implementation.Common
{
    public class LoginService : ILoginService
    {
        private readonly ILoginRepo _moduleRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;
        private readonly IStaffRepo _staffRepository;

        //Constructor Dependency Injection
        public LoginService(ILoginRepo moduleRepository, AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService, IStaffRepo staffRepository)
        {
            _moduleRepository = moduleRepository;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
            _staffRepository = staffRepository;
        }

        public async Task<UserAuthResult> AuthenticateUser(string EmailId, string ADUserLogonName, string EmployeeID, string Password, string Provider, string IpAddress)
        {
            return await _moduleRepository.AuthenticateUser(EmailId, ADUserLogonName, EmployeeID, Password, Provider, IpAddress);
        }
        public async Task<UserDetail> getUserDetail(string EmployeeId)
        {
            return await _moduleRepository.getUserDetail(EmployeeId);
        }
        public async Task<UserDetailReset> getResetPasswordUserDetail(string EmployeeId)
        {
            //string base64EmployeeId = ConvertToBase64(EmployeeId);

            return await _moduleRepository.getResetPasswordUserDetail(EmployeeId);
        }

        public async Task<Result> getAllMenu(string EmployeeId, long FacilityId)
        {
            try
            {
               // await _eventLogService.LogEventAsync(0, "",1, 1, "Get All Menu", "Searched for All Menu", username);

                var menus = await _moduleRepository.getAllMenu(EmployeeId,FacilityId);
                //var activemenus = menus.Where(f => f.IsDelete==false).ToList();

                if (!menus.Any()) // Use .Any() to check if the collection is empty
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Failure,
                        Data = null
                    };
                }
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = menus
                };

            }
            catch (Exception ex)
            {
                var ModuleId = 1;
                var MenuId = 1;
                // Log the error
               // await _errorLogService.LogErrorAsync(1, 1, "GetAllMenu", ex.Message, ex.StackTrace, username);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
           
        }
        public async Task<object> getFacilityRBAC(string EmployeeId)
        {
            try
            {
                // Call repository to fetch data
                var facilityDetail = await _moduleRepository.getFacilityRBAC(EmployeeId);



                return facilityDetail;
                
            }
            catch (Exception ex)
            {
                // Log the error here (optional)
                // Rethrow the exception to let the controller handle it
                throw new Exception("An error occurred while fetching the facility data.", ex);
            }
        }
        public async Task<Result> getLicenseDetail(string CompanyCode)
        {
            try
            {
                var licenseDetail = await _moduleRepository.getLicenseDetail(CompanyCode);

                if (licenseDetail != null)
                {
                    // Check if both dates are available
                    if (licenseDetail.IssueDate.HasValue && licenseDetail.ExpiryDate.HasValue)
                    {
                        // Calculate DaysToExpire by explicitly accessing Value and getting the difference in days
                        var timeSpan = licenseDetail.ExpiryDate.Value - DateTime.Now; //licenseDetail.IssueDate.Value;
                        licenseDetail.DaysToExpire = Convert.ToInt32(timeSpan.TotalDays);
                    }
                    else
                    {
                        // Set DaysToExpire as null if either date is missing
                        licenseDetail.DaysToExpire = null;
                    }
                }
                return new Result
                {
                    Status = Status.Success,
                    Message = "License details fetched successfully",
                    Data = licenseDetail
                };
            }
            catch (Exception ex)
            {
                // Log the error here (optional)
                // Rethrow the exception to let the controller handle it
                throw new Exception("An error occurred while fetching the license data.", ex);
            }
        }

        public async Task<Result> getADDetail()
        {
            try
            {
                var Detail = await _moduleRepository.getADDetail();

                return new Result
                {
                    Status = Status.Success,
                    Message = "Page Load details fetched successfully",
                    Data = Detail
                };
            }
            catch (Exception ex)
            {
                // Log the error here (optional)
                // Rethrow the exception to let the controller handle it
                throw new Exception("An error occurred while fetching the Page Load data.", ex);
            }
        }

        public async Task<Result> getAzureDetails(string CompanyCode)
        {
            try
            {
                var azureDetail = await _moduleRepository.getAzureDetails(CompanyCode);
                return new Result
                {
                    Status = Status.Success,
                    Message = "Azure details fetched successfully",
                    Data = azureDetail
                };
            }
            catch (Exception ex)
            {
                // Log the error here (optional)
                // Rethrow the exception to let the controller handle it
                throw new Exception("An error occurred while fetching the Azure data.", ex);
            }
        }

        public async Task<Result> ForgotPasswordMailTrigger(string employeeId)
        {
            try
            {
                var returnMessage = await _staffRepository.ForgotPasswordMailTrigger(employeeId);

                if (returnMessage == "")
                {
                    return new Result
                    {
                        Status = Status.Failure,
                        Message = "",
                        Data = null
                    };
                }
                else
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = returnMessage,
                        Data = returnMessage
                    };
                }
            }
            catch (Exception ex)
            {
                // Log the error here (optional)
                // Rethrow the exception to let the controller handle it
                throw new Exception("Forgot Password Mail Trigger", ex);
            }
        }
        public async Task<Result> StaffAccessLock(string EmployeeId)
        {
            try
            {

                var returnMessage = await _moduleRepository.StaffAccessLock(EmployeeId);

                if (returnMessage == "")
                {
                    return new Result
                    {
                        Status = Status.Failure,
                        Message = "",
                        Data = null
                    };
                }
                else
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = "Staff Locked..",
                        Data = null
                    };
                }
            }
            catch (Exception ex)
            {
                // Log the error here (optional)
                // Rethrow the exception to let the controller handle it
                throw new Exception("Staff Access Lock", ex);
            }
        }

        public async Task<Result> TriggerOTPMail(UserMailOTP userMailOTP)
        {
            try
            {
                var mailDetail = await _moduleRepository.TriggerOTPMail(userMailOTP);
                if (mailDetail == "Success")
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.Success,
                        Data = null
                    };
                }
                else
                {
                    return new Result
                    {
                        Status = Status.Failure,
                        Message = Message.Failure,
                        Data = null
                    };
                }

            }
            catch (Exception ex)
            {
                // Log the error here (optional)
                // Rethrow the exception to let the controller handle it
                throw new Exception("An error occurred while sending mail.", ex);
            }
        }

        public async Task<Result> ResetPasswordAsync(ResetPasswordModel model)
        {
            try
            {
                // Convert password to Base64
                //string base64Password = ConvertToBase64(model.Password);

                //byte[] data = Convert.FromBase64String(model.Password);
                //string decodedPassword = Encoding.UTF8.GetString(data);

                // Update User Password and Log Change
                bool isUpdated = await _moduleRepository.UpdatePasswordAsync(model.EmployeeId, model.Password);

                if (!isUpdated)
                {
                    return new Result
                    {
                        Status = Status.Failure,
                        Message = Message.Failure,
                        Data = null
                    };
                }

                return new Result
                {
                    Status = Status.Success,
                    Message = Message.Success,
                    Data = null
                };
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while sending mail.", ex);
            }
        }

        public async Task LogAsync(string ipAddress, string macAddress, string systemName)
        {
            await _moduleRepository.LogAsync(ipAddress, macAddress, systemName);
        }
    }
}
