using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using System.Linq.Expressions;
using Microsoft.Extensions.Logging;
using WebAPI.Services.Implementation.Common;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using Microsoft.IdentityModel.Tokens;
using WebAPI.Helpers.Common;
using Azure.Core;

namespace WebAPI.Respository.Implementation.MainMaster
{
    public class CompanyRepo : ICompanyRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        private readonly LicenseGenerator _licenseHelper;

        public CompanyRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
            _licenseHelper = new LicenseGenerator();
        }

        public async Task<PaginatedResponse<Company>> GetAllCompany(CompanyListParams companyListParams)
        {
            try
            {
                var query = _context.Company.AsQueryable();

                // Filter by IsDelete (non-deleted records)
                query = query.Where(c => c.IsDelete == false).OrderByDescending(c => c.ModifiedDate);

                // Apply filter for IsActive if specified
                if (companyListParams.IsActive.HasValue) // Assuming IsActive is nullable boolean
                {
                    query = query.Where(c => c.IsActive == companyListParams.IsActive.Value).OrderByDescending(c=> c.ModifiedDate);
                }

                // Retrieve filtered and paginated result
                var resultQuery = query.Select(c => new Company
                {
                    CompanyId = c.CompanyId,
                    CompanyCode = c.CompanyCode,
                    CompanyName = c.CompanyName,
                    LicenseActivatedDate = c.LicenseActivatedDate,
                    RenewalDate = c.RenewalDate,
                   // LicenseKey = c.LicenseKey,
                    isFooterLogoHide = c.isFooterLogoHide,
                    IsDelete = c.IsDelete,
                    CreatedBy = c.CreatedBy,
                    CreatedDate = c.CreatedDate,
                    ModifiedBy = c.ModifiedBy,
                    ModifiedDate = c.ModifiedDate,
                    ScreenName = c.ScreenName,
                    IsActive = c.IsActive
                });

                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<Company>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<Company>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)companyListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((companyListParams.PageIndex - 1) * companyListParams.PageSize)
                    .Take(companyListParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<Company>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(companyListParams.ModuleId, companyListParams.MenuId, "GetAllCompany", ex.Message, ex.StackTrace, companyListParams.LoginUserId);
                throw;
            }
        }
        public async Task<PaginatedResponse<Company>> GetAllCompanySearch(CompanyListParams companyListParams)
        {
            try
            {
                var query = _context.Company
    .Where(c => !(bool)c.IsDelete) // Filter out deleted records
    .OrderByDescending(c => c.ModifiedDate)
    .Select(c => new Company
    {
        CompanyId = c.CompanyId,
        CompanyCode = c.CompanyCode,
        CompanyName = c.CompanyName,
        LicenseActivatedDate = c.LicenseActivatedDate,
        RenewalDate = c.RenewalDate,
        isFooterLogoHide = c.isFooterLogoHide,
        IsDelete = c.IsDelete,
        CreatedBy = c.CreatedBy,
        CreatedDate = c.CreatedDate,
        ModifiedBy = c.ModifiedBy,
        ModifiedDate = c.ModifiedDate,
        ScreenName = c.ScreenName,
        IsActive = c.IsActive,
        // Set Status based on IsActive
        Status = (bool)c.IsActive ? "Active" : "Expired"
    });

                // Load the data into memory
                var resultlist = await query.ToListAsync();

                // Apply keyword filtering on the resultlist
                if (!string.IsNullOrWhiteSpace(companyListParams.Keyword))
                {
                    var keyword = companyListParams.Keyword.Trim().ToLower();
                    resultlist = resultlist
                        .Where(c => c.CompanyCode.ToLower().Contains(keyword) ||
                                    (c.CompanyName != null && c.CompanyName.ToLower().Contains(keyword)) ||
                                    (c.Status != null && c.Status.ToLower().Contains(keyword)))
                        .ToList();
                }

                // Calculate total records from the filtered list
                var totalRecords = resultlist.Count; // resultlist is now a List<Company>

                // If no records found, return an empty response
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<Company>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<Company>()
                    };
                }


                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)companyListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = resultlist
                    .Skip((companyListParams.PageIndex - 1) * companyListParams.PageSize)
                    .Take(companyListParams.PageSize)
                    .ToList();

                return new PaginatedResponse<Company>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(
                    companyListParams.ModuleId,
                    companyListParams.MenuId,
                    "GetAllCompanySearch",
                    ex.Message,
                    ex.StackTrace,
                    companyListParams.LoginUserId);

                throw;
            }
        }


        //public async Task<PaginatedResponse<Company>> GetAllCompany(CompanyListParams companyListParams)
        //{
        //    try
        //    {
        //        var query = _context.Company.AsQueryable();

        //        // Apply optional filters dynamically 
        //        var filters = new List<Expression<Func<Company, bool>>>
        //        {
        //            c => c.IsDelete == false
        //        };



        //        // Retrieve facilities that are not marked as deleted
        //        var Companies = await _context.Company
        //            .Where(c => c.IsDelete == false)
        //            .ToListAsync();
        //        var resultQuery = from c in query

        //                          where c.IsDelete == false
        //                          select new Company
        //                          {

        //                              CompanyId=c.CompanyId, 
        //                              CompanyCode=c.CompanyCode,
        //                              CompanyName=c.CompanyName,
        //                              LicenseActivatedDate=c.LicenseActivatedDate,
        //                              RenewalDate=c.RenewalDate, 
        //                              LicenseKey=c.LicenseKey, 
        //                              isFooterLogoHide=c.isFooterLogoHide, 
        //                              IsDelete=c.IsDelete,
        //                              CreatedBy=c.CreatedBy,
        //                              CreatedDate=c.CreatedDate, 
        //                              ModifiedBy=c.ModifiedBy,
        //                              ModifiedDate=c.ModifiedDate, 
        //                              ScreenName=c.ScreenName, 
        //                              IsActive=c.IsActive 
        //                          };


        //        var totalRecords = await resultQuery.CountAsync();

        //        // If no records found, return an empty response with TotalPages set to 0
        //        if (totalRecords == 0)
        //        {
        //            return new PaginatedResponse<Company>
        //            {
        //                TotalPages = 0,
        //                TotalRecords = 0,
        //                Records = new List<Company>()
        //            };
        //        }

        //        // Calculate total pages
        //        var totalPages = (int)Math.Ceiling(totalRecords / (double)companyListParams.PageSize);

        //        // Fetch the paginated records
        //        var paginatedRecords = await resultQuery
        //            .Skip((companyListParams.PageIndex - 1) * companyListParams.PageSize)
        //            .Take(companyListParams.PageSize)
        //            .ToListAsync();

        //        return new PaginatedResponse<Company>
        //        {
        //            TotalPages = totalPages,
        //            TotalRecords = totalRecords,
        //            Records = paginatedRecords
        //        };
        //        //  return facilities;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the error details
        //        await _errorLogService.LogErrorAsync(companyListParams.ModuleId, companyListParams.MenuId, "GetAllCompany", ex.Message, ex.StackTrace, companyListParams.LoginUserId);
        //        throw;
        //    }
        //}

        public async Task<Company> GetCompanybyId(long CompanyId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {
                var wares = await _context.Company.Where(u => u.CompanyId == CompanyId && u.IsDelete == false).FirstAsync();

                return wares;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetCompanybyId", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<object> GetLicenseDetailById(long companyId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var todayDate = DateTime.Today; // Get today's date (only date part)

                var companyDetail = await (from C in _context.Company
                                           where (C.IsDelete == false) && C.CompanyId == companyId
                                           select new
                                           {
                                               C.CompanyId,
                                               C.CompanyCode,
                                               C.CompanyName,
                                               C.RenewalDate,
                                               C.IsActive,
                                               LicenseKeyAvailability = string.IsNullOrEmpty(C.LicenseKey) ? "Not Set" : "Available",
                                               LicenseActiveStatus = C.RenewalDate.HasValue && C.RenewalDate.Value.Date > todayDate
                                                   ? "License Active"
                                                   : "License Expired"
                                           }).FirstOrDefaultAsync();


                return companyDetail;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetLicenseDetailById", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }


        public async Task<Company> CreateCompany(Company company)
        {
            try
            {
                company.IsDelete = false;
                company.IsActive = false;
                company.CreatedDate = DateTime.Now;
                company.CreatedBy = company.LoginUserId;
                company.ModifiedDate = DateTime.Now;
                company.ModifiedBy = company.LoginUserId;
                _context.Company.Add(company);
                await _context.SaveChangesAsync();
                return company;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(company.ModuleId, company.MenuId, "CreateCompany - Repository", ex.Message, ex.StackTrace, company.LoginUserId);
                throw;
            }

        }

        public async Task<Company> UpdateCompany(Company company)
        {
            var existingCompany = await _context.Company.FindAsync(company.CompanyId);
            //long eventId = _eventLogService.LogEvent(1, "", company.ModuleId, company.MenuId, "Update", $"Update Company Button Clicked for {company.CompanyName}", company.LoginUserId);
            if (existingCompany == null)
            {
                return null; 
            }

             var originalCompany = existingCompany.Clone();


            _context.Entry(existingCompany).CurrentValues.SetValues(company);

            // Set metadata for tracking
            existingCompany.IsDelete= company.IsDelete;
            existingCompany.CreatedBy = originalCompany.CreatedBy;
            existingCompany.CreatedDate = originalCompany.CreatedDate;
            existingCompany.CompanyName = company.CompanyName;
            existingCompany.ModifiedBy = company.LoginUserId;
            existingCompany.ModifiedDate = DateTime.Now;
            try
            {

                await _context.SaveChangesAsync();

              // _context.AddAuditLogs(eventId, 1, "", (int)company.ModuleId, (int)company.MenuId, company.LoginUserId, originalCompany, company);

                
              //  await _context.SaveChangesAsync();

                return company;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(company.ModuleId, company.MenuId, "UpdateCompany - Repository", ex.Message, ex.StackTrace, company.LoginUserId);
                throw;
            }
        }

        public async Task<Company> DeleteCompany(long CompanyId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.Company
                .FirstOrDefaultAsync(u => u.CompanyId == Convert.ToInt64(CompanyId) && u.IsDelete == false);

            if (entity == null)
            {
                return null;
            }

            entity.IsDelete = true;
            entity.ModifiedBy = LoginUserId;
            entity.ModifiedDate = DateTime.Now;


            try
            {
                await _context.SaveChangesAsync();

                return entity;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // Log error
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteCompany - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<Company> LicenseUpdate(Company company)
        {
            var existingCompany = await _context.Company.FindAsync(company.CompanyId);            
            if (existingCompany == null || company.LicenseKey.IsNullOrEmpty())
            {
                return null;
            }
            try
            {
                var originalCompany = existingCompany.Clone();
                // _context.Entry(originalCompany).CurrentValues.SetValues(company);

                // Set metadata for tracking
                
                existingCompany.CreatedDate = originalCompany.CreatedDate;
                existingCompany.CreatedBy=originalCompany.CreatedBy;
                existingCompany.LicenseKey = company.LicenseKey;
                existingCompany.RenewalDate = company.RenewalDate;
                existingCompany.IsActive = company.IsActive;
                existingCompany.ModifiedBy = company.LoginUserId;
                existingCompany.ModifiedDate = DateTime.Now;


                await _context.SaveChangesAsync();
                //   _context.AddAuditLogs(eventId, company.LoginUserId, originalCompany, company);
                //  await _context.SaveChangesAsync();
               // existingCompany.LicenseKey = null;
                return existingCompany;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(company.ModuleId, company.MenuId, "LicenseUpdate - Repository", ex.Message, ex.StackTrace, company.LoginUserId);
                throw;
            }
        }

        public async Task<List<Company>> GetAllCompanyList()
        {
            try
            {
                var companyList = await _context.Company.Where(x => x.IsDelete == false).ToListAsync();
                return companyList;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
