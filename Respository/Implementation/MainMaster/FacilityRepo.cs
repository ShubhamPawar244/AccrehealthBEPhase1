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
using DocumentFormat.OpenXml.Wordprocessing;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace WebAPI.Respository.Implementation.MainMaster
{
    public class FacilityRepo : IFacilityRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
       



        public FacilityRepo(AppDbContext context,IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }



        public async Task<Facility> CreateFacility(Facility facility)
        {
            try
            {
                facility.CreatedDate = DateTime.Now;
                facility.CreatedBy = facility.LoginUserId;
                facility.ModifiedBy= facility.LoginUserId;
                facility.ModifiedDate= DateTime.Now;
                facility.IsDelete = false;
                //facility.IsActive = true;
                facility.ScreenName = "Contact Information Master";
                facility.RegionId = facility.RegionId;
                _context.Facility.Add(facility);
                _context.SaveChanges();
                long eventId = _eventLogService.LogEvent(2, "", facility.ModuleId, facility.MenuId, "Create", $"Created facility: {facility.FacilityName}", facility.LoginUserId);
                return facility;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(facility.ModuleId,facility.MenuId, "CreateFacility - Repository", ex.Message, ex.StackTrace,facility.LoginUserId);
                throw;
            }

        }

        public async Task<Facility> UpdateFacility(Facility facility)
        {
            var existingFacility = await _context.Facility.FindAsync(facility.FacilityId);
            
            if (existingFacility == null)
            {
                return null; // Facility not found
            }

            var oldfacilitydata = existingFacility.Clone();  //Cloning original for comparison

            // Update the values from the provided facility object
            _context.Entry(existingFacility).CurrentValues.SetValues(facility);

            // Set metadata for tracking
            existingFacility.IsDelete = oldfacilitydata.IsDelete;
            existingFacility.CreatedDate = oldfacilitydata.CreatedDate;
            existingFacility.CreatedBy = oldfacilitydata.CreatedBy;
            existingFacility.ModifiedBy = facility.LoginUserId;
            existingFacility.ModifiedDate = DateTime.Now;
            existingFacility.IsDelete = false;
            existingFacility.RegionId = facility.RegionId;
            //existingFacility.IsActive = true;
            existingFacility.ScreenName = "Contact Information Master";
            try
            {
                _context.SaveChanges();
                long eventId = _eventLogService.LogEvent(2,"",facility.ModuleId, facility.MenuId, "Update", $"Updated facility for {facility.FacilityName}", facility.LoginUserId);
                _context.AddAuditLogs(eventId,2,"", facility.ModuleId, facility.MenuId, facility.LoginUserId, oldfacilitydata, facility);
                return facility;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                
                await _errorLogService.LogErrorAsync(facility.ModuleId, facility.MenuId, "UpdateFacility - Repository", ex.Message, ex.StackTrace, facility.LoginUserId);
                throw;
            }
        }

        public async Task<Facility> DeleteFacility(long FacilityId,long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.Facility
                .FirstOrDefaultAsync(u => u.FacilityId == Convert.ToInt64(FacilityId) && u.IsDelete == false);

            if (entity == null)
            {
                return null; 
            }

            entity.IsDelete = true;
            entity.ModifiedBy = LoginUserId;
            entity.ModifiedDate= DateTime.Now;


            try
            {
                _context.SaveChanges();
                long eventId = _eventLogService.LogEvent(2, "", moduleId, MenuId, "Delete", $"Deleted facility - {entity.FacilityCode}", LoginUserId);
                return entity;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // Log error
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteFacility - Repository", ex.Message, ex.StackTrace,LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<Facility>> GetAllFacility(FacilityListParams facilityListParams)
        {
            try
            {
                var query = _context.Facility.AsQueryable();

                // Apply optional filters dynamically
                //var filters = new List<Expression<Func<Facility, bool>>>
                //{
                //    c => c.IsDelete == false
                //};

                query = query.Where(c => c.IsDelete == false).OrderByDescending(c => c.ModifiedDate);


                // Retrieve facilities that are not marked as deleted
                //var facilities = await _context.Facility
                //    .Where(c => c.IsDelete == false)
                //    .OrderByDescending(c=> c.ModifiedDate)
                //    .ToListAsync();
                var resultQuery = from F in query
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  //join U in _context.UserMaster on 
                                  where F.IsDelete==false 
                                  select new Facility {
                                  FacilityId=F.FacilityId,
                                  FacilityCode=F.FacilityCode,
                                  FacilityName=F.FacilityName,
                                  FacilityDetail=C.CompanyName +" - "+F.FacilityName,
                                  CompanyId=F.CompanyId,
                                  CompanyName=C.CompanyName,
                                  LogoPath=F.LogoPath,
                                  Email=F.Email,
                                  TelephoneNumber=F.TelephoneNumber,
                                  Address=F.Address,
                                  WebsiteURL=F.WebsiteURL,
                                  Fax=  F.Fax,
                                  MobileNumber=F.MobileNumber,
                                  ContactPersonName=F.ContactPersonName,
                                  ContactPersonEmail=F.ContactPersonEmail,
                                  ContactPersonMobile=  F.ContactPersonMobile,
                                  MailType=F.MailType,
                                  MailHost=F.MailHost,
                                  MailPortNumber=F.MailPortNumber,
                                  EnableSSL=F.EnableSSL,
                                  EnableTLS=F.EnableTLS,
                                  TenantID=F.TenantID,
                                  ClientID=F.ClientID,
                                  ClientSecret=F.ClientSecret,
                                  IsActive=F.IsActive,
                                  IsDelete=F.IsDelete,
                                  status = Convert.ToBoolean(F.IsActive) ? "Active" : "InActive",
                                  ScreenName =F.ScreenName
                                  };


                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<Facility>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<Facility>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)facilityListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((facilityListParams.PageIndex - 1) * facilityListParams.PageSize)
                    .Take(facilityListParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<Facility>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(facilityListParams.ModuleId, facilityListParams.MenuId, "GetAllFacility", ex.Message, ex.StackTrace, facilityListParams.LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<Facility>> GetAllFacilitySearch(FacilityListParams facilityListParams)
        {
            try
            {
                var query = _context.Facility.AsQueryable();

                var filters = new List<Expression<Func<Facility, bool>>>
                {
                    c => c.IsDelete == false
                };
                // query = query.Where(c => c.IsDelete == false).OrderByDescending(c => c.ModifiedDate);
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from F in query
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  //join U in _context.UserMaster on 
                                  where F.IsDelete == false
                                  select new Facility
                                  {
                                      FacilityId = F.FacilityId,
                                      FacilityCode = F.FacilityCode,
                                      FacilityName = F.FacilityName,
                                      FacilityDetail = C.CompanyName + " - " + F.FacilityName,
                                      CompanyId = F.CompanyId,
                                      CompanyName = C.CompanyName,
                                      LogoPath = F.LogoPath,
                                      Email = F.Email,
                                      TelephoneNumber = F.TelephoneNumber,
                                      Address = F.Address,
                                      WebsiteURL = F.WebsiteURL,
                                      Fax = F.Fax,
                                      MobileNumber = F.MobileNumber,
                                      ContactPersonName = F.ContactPersonName,
                                      ContactPersonEmail = F.ContactPersonEmail,
                                      ContactPersonMobile = F.ContactPersonMobile,
                                      MailType = F.MailType,
                                      MailHost = F.MailHost,
                                      MailPortNumber = F.MailPortNumber,
                                      EnableSSL = F.EnableSSL,
                                      EnableTLS = F.EnableTLS,
                                      TenantID = F.TenantID,
                                      ClientID = F.ClientID,
                                      ClientSecret = F.ClientSecret,
                                      IsActive = F.IsActive,
                                      IsDelete = F.IsDelete,
                                      status = Convert.ToBoolean(F.IsActive) ? "Active" : "InActive",
                                      ScreenName = F.ScreenName
                                  };


                // Load the data into memory
                var resultlist = await resultQuery.ToListAsync();

                // Apply keyword filtering on the resultlist
                if (!string.IsNullOrWhiteSpace(facilityListParams.Keyword))
                {
                    var keyword = facilityListParams.Keyword.Trim().ToLower();
                    resultlist = resultlist
                        .Where(c => c.FacilityCode != null && c.FacilityCode.ToLower().Contains(keyword) ||
                                   c.CompanyName != null && c.CompanyName.ToLower().Contains(keyword) ||
                                    c.FacilityName != null && c.FacilityName.ToLower().Contains(keyword)||
                                    c.Email != null && c.Email.ToLower().Contains(keyword)||
                                     c.ContactPersonName != null && c.ContactPersonName.ToLower().Contains(keyword)||
                                    c.status != null && c.status.ToLower().Contains(keyword)
                                    )
                        .ToList();
                }

                // Calculate total records from the filtered list
                var totalRecords = resultlist.Count; // resultlist is now a List<Company>

                // If no records found, return an empty response
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<Facility>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<Facility>()
                    };
                }


                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)facilityListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = resultlist
                    .Skip((facilityListParams.PageIndex - 1) * facilityListParams.PageSize)
                    .Take(facilityListParams.PageSize)
                    .ToList();

                return new PaginatedResponse<Facility>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };

            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(facilityListParams.ModuleId, facilityListParams.MenuId, "GetAllFacility", ex.Message, ex.StackTrace, facilityListParams.LoginUserId);
                throw;
            }
        }

        public async Task<object> GetFacilityByID(long FacilityId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {
                //var wares = await _context.Facility.Where(u => u.FacilityId == FacilityId && u.IsDelete == false).FirstAsync();

                var facility = await (from F in _context.Facility
                                join C in _context.Company on F.CompanyId equals C.CompanyId
                                join CB in _context.UserMaster on F.CreatedBy equals CB.UserId
                                join MB in _context.UserMaster on F.ModifiedBy equals MB.UserId
                                where F.FacilityId == FacilityId && F.IsDelete == false
                                select new { 
                                F.FacilityCode,
                                F.FacilityId,
                                F.FacilityName,
                                C.CompanyName,
                                C.CompanyId,
                                F.LogoPath,
                                F.Email,
                                F.TelephoneNumber,
                                F.Address,
                                F.WebsiteURL,
                                F.Fax,
                                F.MobileNumber,
                                F.ContactPersonName,
                                F.ContactPersonMobile,
                                F.ContactPersonEmail,
                                F.MailType,
                                F.MailPortNumber,
                                F.MailHost,
                                F.EnableSSL,
                                F.EnableTLS,
                                F.TenantID,
                                F.ClientID,
                                F.ClientSecret,
                                CreatedBy=CB.UserName,
                                ModifiedBy=MB.UserName,
                                status = Convert.ToBoolean(F.IsActive) ? "Active" : "InActive",
                                F.IsActive,
                                F.IsDelete,
                                F.ScreenName,
                                F.RegionId
                                }).FirstOrDefaultAsync();


                return facility;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetFacilitybyID", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> GetQueryExecution(FacilityListParams facilityListParams)
        {
            try
            {
                var query = _context.Facility.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<UserMaster, bool>>>
                {
                    c => c.IsDelete == false
                };



                // Retrieve facilities that are not marked as deleted
                var facilities = await _context.Facility
                    .Where(c => c.IsDelete == false)
                    .ToListAsync();
                var resultQuery = from F in query
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  //join U in _context.UserMaster on 
                                  where F.IsDelete == false
                                  select new Facility
                                  {
                                      FacilityId = F.FacilityId,
                                      CompanyName = C.CompanyName,
                                      FacilityName = F.FacilityName,
                                      FacilityCode = F.FacilityCode,
                                      Email = F.Email,
                                      status = Convert.ToBoolean(F.IsActive) ? "Active" : "InActive"
                                  };
                var resultList = await resultQuery.ToListAsync();
                // Handle SecondaryDesignationID split and fetch related designations
                var processedResults = resultList.Select(r =>
                {                   
                    return new
                    {
                        r.FacilityId,
                        r.CompanyName,
                        r.FacilityName,
                        r.FacilityCode, 
                        r.Email,
                        r.status
                    };
                }).ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(facilityListParams.ModuleId, facilityListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, facilityListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> DownloadData(FacilityListParams facilityListParams)
        {
            try
            {
                var query = _context.Facility
                    .Where(F => F.IsDelete == false).OrderByDescending(F => F.ModifiedDate)
                    .Join(_context.Company, F => F.CompanyId, C => C.CompanyId, (F, C) => new FacilityDataDownload
                    {
                        CompanyName = C.CompanyName,
                        FacilityName = F.FacilityName,
                        FacilityCode = F.FacilityCode,
                        Email = F.Email,
                        ContactPersonName= F.ContactPersonName,
                        status = Convert.ToBoolean(F.IsActive) ? "Active" : "InActive"
                    });

                var resultList = await query.ToListAsync();
                if (!string.IsNullOrWhiteSpace(facilityListParams.Keyword))
                {
                    var keyword = facilityListParams.Keyword.Trim().ToLower();
                    resultList = resultList
                        .Where(c => c.FacilityCode != null && c.FacilityCode.ToLower().Contains(keyword) ||
                                   c.CompanyName != null && c.CompanyName.ToLower().Contains(keyword) ||
                                    c.FacilityName != null && c.FacilityName.ToLower().Contains(keyword) ||
                                    c.Email != null && c.Email.ToLower().Contains(keyword) ||
                                     c.ContactPersonName != null && c.ContactPersonName.ToLower().Contains(keyword) ||
                                    c.status != null && c.status.ToLower().Contains(keyword)
                                    )
                        .ToList();
                }

                // Apply serial numbers on the client side
                var processedResults = resultList
                    .Select((item, index) => new
                    {
                        SNo = index + 1, // Serial number starting from 1
                        item.CompanyName,
                        item.FacilityName,
                        item.FacilityCode,
                        item.Email,
                        item.ContactPersonName,
                        item.status
                    })
                    .ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(
                    facilityListParams.ModuleId,
                    facilityListParams.MenuId,
                    "FacilityDownloadData - Repository",
                    ex.Message,
                    ex.StackTrace,
                    facilityListParams.LoginUserId
                );
                throw;
            }
        }

        public async Task<List<Facility>> GetAllFacilityList()
        {
            try
            {
                var facilityList = await _context.Facility.Where(x => x.IsDelete == false).ToListAsync();
                return facilityList;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                // Region List
                var regionList = await (from F in _context.RegionList
                                          where F.IsDelete == false
                                          select new
                                          {
                                              F.RegionId,
                                              F.RegionCode,
                                              F.RegionName
                                          }).OrderBy(f => f.RegionName).ToListAsync();

                // Construct the final JSON response
                var response = new
                {
                    RegionList = regionList
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }
    }
}
