using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Contracts.Common;
using System.Linq;
using System.ComponentModel.Design;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using Microsoft.EntityFrameworkCore.ValueGeneration;
using WebAPI.Helpers.Common;
//using DocumentFormat.OpenXml.ExtendedProperties;

namespace WebAPI.Services.Implementation.MainMaster
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepo _companyRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;
        private readonly LicenseGenerator _licenseHelper;

        public CompanyService(AppDbContext context, ICompanyRepo companyRepository, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _companyRepository = companyRepository;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
            _licenseHelper = new LicenseGenerator();
        }

        public async Task<Result> GetAllCompany(CompanyListParams companyListParams)
        {
            try
            {

                
                var paginatedResponse = await _companyRepository.GetAllCompany(companyListParams);
                if (paginatedResponse.TotalRecords == 0)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    await _eventLogService.LogEventAsync(companyListParams.HeaderFacility, "", companyListParams.ModuleId, companyListParams.MenuId, "Get All Company", "Searched for All Company", companyListParams.LoginUserId);
                    return new Result
                    {
                        Message = Message.Fetch,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }


            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(companyListParams.ModuleId, companyListParams.MenuId, "GetAllCompany", ex.Message, ex.StackTrace, companyListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> GetAllCompanySearch(CompanyListParams companyListParams)
        {
            try
            {

                
                var paginatedResponse = await _companyRepository.GetAllCompanySearch(companyListParams);
                if (paginatedResponse.TotalRecords == 0)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }
                else
                {
                    await _eventLogService.LogEventAsync(companyListParams.HeaderFacility, "", companyListParams.ModuleId, companyListParams.MenuId, "GetAllCompanySearch", "Searched for All Company", companyListParams.LoginUserId);
                    return new Result
                    {
                        Message = Message.Fetch,
                        Status = Status.Success,
                        Data = paginatedResponse
                    };
                }


            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(companyListParams.ModuleId, companyListParams.MenuId, "GetAllCompanySearch", ex.Message, ex.StackTrace, companyListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        public async Task<Result> GetCompanyById(long CompanyId, long LoginUserId)
        {

            var existingCompany = await (from um in _context.Company
           .Where(u => u.CompanyId == CompanyId).DefaultIfEmpty()
                                          select um).FirstOrDefaultAsync();
            if (existingCompany == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from um in _context.Company
           .Where(u => u.CompanyId == CompanyId)
                                  select um.ModuleId).FirstOrDefaultAsync();

            int menuId = await (from um in _context.Company
           .Where(u => u.CompanyId == CompanyId)
                                select um.MenuId).FirstOrDefaultAsync();

            long DefaultFacility = await (from um in _context.UserMaster
           .Where(u => u.UserId == LoginUserId)
                                select (long)um.DefaultFacilityId).FirstOrDefaultAsync();
            try
            {
                string CompanyName = await (from um in _context.Company
               .Where(u => u.CompanyId == CompanyId)
                                             select um.CompanyName).FirstOrDefaultAsync();


                var company = await _companyRepository.GetCompanybyId(CompanyId, LoginUserId,moduleId, menuId);
                await _eventLogService.LogEventAsync(DefaultFacility, "",moduleId, menuId, "Get Company By Id", $"Searched for Company {CompanyName}", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = company
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "Company", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetLicenseDetailById(long companyId, long LoginUserId, int ModuleId, int MenuId)
        {

            var existingCompany = await (from um in _context.Company
           .Where(u => u.CompanyId == companyId).DefaultIfEmpty()
                                         select um).FirstOrDefaultAsync();
            long DefaultFacility = await (from um in _context.UserMaster
          .Where(u => u.UserId == LoginUserId)
                                          select (long)um.DefaultFacilityId).FirstOrDefaultAsync();
            if (existingCompany == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            try
            {
                string CompanyName = await (from um in _context.Company
               .Where(u => u.CompanyId == companyId)
                                            select um.CompanyName).FirstOrDefaultAsync();


                var company = await _companyRepository.GetLicenseDetailById(companyId, LoginUserId, ModuleId, MenuId);
                await _eventLogService.LogEventAsync(DefaultFacility, "",ModuleId, MenuId, "Get License Detail", $"Searched for Company license Detail {CompanyName} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = company
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Company", "GetLicenseDetailById", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateCompany(Company company)
        {
            try
            {
                // Check if CompanyCode or CompanyName already exists
                bool isCompanyCodeExists = await _context.Company
                    .AnyAsync(x => x.IsDelete == false && x.CompanyCode == company.CompanyCode);

                bool isCompanyNameExists = await _context.Company
                    .AnyAsync(x => x.IsDelete == false && x.CompanyName == company.CompanyName);

                if (isCompanyCodeExists && isCompanyNameExists)
                {
                    return new Result
                    {
                        Message = "Company Code and Company Name already exist.",
                        Status = Status.Success,
                        Data = null
                    };
                }
                else if (isCompanyCodeExists)
                {
                    return new Result
                    {
                        Message = "Company Code already exists.",
                        Status = Status.Success,
                        Data = null
                    };
                }
                else if (isCompanyNameExists)
                {
                    return new Result
                    {
                        Message = "Company Name already exists.",
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Create the company
                var createdFacility = await _companyRepository.CreateCompany(company);

                long DefaultFacility = await _context.UserMaster
                    .Where(u => u.UserId == company.LoginUserId)
                    .Select(u => (long)u.DefaultFacilityId)
                    .FirstOrDefaultAsync();

                long eventId = _eventLogService.LogEvent(
                    DefaultFacility, "", company.ModuleId, company.MenuId, "Create",
                    $"Created company: {company.CompanyName}", company.LoginUserId
                );

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = company
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(company.ModuleId, company.MenuId, "Company",
                    "Create company", ex.Message, company.LoginUserId);

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateCompany(Company company)
        {
            
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existingCompany = _context.Company.Find(company.CompanyId);
                if (existingCompany == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                // Call the repository to update the facility and capture the modified entity
                var updatedCompany = await _companyRepository.UpdateCompany(company);
                if (updatedCompany == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                var olduserdata = existingCompany.Clone();

                long DefaultFacility = await (from um in _context.UserMaster
                .Where(u => u.UserId == company.LoginUserId)
                                              select (long)um.DefaultFacilityId).FirstOrDefaultAsync();

                long eventId = _eventLogService.LogEvent(DefaultFacility, "", company.ModuleId, company.MenuId, "Update", $"Updated Company {company.CompanyName}", company.LoginUserId);
                _context.AddAuditLogs(eventId, DefaultFacility, "", company.ModuleId, company.MenuId, company.LoginUserId, olduserdata, company);
                

                await transaction.CommitAsync();
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = company
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(company.ModuleId, company.MenuId, "UpdateCompany - Service",
                    ex.Message, ex.StackTrace, company.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DeleteCompany(long companyId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;
            

            var existingCompany = await (from um in _context.Company
                   .Where(u => u.CompanyId == companyId)
                   .DefaultIfEmpty()
                    select um).FirstOrDefaultAsync();


            long DefaultFacility = await (from um in _context.UserMaster
                .Where(u => u.UserId == LoginUserId)
                                          select (long)um.DefaultFacilityId).FirstOrDefaultAsync();


            // var existingCompany = await _facilityRepository.DeleteFacility(facilityId, LoginUserId,moduleId,menuId);
            if (existingCompany == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = companyId.ToString()

                };
            }

            try
            {
                //var originalValues = _context.Entry(existingCompany).OriginalValues.Clone();

                existingCompany.IsDelete = true;
                await _companyRepository.DeleteCompany(companyId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(DefaultFacility, "", moduleId, MenuId, "Delete", $"Deleted Company {existingCompany.CompanyName}", LoginUserId);


                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = companyId.ToString()

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Company", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> LicenseUpdate(Company company)
        {
          //  using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                //long eventId = _eventLogService.LogEvent(1, "",facility.ModuleId, facility.MenuId, "Update", $"Update facility Button Clicked for {facility.FacilityName}", facility.LoginUserId);

                // Call the repository to update the facility and capture the modified entity
               
                var decryptedData = _licenseHelper.DecryptLicenseKey(company.LicenseKey);
                decryptedData.TryGetValue("CompanyCode", out string companyCode);
                if (companyCode == company.CompanyCode)
                {
                    decryptedData.TryGetValue("ValidityDate", out string validityDateStr);
                    DateTime validityDate = DateTime.ParseExact(validityDateStr, "dd-MM-yyyy", null);
                    if (validityDate <= DateTime.Today)
                    {
                        return new Result
                        {
                            Message = Message.InvalidLicense,
                            Status = Status.Success,
                            Data = company
                        };
                    }
                    company.RenewalDate = validityDate;
                    company.IsActive = true;                    
                    var updatedCompany = await _companyRepository.LicenseUpdate(company);
                    if (updatedCompany == null)
                    {
                        return new Result
                        {
                            Message = Message.NoRecord,
                            Status = Status.Success,
                            Data = company
                        };
                    }
                    // _context.AddAuditLogs(eventId, facility.LoginUserId, updatedFacility,facility);
                    //await _context.SaveChangesAsync(); // Save the audit logs

                    // await transaction.CommitAsync();
                    long DefaultFacility = await (from um in _context.UserMaster
                .Where(u => u.UserId == company.LoginUserId)
                                                  select (long)um.DefaultFacilityId).FirstOrDefaultAsync();

                    long eventId = _eventLogService.LogEvent(DefaultFacility, "", company.ModuleId, company.MenuId, "License Update", $"License Key Updated Company {company.CompanyName}", company.LoginUserId);
                    //long eventId = _eventLogService.LogEvent(company., "", company.ModuleId, company.MenuId, "License Update", $"License Key updated for Company -  {company.CompanyName}", company.LoginUserId);
                    return new Result
                    {
                        Message = Message.Update,
                        Status = Status.Success,
                        Data = updatedCompany.CompanyCode
                    };
                }
                else
                {
                    return new Result
                    {
                        Message = Message.InvalidLicense,
                        Status = Status.Failure,
                        Data = company
                    };
                }
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(company.ModuleId, company.MenuId, "LicenseUpdate - Service",
                    ex.Message, ex.StackTrace, company.LoginUserId);

               // await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.InvalidLicense,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }


    }

}
