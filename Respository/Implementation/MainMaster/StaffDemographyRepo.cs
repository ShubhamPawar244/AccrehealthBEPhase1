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
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Bibliography;
using WebAPI.Services.Implementation.Common;
using System.Text;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Respository.Implementation.Common;
using WebAPI.Helpers.Common;
using Newtonsoft.Json;
using Microsoft.IdentityModel.Tokens;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Reflection;
using Microsoft.AspNetCore.Identity;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.ComponentModel;
using WebAPI.Models.Incident;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.VariantTypes;
using System.Net.Mail;


namespace WebAPI.Respository.Implementation.MainMaster
{
    public class StaffDemographyRepo : IStaffDemographyRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        protected IEventLogService _eventLogService;
        protected ISendNotification _sendNotification;

        public StaffDemographyRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService, ISendNotification sendNotification)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
            _sendNotification = sendNotification;
        }

        public async Task<List<MM_Tabs>> ReorderStaffDemographyTabs(List<MM_Tabs> StaffDemographyTabs)
        {
            try
            {
                foreach (var StaffDemographyTab in StaffDemographyTabs)
                {
                    var existing = await _context.StaffDemographyTab.FindAsync(StaffDemographyTab.TabId);

                    if (existing != null)
                    {

                        existing.SequenceOrder = StaffDemographyTab.SequenceOrder;
                        existing.ModifiedBy = StaffDemographyTab.LoginUserId;
                        existing.ModifiedDate = DateTime.Now;
                    }
                }

                await _context.SaveChangesAsync();
                return StaffDemographyTabs;
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Repository", ex.Message, ex.StackTrace, categoryAffected.LoginUserId);
                throw;
            }
        }

        public async Task<object> PageLoadStaffDemographyData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId)
        {
            try
            {
                // Facility List
                var staffDemographyList = await (from sd in _context.StaffDemography
                                                 join tab in _context.StaffDemographyTab
                                                 on sd.TabId equals tab.TabId
                                                 join um in _context.UserMaster
                                                 on sd.UserId equals um.UserId
                                                 where sd.FacilityId == HeaderFacilityId
                                                 select new
                                                 {
                                                     sd.TabId,
                                                     tab.TabName,
                                                     sd.Title,
                                                     sd.Institute,
                                                     sd.CountryId,
                                                     sd.FromDate,
                                                     sd.ToDate,
                                                     sd.IssueDate,
                                                     sd.ExpiryDate,
                                                     sd.OriginalFileName,
                                                     sd.AutogenFileName,                                                    
                                                     sd.FilePath,
                                                     um.EmployeeID,
                                                     sd.IsLatestCertificate,
                                                     sd.HRVerificationId,
                                                     sd.FormStatus,
                                                     sd.UserId,
                                                     sd.Lno,
                                                     sd.AdditionalTabId,
                                                     sd.HRAutogenFileName,
                                                     sd.HROriginalFileName,
                                                     sd.HRFilePath,
                                                     sd.CreatedBy,
                                                     sd.CreatedDate,
                                                     sd.ModifiedBy,
                                                     sd.ModifiedDate,
                                                     sd.ScreenName,
                                                     sd.FacilityId
                                                 })
                                 .OrderBy(sd => sd.TabId)
                                 .ToListAsync();

                // Staff Category List
                var staffCategoryList = await (from D in _context.StaffCategory
                                               where D.IsDelete == false && D.StaffCategoryId != 1 && D.FacilityId == HeaderFacilityId
                                               orderby D.StaffCategoryName
                                               select new
                                               {
                                                   D.StaffCategoryId,
                                                   D.StaffCategoryName,
                                                   D.IsPhysician
                                               }).OrderBy(f => f.StaffCategoryName).ToListAsync();




                // Construct the final JSON response
                var response = new
                {
                    StaffDemographyList = staffDemographyList,
                    StaffCategoryList = staffCategoryList
                    
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadStaffDemographyData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<List<MM_StaffDemography>> CreateStaffDemography(List<MM_StaffDemography> staffDemographySave, List<MM_StaffDemography> staffDemographyAttachments)
        {
            try
            {


                if (staffDemographySave == null || !staffDemographySave.Any())
                {
                    throw new ArgumentException("StaffDemographySave list cannot be null or empty.");
                }

                var staffToInsert = new List<MM_StaffDemography>();  // For new records
                var staffToUpdate = new List<MM_StaffDemography>();  // For existing records


                foreach (var staff in staffDemographySave)
                {
                    staff.CreatedBy = staff.LoginUserId; // Set created by user
                    staff.CreatedDate = DateTime.Now;
                    staff.ModifiedBy = staff.LoginUserId;
                    staff.ModifiedDate = DateTime.Now;
                    staff.ScreenName = "Staff Demogaphy Master";
                    staff.IsDelete = false;
                    var attachment = staffDemographyAttachments.FirstOrDefault(a => a.OriginalFileName == staff.OriginalFileName);

                    if (attachment != null)
                    {


                        staff.OriginalFileName = attachment.OriginalFileName;
                        staff.AutogenFileName = attachment.AutogenFileName;
                        staff.FilePath = attachment.FilePath;

                    }
                    if (staff.StaffDemographyMappingId == 0)
                    {
                        // Insert New Record
                        staff.CreatedBy = staff.LoginUserId;
                        staff.CreatedDate = DateTime.Now;
                        staffToInsert.Add(staff);

                        //_context.StaffDemography.Add(staff);
                    }
                    else
                    {
                        // Update Existing Record
                        var existingStaff = await _context.StaffDemography
                            .FirstOrDefaultAsync(s => s.StaffDemographyMappingId == staff.StaffDemographyMappingId);

                        if (existingStaff != null)
                        {
                            existingStaff.TabId = staff.TabId;
                            existingStaff.Title = staff.Title;
                            existingStaff.Institute = staff.Institute;
                            existingStaff.CountryId = staff.CountryId;
                            existingStaff.FromDate = staff.FromDate;
                            existingStaff.ToDate = staff.ToDate;
                            existingStaff.IssueDate = staff.IssueDate;
                            existingStaff.ExpiryDate = staff.ExpiryDate;
                            existingStaff.UserId = staff.UserId;
                            existingStaff.Lno = staff.Lno;
                            existingStaff.AdditionalTabId = staff.AdditionalTabId;
                            existingStaff.OriginalFileName = staff.OriginalFileName;
                            existingStaff.AutogenFileName = staff.AutogenFileName;
                            existingStaff.FilePath = staff.FilePath;
                            existingStaff.IsLatestCertificate = staff.IsLatestCertificate;
                            existingStaff.HRVerificationId = staff.HRVerificationId;
                            existingStaff.FormStatus = staff.FormStatus;
                            existingStaff.HRAutogenFileName = staff.HRAutogenFileName;
                            existingStaff.HROriginalFileName = staff.HROriginalFileName;
                            existingStaff.HRFilePath = staff.HRFilePath;
                            existingStaff.ModifiedBy = staff.LoginUserId;
                            existingStaff.ModifiedDate = DateTime.Now;
                            staffToUpdate.Add(existingStaff);

                        }
                        else
                        {
                            throw new Exception($"StaffDemographyMappingId {staff.StaffDemographyMappingId} not found.");
                        }
                    }
                    //staffWithAttachments.Add(staff);

                }


                // Insert new records
                if (staffToInsert.Any())
                {
                    _context.StaffDemography.AddRange(staffToInsert);
                }




               // _context.StaffDemography.AddRange(staffWithAttachments); // Use AddRange for lists
                await _context.SaveChangesAsync();

               

                return staffDemographySave; // Return the full list

            }
            catch (DbUpdateException ex)
            {
                var firstItem = staffDemographySave.FirstOrDefault();

                await _errorLogService.LogErrorAsync(firstItem.ModuleId, firstItem.MenuId, "Create Staff Demography - Repository", ex.Message, ex.StackTrace, firstItem.LoginUserId);
                throw;
            }
        }


        //Tab
        public async Task<PaginatedResponse<object>> GetAllStaffDemographyTab(StaffDemographyListParams staffdemographyListParams)
        {
            try
            {
                // Fetch query results asynchronously
                var queryResult = await GetQueryExecutionTab(staffdemographyListParams);

                // Calculate total records
                var totalRecords = queryResult.Count;

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<object>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<object>() // Match return type with MM_Certification
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)staffdemographyListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = queryResult
                    .Skip((staffdemographyListParams.PageIndex - 1) * staffdemographyListParams.PageSize)
                    .Take(staffdemographyListParams.PageSize)
                    .Select(r => new  // Map to MM_Certification object directly
                    {
                        ((dynamic)r).TabId,
                        ((dynamic)r).TabName,
                        ((dynamic)r).SequenceOrder,
                        ((dynamic)r).Color,
                        ((dynamic)r).CreatedByName,
                        ((dynamic)r).Added_EditedDate,

                    })
                    .Cast<object>()
                    .ToList();

                // Return paginated response
                return new PaginatedResponse<object>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                return null; // Return null in case of exception (can be replaced with a meaningful error response)
            }

        }

        public async Task<List<object>> GetQueryExecutionTab(StaffDemographyListParams staffdemographyListParams)
        {
            try
            {
                var query = _context.StaffDemographyTab.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<MM_Tabs, bool>>>
                {
                    c => c.IsDelete == false
                };

                if (!string.IsNullOrEmpty(staffdemographyListParams.FacilityIds))
                {
                    var facilityIds = staffdemographyListParams.FacilityIds
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == staffdemographyListParams.HeaderFacility);
                }
                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                //var resultQuery = from a in query
                //                  join f in _context.Facility on a.FacilityId equals f.FacilityId
                //                  join co in _context.Company on f.CompanyId equals co.CompanyId
                //                  join s in _context.StaffCategory on (int)a.StaffCategoryId.Split(",") equals s.StaffCategoryId
                //                  join b in _context.UserMaster on a.CreatedBy equals b.UserId
                //                  join c in _context.UserMaster on a.ModifiedBy equals c.UserId
                //                  select new MM_Tabs
                //                  {
                //                      TabId = a.TabId,
                //                      TabName = a.TabName,
                //                      SequenceOrder = a.SequenceOrder,
                //                      FacilityId = a.FacilityId,
                //                      FacilityName= co.CompanyName+" - "+f.FacilityName,
                //                      IsDefault = a.IsDefault,
                //                      IsInstitutionMandatory = a.IsInstitutionMandatory,
                //                      IsCountryMandatory = a.IsCountryMandatory,
                //                      IsIssuedateMandatory = a.IsIssuedateMandatory,
                //                      IsExpirydateMandatory = a.IsExpirydateMandatory,
                //                      IsAttachmentMandatory = a.IsAttachmentMandatory,
                //                      StaffCategoryId = a.StaffCategoryId,
                //                      IsDelete = a.IsDelete,
                //                      ScreenName = a.ScreenName,
                //                      CreatedByName = b.UserName,  // Ensure MM_Tabs has these properties
                //                      ModifiedByName = c.UserName,
                //                      CreatedDate = a.CreatedDate,
                //                      ModifiedDate = a.ModifiedDate,
                //                      Added_EditedDate = a.ModifiedDate ?? a.CreatedDate
                //                  };
                var staffCategories = _context.StaffCategory.ToList();
                var facilities = _context.Facility.ToList();
                var companies = _context.Company.ToList();
                var users = _context.UserMaster.ToList();

                var resultQuery = (from a in query.ToList()
                                   let staffCatIds = a.StaffCategoryId.Split(",", StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList()
                                   let staffCatNames = staffCategories
                                       .Where(s => staffCatIds.Contains(s.StaffCategoryId))
                                       .Select(s => s.StaffCategoryName)
                                       .ToList()
                                   join f in facilities on a.FacilityId equals f.FacilityId
                                   join co in companies on f.CompanyId equals co.CompanyId
                                   join b in users on a.CreatedBy equals b.UserId
                                   join c in users on a.ModifiedBy equals c.UserId
                                   select new MM_Tabs
                                   {
                                       TabId = a.TabId,
                                       TabName = a.TabName,
                                       SequenceOrder = a.SequenceOrder,
                                       FacilityId = a.FacilityId,
                                       FacilityName = co.CompanyName + " - ✅ " + f.FacilityName,
                                       IsDefault = a.IsDefault,
                                       IsInstitutionMandatory = a.IsInstitutionMandatory,
                                       IsCountryMandatory = a.IsCountryMandatory,
                                       IsIssuedateMandatory = a.IsIssuedateMandatory,
                                       IsExpirydateMandatory = a.IsExpirydateMandatory,
                                       IsAttachmentMandatory = a.IsAttachmentMandatory,
                                       StaffCategoryId = a.StaffCategoryId,
                                       StaffCategory = string.Join(", ", staffCatNames),  // ✅ Combined name string
                                       IsDelete = a.IsDelete,
                                       ScreenName = a.ScreenName,
                                       CreatedByName = b.UserName,
                                       ModifiedByName = c.UserName,
                                       CreatedDate = a.CreatedDate,
                                       ModifiedDate = a.ModifiedDate,
                                       Added_EditedDate = a.ModifiedDate ?? a.CreatedDate
                                   }).ToList();

                var resultList = resultQuery
                                    .OrderByDescending(x => x.Added_EditedDate)
                                    .Cast<object>()
                                    .ToList();

                return resultList;

            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffdemographyListParams.ModuleId, staffdemographyListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, staffdemographyListParams.LoginUserId);
                throw;
            }
        }

        public async Task<MM_Tabs> CreateStaffDemographyTab(MM_Tabs mm_Tabs)
        {
            try
            {
                mm_Tabs.CreatedDate = DateTime.Now;
                mm_Tabs.CreatedBy = mm_Tabs.LoginUserId;
                mm_Tabs.ModifiedBy = mm_Tabs.LoginUserId;
                mm_Tabs.ModifiedDate = DateTime.Now;
                mm_Tabs.IsDelete = false;
                mm_Tabs.Color = mm_Tabs.Color;
                mm_Tabs.ScreenName = "Staff Demogaphy Master";
                _context.StaffDemographyTab.Add(mm_Tabs);
                await _context.SaveChangesAsync();
                return mm_Tabs;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(mm_Tabs.ModuleId, mm_Tabs.MenuId, "CreateTabName - Repository", ex.Message, ex.StackTrace, mm_Tabs.LoginUserId);
                throw;
            }
        }

        public async Task<MM_Tabs> UpdateStaffDemographyTab(MM_Tabs mm_tabs)
        {
            var existingTab = await _context.StaffDemographyTab.FindAsync(mm_tabs.TabId);

            if (existingTab == null)
            {
                return null; // Facility not found
            }

            var oldtabdata = existingTab.Clone();  //Cloning original for comparison

            // Update the values from the provided facility object
            _context.Entry(existingTab).CurrentValues.SetValues(mm_tabs);

            // Set metadata for tracking
            existingTab.IsDelete = oldtabdata.IsDelete;
            existingTab.CreatedDate = oldtabdata.CreatedDate;
            existingTab.CreatedBy = oldtabdata.CreatedBy;
            existingTab.ModifiedBy = mm_tabs.LoginUserId;
            existingTab.ModifiedDate = DateTime.Now;
            existingTab.IsDelete = false;
            existingTab.ScreenName = "Staff Demography Master";
            try
            {
                await _context.SaveChangesAsync();
                long eventId = _eventLogService.LogEvent(mm_tabs.TabId, "", mm_tabs.ModuleId, mm_tabs.MenuId, "Update", $"Update Tab Button Clicked for {mm_tabs.TabName}", mm_tabs.LoginUserId);
                _context.AddAuditLogs(eventId, mm_tabs.TabId, "", mm_tabs.ModuleId, mm_tabs.MenuId, mm_tabs.LoginUserId, oldtabdata, mm_tabs);
                return mm_tabs;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(mm_tabs.ModuleId, mm_tabs.MenuId, "UpdateTab - Repository", ex.Message, ex.StackTrace, mm_tabs.LoginUserId);
                throw;
            }
        }

        public async Task<MM_Tabs> DeleteStaffDemographyTab(int TabId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.StaffDemographyTab
                .FirstOrDefaultAsync(u => u.TabId == TabId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteTab - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<object> GetStaffDemographybyID(int TabId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {
                //var wares = await _context.Facility.Where(u => u.FacilityId == FacilityId && u.IsDelete == false).FirstAsync();

                var staffCategories = _context.StaffCategory.ToList();
                var facilities = _context.Facility.ToList();
                var companies = _context.Company.ToList();
                var users = _context.UserMaster.ToList();

                var tab = (from a in _context.StaffDemographyTab
                           where a.IsDelete==false && a.TabId == TabId
                           select a).ToList()  // Filter early
            .Select(a =>
            {
            var staffCatIds = string.IsNullOrWhiteSpace(a.StaffCategoryId)
               ? new List<int>()
               : a.StaffCategoryId.Split(",", StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();

            var staffCatNames = staffCategories
               .Where(s => staffCatIds.Contains(s.StaffCategoryId))
               .Select(s => s.StaffCategoryName)
               .ToList();

            var facility = facilities.FirstOrDefault(f => f.FacilityId == a.FacilityId);
            var company = companies.FirstOrDefault(co => co.CompanyId == facility?.CompanyId);
            var createdBy = users.FirstOrDefault(u => u.UserId == a.CreatedBy);
            var modifiedBy = users.FirstOrDefault(u => u.UserId == a.ModifiedBy);

                return new
                {
                    a.TabId,
                    a.FacilityId,
                    FacilityName = company.CompanyName + " - " + facility.FacilityName,
                    a.TabName,
                    a.SequenceOrder,
                    a.Color,
                    a.IsDefault,
                    a.IsInstitutionMandatory,
                    a.IsCountryMandatory,
                    a.IsIssuedateMandatory,
                    a.IsExpirydateMandatory,
                    a.IsAttachmentMandatory,
                    a.StaffCategoryId,
                    CreatedByName = createdBy.UserName,
                    ModifiedByName = modifiedBy.UserName,
                    a.CreatedDate,
                    a.ModifiedDate,
                    StaffCategory = string.Join(", ", staffCatNames)
                };
                                 }).FirstOrDefault();


                return tab; // Return the result
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetDemographybyID", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        //License
        public async Task<PaginatedResponse<object>> GetAllStaffDemographyLicense(StaffDemographyLicenseListParams staffdemographyLicenseListParams)
        {
            try
            {
                // Fetch query results asynchronously
                var queryResult = await GetQueryExecutionLicense(staffdemographyLicenseListParams);

                // Calculate total records
                var totalRecords = queryResult.Count;

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<object>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<object>() // Match return type with MM_Certification
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)staffdemographyLicenseListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = queryResult
                    .Skip((staffdemographyLicenseListParams.PageIndex - 1) * staffdemographyLicenseListParams.PageSize)
                    .Take(staffdemographyLicenseListParams.PageSize)
                    .Select(r => new  // Map to MM_Certification object directly
                    {
                        ((dynamic)r).LicenseId,
                        ((dynamic)r).Title,
                        ((dynamic)r).CreatedByName,
                        ((dynamic)r).Added_EditedDate,

                    })
                    .Cast<object>()
                    .ToList();

                // Return paginated response
                return new PaginatedResponse<object>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                return null; // Return null in case of exception (can be replaced with a meaningful error response)
            }

        }

        public async Task<List<object>> GetQueryExecutionLicense(StaffDemographyLicenseListParams staffdemographyLicenseListParams)
        {
            try
            {
                var query = _context.StaffDemographyLicense.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<MM_License, bool>>>
        {
            c => c.IsDelete == false
        };

                if (!string.IsNullOrEmpty(staffdemographyLicenseListParams.FacilityIds))
                {
                    var facilityIds = staffdemographyLicenseListParams.FacilityIds
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == staffdemographyLicenseListParams.HeaderFacility);
                }
                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var staffCategories = _context.StaffCategory.ToList();
                var facilities = _context.Facility.ToList();
                var companies = _context.Company.ToList();
                var users = _context.UserMaster.ToList();

                var resultQuery = (from a in query.ToList()
                                   let staffCatIds = a.StaffCategoryId.Split(",", StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList()
                                   let staffCatNames = staffCategories
                                       .Where(s => staffCatIds.Contains(s.StaffCategoryId))
                                       .Select(s => s.StaffCategoryName)
                                       .ToList()
                                   join f in facilities on a.FacilityId equals f.FacilityId
                                   join co in companies on f.CompanyId equals co.CompanyId
                                   join b in users on a.CreatedBy equals b.UserId
                                   join c in users on a.ModifiedBy equals c.UserId
                                   select new MM_License
                                   {
                                       LicenseId = a.LicenseId,
                                      Title = a.Title,
                                      FacilityId = a.FacilityId,
                                      FacilityName = co.CompanyName + " - " + f.FacilityName,
                                      IsCountryMandatory = a.IsCountryMandatory,
                                      IsInstitutionMandatory = a.IsInstitutionMandatory,
                                      IsIssuedateMandatory = a.IsIssuedateMandatory,
                                      IsExpirydateMandatory = a.IsExpirydateMandatory,
                                      IsAttachmentMandatory = a.IsAttachmentMandatory,
                                      StaffCategoryId = a.StaffCategoryId,
                                      IsDelete = a.IsDelete,
                                      ScreenName = a.ScreenName,
                                      CreatedByName = b.UserName,  // Ensure MM_Tabs has these properties
                                      ModifiedByName = c.UserName,
                                      CreatedDate = a.CreatedDate,
                                      ModifiedDate = a.ModifiedDate,
                                      Added_EditedDate = a.ModifiedDate ?? a.CreatedDate,
                                      StaffCategory = string.Join(", ", staffCatNames)
                                   }).ToList();

                var resultList = resultQuery
                                    .OrderByDescending(x => x.Added_EditedDate)
                                    .Cast<object>()
                                    .ToList();

                return resultList;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffdemographyLicenseListParams.ModuleId, staffdemographyLicenseListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, staffdemographyLicenseListParams.LoginUserId);
                throw;
            }
        }
        public async Task<MM_License> CreateStaffDemographyLicense(MM_License mm_license)
        {
            try
            {
                mm_license.CreatedDate = DateTime.Now;
                mm_license.CreatedBy = mm_license.LoginUserId;
                mm_license.ModifiedBy = mm_license.LoginUserId;
                mm_license.ModifiedDate = DateTime.Now;
                mm_license.IsDelete = false;
                mm_license.ScreenName = "Staff Demogaphy Master";
                _context.StaffDemographyLicense.Add(mm_license);
                await _context.SaveChangesAsync();
                return mm_license;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(mm_license.ModuleId, mm_license.MenuId, "CreateLicense - Repository", ex.Message, ex.StackTrace, mm_license.LoginUserId);
                throw;
            }
        }

        public async Task<MM_License> UpdateStaffDemographyLicense(MM_License mm_license)
        {
            var existingLicense = await _context.StaffDemographyLicense.FindAsync(mm_license.LicenseId);

            if (existingLicense == null)
            {
                return null; // Facility not found
            }

            var oldlicensedata = existingLicense.Clone();  //Cloning original for comparison

            // Update the values from the provided facility object
            _context.Entry(existingLicense).CurrentValues.SetValues(mm_license);

            // Set metadata for tracking
            existingLicense.IsDelete = oldlicensedata.IsDelete;
            existingLicense.CreatedDate = oldlicensedata.CreatedDate;
            existingLicense.CreatedBy = oldlicensedata.CreatedBy;
            existingLicense.ModifiedBy = mm_license.LoginUserId;
            existingLicense.ModifiedDate = DateTime.Now;
            existingLicense.IsDelete = false;
            existingLicense.ScreenName = "Staff Demography Master";
            try
            {
                await _context.SaveChangesAsync();
                long eventId = _eventLogService.LogEvent(mm_license.LicenseId, "", mm_license.ModuleId, mm_license.MenuId, "Update", $"Update License Button Clicked for {mm_license.Title}", mm_license.LoginUserId);
                _context.AddAuditLogs(eventId, mm_license.LicenseId, "", mm_license.ModuleId, mm_license.MenuId, mm_license.LoginUserId, oldlicensedata, mm_license);
                return mm_license;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(mm_license.ModuleId, mm_license.MenuId, "UpdateLicense - Repository", ex.Message, ex.StackTrace, mm_license.LoginUserId);
                throw;
            }
        }

        public async Task<MM_License> DeleteStaffDemographyLicense(int LicenseId, long LoginUserId, int moduleId, int menuId)
        {
            var entity = await _context.StaffDemographyLicense
                .FirstOrDefaultAsync(u => u.LicenseId == LicenseId && u.IsDelete == false);

            if (entity == null)
            {
                return null;
            }

            entity.IsDelete = true;
            entity.ModifiedBy = LoginUserId;
            entity.ModifiedDate = DateTime.Now;


            try
            {
                _context.SaveChanges();

                return entity;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // Log error
                await _errorLogService.LogErrorAsync(moduleId, menuId, "DeleteTab - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<object> GetStaffDemographyLicensebyID(int LicenseId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {
                //var wares = await _context.Facility.Where(u => u.FacilityId == FacilityId && u.IsDelete == false).FirstAsync();

                //var license = await (from a in _context.StaffDemographyLicense
                //                     join f in _context.Facility on a.FacilityId equals f.FacilityId
                //                     join co in _context.Company on f.CompanyId equals co.CompanyId
                //                     join b in _context.UserMaster on a.CreatedBy equals b.UserId
                //                     join c in _context.UserMaster on a.ModifiedBy equals c.UserId
                //                     where a.IsDelete == false && a.LicenseId == LicenseId
                //                     select new
                //                     {
                //                         a.LicenseId,
                //                         a.FacilityId,
                //                         FacilityName =co.CompanyName + " - " + f.FacilityName,
                //                         a.Title,
                //                         a.IsInstitutionMandatory,
                //                         a.IsCountryMandatory,
                //                         a.IsIssuedateMandatory,
                //                         a.IsExpirydateMandatory,
                //                         a.IsAttachmentMandatory,
                //                         a.StaffCategoryId,
                //                         CreatedByName = b.UserName,
                //                         ModifiedByName = c.UserName,
                //                         a.CreatedDate,
                //                         a.ModifiedDate
                //                     }).FirstOrDefaultAsync();

                var staffCategories = _context.StaffCategory.ToList();
                var facilities = _context.Facility.ToList();
                var companies = _context.Company.ToList();
                var users = _context.UserMaster.ToList();

                var license = (from a in _context.StaffDemographyLicense
                           where a.IsDelete == false && a.LicenseId == LicenseId
                           select a).ToList()  // Filter early
            .Select(a =>
            {
                var staffCatIds = string.IsNullOrWhiteSpace(a.StaffCategoryId)
                   ? new List<int>()
                   : a.StaffCategoryId.Split(",", StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();

                var staffCatNames = staffCategories
                   .Where(s => staffCatIds.Contains(s.StaffCategoryId))
                   .Select(s => s.StaffCategoryName)
                   .ToList();

                var f = facilities.FirstOrDefault(f => f.FacilityId == a.FacilityId);
                var co = companies.FirstOrDefault(co => co.CompanyId == f?.CompanyId);
                var b = users.FirstOrDefault(u => u.UserId == a.CreatedBy);
                var c = users.FirstOrDefault(u => u.UserId == a.ModifiedBy);

                return new
                {
                    a.LicenseId,
                    a.FacilityId,
                    FacilityName = co.CompanyName + " - " + f.FacilityName,
                    a.Title,
                    a.IsInstitutionMandatory,
                    a.IsCountryMandatory,
                    a.IsIssuedateMandatory,
                    a.IsExpirydateMandatory,
                    a.IsAttachmentMandatory,
                    a.StaffCategoryId,
                    CreatedByName = b.UserName,
                    ModifiedByName = c.UserName,
                    a.CreatedDate,
                    a.ModifiedDate,
                    StaffCategory = string.Join(", ", staffCatNames)
                };
                }).FirstOrDefault();


                return license; // Return the result
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetDemographyLicensebyID", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        //Additional
        public async Task<PaginatedResponse<object>> GetAllStaffDemographyAdditional(StaffDemographyAdditionalListParams staffdemographyAdditionalListParams)
        {
            try
            {
                // Fetch query results asynchronously
                var queryResult = await GetQueryExecutionAddition(staffdemographyAdditionalListParams);

                // Calculate total records
                var totalRecords = queryResult.Count;

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<object>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<object>() // Match return type with MM_Certification
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)staffdemographyAdditionalListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = queryResult
                    .Skip((staffdemographyAdditionalListParams.PageIndex - 1) * staffdemographyAdditionalListParams.PageSize)
                    .Take(staffdemographyAdditionalListParams.PageSize)
                    .Select(r => new  // Map to MM_Certification object directly
                    {
                        ((dynamic)r).AdditionalTabId,
                        ((dynamic)r).Title,
                        ((dynamic)r).TabName,
                        ((dynamic)r).CreatedByName,
                        ((dynamic)r).Added_EditedDate,

                    })
                    .Cast<object>()
                    .ToList();

                // Return paginated response
                return new PaginatedResponse<object>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                return null; // Return null in case of exception (can be replaced with a meaningful error response)
            }

        }

        public async Task<List<object>> GetQueryExecutionAddition(StaffDemographyAdditionalListParams staffdemographyAdditionalListParams)
        {
            try
            {
                var query = _context.StaffDemographyAdditional.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<MM_AdditionalTab, bool>>>
        {
            c => c.IsDelete == false
        };

                if (!string.IsNullOrEmpty(staffdemographyAdditionalListParams.FacilityIds))
                {
                    var facilityIds = staffdemographyAdditionalListParams.FacilityIds
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == staffdemographyAdditionalListParams.HeaderFacility);
                }
                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from a in query
                                  join f in _context.Facility on a.FacilityId equals f.FacilityId
                                  join co in _context.Company on f.CompanyId equals co.CompanyId
                                  join d in _context.StaffDemographyTab on a.TabId equals d.TabId
                                  join b in _context.UserMaster on a.CreatedBy equals b.UserId
                                  join c in _context.UserMaster on a.ModifiedBy equals c.UserId
                                  select new MM_AdditionalTab
                                  {
                                      AdditionalTabId = a.AdditionalTabId,
                                      TabId = a.TabId,
                                      FacilityId = a.FacilityId,
                                      FacilityName = co.CompanyName + " - " + f.FacilityName,
                                      Title = a.Title,
                                      IsCountryMandatory = a.IsCountryMandatory,
                                      IsInstitutionMandatory = a.IsInstitutionMandatory,
                                      IsIssuedateMandatory = a.IsIssuedateMandatory,
                                      IsExpirydateMandatory = a.IsExpirydateMandatory,
                                      IsAttachmentMandatory = a.IsAttachmentMandatory,
                                      StaffCategoryId = a.StaffCategoryId,
                                      IsDelete = a.IsDelete,
                                      ScreenName = a.ScreenName,
                                      CreatedByName = b.UserName,  // Ensure MM_Tabs has these properties
                                      ModifiedByName = c.UserName,
                                      CreatedDate = a.CreatedDate,
                                      ModifiedDate = a.ModifiedDate,
                                      TabName = d.TabName,
                                      Added_EditedDate = a.ModifiedDate ?? a.CreatedDate
                                  };



                var resultList = await resultQuery.OrderByDescending(x => x.Added_EditedDate).ToListAsync();

                return resultList.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffdemographyAdditionalListParams.ModuleId, staffdemographyAdditionalListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, staffdemographyAdditionalListParams.LoginUserId);
                throw;
            }
        }

        public async Task<MM_AdditionalTab> CreateStaffDemographyAdditional(MM_AdditionalTab mm_additionaltab)
        {
            try
            {
                mm_additionaltab.CreatedDate = DateTime.Now;
                mm_additionaltab.CreatedBy = mm_additionaltab.LoginUserId;
                mm_additionaltab.ModifiedBy = mm_additionaltab.LoginUserId;
                mm_additionaltab.ModifiedDate = DateTime.Now;
                mm_additionaltab.IsDelete = false;
                mm_additionaltab.ScreenName = "Staff Demogaphy Master";
                _context.StaffDemographyAdditional.Add(mm_additionaltab);
                await _context.SaveChangesAsync();
                return mm_additionaltab;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(mm_additionaltab.ModuleId, mm_additionaltab.MenuId, "CreateAdditionalTab - Repository", ex.Message, ex.StackTrace, mm_additionaltab.LoginUserId);
                throw;
            }
        }

        public async Task<MM_AdditionalTab> UpdateStaffDemographyAdditional(MM_AdditionalTab mm_additionaltab)
        {
            var existingAdditional = await _context.StaffDemographyAdditional.FindAsync(mm_additionaltab.AdditionalTabId);

            if (existingAdditional == null)
            {
                return null; // Facility not found
            }

            var oldAdditionaldata = existingAdditional.Clone();  //Cloning original for comparison

            // Update the values from the provided facility object
            _context.Entry(existingAdditional).CurrentValues.SetValues(mm_additionaltab);

            // Set metadata for tracking
            existingAdditional.IsDelete = oldAdditionaldata.IsDelete;
            existingAdditional.CreatedDate = oldAdditionaldata.CreatedDate;
            existingAdditional.CreatedBy = oldAdditionaldata.CreatedBy;
            existingAdditional.ModifiedBy = mm_additionaltab.LoginUserId;
            existingAdditional.ModifiedDate = DateTime.Now;
            existingAdditional.IsDelete = false;
            existingAdditional.ScreenName = "Staff Demography Master";
            try
            {
                await _context.SaveChangesAsync();
                long eventId = _eventLogService.LogEvent(mm_additionaltab.AdditionalTabId, "", mm_additionaltab.ModuleId, mm_additionaltab.MenuId, "Update", $"Update Addition Tab Button Clicked for {mm_additionaltab.Title}", mm_additionaltab.LoginUserId);
                _context.AddAuditLogs(eventId, mm_additionaltab.AdditionalTabId, "", mm_additionaltab.ModuleId, mm_additionaltab.MenuId, mm_additionaltab.LoginUserId, oldAdditionaldata, mm_additionaltab);
                return mm_additionaltab;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(mm_additionaltab.ModuleId, mm_additionaltab.MenuId, "UpdateAdditional - Repository", ex.Message, ex.StackTrace, mm_additionaltab.LoginUserId);
                throw;
            }
        }

        public async Task<object> GetStaffDemographyAdditionabyID(int AdditionalTabId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {
                //var wares = await _context.Facility.Where(u => u.FacilityId == FacilityId && u.IsDelete == false).FirstAsync();

                var additional = await (from a in _context.StaffDemographyAdditional
                                        join f in _context.Facility on a.FacilityId equals f.FacilityId
                                        join co in _context.Company on f.CompanyId equals co.CompanyId
                                        join d in _context.StaffDemographyTab on a.TabId equals d.TabId
                                    join b in _context.UserMaster on a.CreatedBy equals b.UserId
                                    join c in _context.UserMaster on a.ModifiedBy equals c.UserId
                                    where a.IsDelete == false && a.AdditionalTabId == AdditionalTabId
                                        select new
                                    {
                                        a.AdditionalTabId,
                                        a.TabId,
                                        a.FacilityId,
                                            FacilityName = co.CompanyName + " - " + f.FacilityName,
                                            a.Title,
                                        a.IsInstitutionMandatory,
                                        a.IsCountryMandatory,
                                        a.IsIssuedateMandatory,
                                        a.IsExpirydateMandatory,
                                        a.IsAttachmentMandatory,
                                        a.StaffCategoryId,
                                        CreatedByName = b.UserName,
                                        ModifiedByName = c.UserName,
                                        a.CreatedDate,
                                        a.ModifiedDate,
                                        TabName = d.TabName
                                    }).FirstOrDefaultAsync();



                return additional; // Return the result
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetDemographybyID", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<MM_AdditionalTab> DeleteStaffDemographyAddition(int AdditionalTabId, long LoginUserId, int moduleId, int menuId)
        {
            var entity = await _context.StaffDemographyAdditional
                .FirstOrDefaultAsync(u => u.AdditionalTabId == AdditionalTabId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, menuId, "DeleteTab - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }


        //Certification
        public async Task<PaginatedResponse<object>> GetAllStaffDemographyCertification(StaffDemographyCertificationListParams staffdemographyCertificationListParams)
        {
            try
            {
                // Fetch query results asynchronously
                var queryResult = await GetQueryExecutionCertification(staffdemographyCertificationListParams);

                // Calculate total records
                var totalRecords = queryResult.Count;

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<object>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<object>() // Match return type with MM_Certification
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)staffdemographyCertificationListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = queryResult
                    .Skip((staffdemographyCertificationListParams.PageIndex - 1) * staffdemographyCertificationListParams.PageSize)
                    .Take(staffdemographyCertificationListParams.PageSize)
                    .Select(r => new  // Map to MM_Certification object directly
                    {
                        ((dynamic)r).CertificateId,
                        ((dynamic)r).CertificationTitle,
                        ((dynamic)r).CreatedByName,
                        ((dynamic)r).Added_EditedDate,
                       
                    })
                    .Cast<object>()
                    .ToList();

                // Return paginated response
                return new PaginatedResponse<object>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                return null; // Return null in case of exception (can be replaced with a meaningful error response)
            }
        }


        public async Task<List<object>> GetQueryExecutionCertification(StaffDemographyCertificationListParams staffdemographyCertificationListParams)
        {
            try
            {
                var query = _context.StaffDemographyCertification.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<MM_Certification, bool>>>
                {
                    c => c.IsDelete == false
                };

                if (!string.IsNullOrEmpty(staffdemographyCertificationListParams.FacilityIds))
                {
                    var facilityIds = staffdemographyCertificationListParams.FacilityIds
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == staffdemographyCertificationListParams.HeaderFacility);
                }
                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from a in query
                                  join f in _context.Facility on a.FacilityId equals f.FacilityId
                                  join co in _context.Company on f.CompanyId equals co.CompanyId
                                  join b in _context.UserMaster on a.CreatedBy equals b.UserId
                                  join c in _context.UserMaster on a.ModifiedBy equals c.UserId
                                  select new MM_Certification
                                  {
                                      CertificateId = a.CertificateId,
                                      FacilityId = a.FacilityId,
                                      FacilityName = co.CompanyName + " - " + f.FacilityName,
                                      CertificationTitle = a.CertificationTitle,
                                      IsCountryMandatory = a.IsCountryMandatory,
                                      IsInstitutionMandatory = a.IsInstitutionMandatory,
                                      IsIssuedateMandatory = a.IsIssuedateMandatory,
                                      IsExpirydateMandatory = a.IsExpirydateMandatory,
                                      IsAttachmentMandatory = a.IsAttachmentMandatory,
                                      StaffCategoryId = a.StaffCategoryId,
                                      IsDelete = a.IsDelete,
                                      ScreenName = a.ScreenName,
                                      CreatedByName = b.UserName,  // Ensure MM_Tabs has these properties
                                      ModifiedByName = c.UserName,
                                      CreatedDate = a.CreatedDate,
                                      ModifiedDate = a.ModifiedDate,
                                      Added_EditedDate = a.ModifiedDate ?? a.CreatedDate
                                  };



                var resultList = await resultQuery.OrderByDescending(x => x.Added_EditedDate).ToListAsync();

                return resultList.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffdemographyCertificationListParams.ModuleId, staffdemographyCertificationListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, staffdemographyCertificationListParams.LoginUserId);
                throw;
            }
        }

        public async Task<MM_Certification> CreateStaffDemographyCertification(MM_Certification mm_certification)
        {
            try
            {
                mm_certification.CreatedDate = DateTime.Now;
                mm_certification.CreatedBy = mm_certification.LoginUserId;
                mm_certification.ModifiedBy = mm_certification.LoginUserId;
                mm_certification.ModifiedDate = DateTime.Now;
                mm_certification.IsDelete = false;
                mm_certification.ScreenName = "Staff Demogaphy Master";
                _context.StaffDemographyCertification.Add(mm_certification);
                await _context.SaveChangesAsync();
                return mm_certification;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(mm_certification.ModuleId, mm_certification.MenuId, "CreateCertification - Repository", ex.Message, ex.StackTrace, mm_certification.LoginUserId);
                throw;
            }
        }

        public async Task<MM_Certification> UpdateStaffDemographyCertification(MM_Certification mm_certification)
        {
            var existingcerti = await _context.StaffDemographyCertification.FindAsync(mm_certification.CertificateId);

            if (existingcerti == null)
            {
                return null; // Facility not found
            }

            var oldAdditionaldata = existingcerti.Clone();  //Cloning original for comparison

            // Update the values from the provided facility object
            _context.Entry(existingcerti).CurrentValues.SetValues(mm_certification);

            // Set metadata for tracking
            existingcerti.IsDelete = oldAdditionaldata.IsDelete;
            existingcerti.CreatedDate = oldAdditionaldata.CreatedDate;
            existingcerti.CreatedBy = oldAdditionaldata.CreatedBy;
            existingcerti.ModifiedBy = mm_certification.LoginUserId;
            existingcerti.ModifiedDate = DateTime.Now;
            existingcerti.IsDelete = false;
            existingcerti.ScreenName = "Staff Demography Master";
            try
            {
                await _context.SaveChangesAsync();
                long eventId = _eventLogService.LogEvent(mm_certification.CertificateId, "", mm_certification.ModuleId, mm_certification.MenuId, "Update", $"Update Addition Tab Button Clicked for {mm_certification.CertificationTitle}", mm_certification.LoginUserId);
                _context.AddAuditLogs(eventId, mm_certification.CertificateId, "", mm_certification.ModuleId, mm_certification.MenuId, mm_certification.LoginUserId, oldAdditionaldata, mm_certification);
                return mm_certification;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(mm_certification.ModuleId, mm_certification.MenuId, "UpdateCertification - Repository", ex.Message, ex.StackTrace, mm_certification.LoginUserId);
                throw;
            }
        }

        public async Task<object> GetStaffDemographyCertificationbyID(int CertificateId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {
                //var wares = await _context.Facility.Where(u => u.FacilityId == FacilityId && u.IsDelete == false).FirstAsync();

                var additional = await(from a in _context.StaffDemographyCertification
                                       join f in _context.Facility on a.FacilityId equals f.FacilityId
                                       join co in _context.Company on f.CompanyId equals co.CompanyId
                                       join b in _context.UserMaster on a.CreatedBy equals b.UserId
                                       join c in _context.UserMaster on a.ModifiedBy equals c.UserId
                                       where a.IsDelete == false && a.CertificateId == CertificateId
                                       select new
                                       {
                                           a.CertificateId,
                                           a.CertificationTitle,
                                           a.FacilityId,
                                           FacilityName = co.CompanyName + " - " + f.FacilityName,
                                           a.IsInstitutionMandatory,
                                           a.IsCountryMandatory,
                                           a.IsIssuedateMandatory,
                                           a.IsExpirydateMandatory,
                                           a.IsAttachmentMandatory,
                                           a.StaffCategoryId,
                                           CreatedByName = b.UserName,
                                           ModifiedByName = c.UserName,
                                           a.CreatedDate,
                                           a.ModifiedDate,
                                       }).FirstOrDefaultAsync();



                return additional; // Return the result
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetDemographybyID", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        //Verification Status
        public async Task<PaginatedResponse<object>> GetStaffDemographyAllVerificationStatus(StaffDemographyVerificationStatusListParams staffDemographyVerificationStatusListParams)
        {
            try
            {
                // Fetch query results asynchronously
                var queryResult = await GetQueryExecutionVerificationStatus(staffDemographyVerificationStatusListParams);

                // Calculate total records
                var totalRecords = queryResult.Count;

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<object>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<object>() // Match return type with MM_Certification
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)staffDemographyVerificationStatusListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = queryResult
                    .Skip((staffDemographyVerificationStatusListParams.PageIndex - 1) * staffDemographyVerificationStatusListParams.PageSize)
                    .Take(staffDemographyVerificationStatusListParams.PageSize)
                    .Select(r => new  // Map to MM_Certification object directly
                    {
                        ((dynamic)r).VerificationId,
                        ((dynamic)r).VerificationStatus,
                        ((dynamic)r).CreatedByName,
                        ((dynamic)r).Added_EditedDate,

                    })
                    .Cast<object>()
                    .ToList();

                // Return paginated response
                return new PaginatedResponse<object>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                return null; // Return null in case of exception (can be replaced with a meaningful error response)
            }
        }
        public async Task<List<object>> GetQueryExecutionVerificationStatus(StaffDemographyVerificationStatusListParams staffDemographyVerificationStatusListParams)
        {
            try
            {
                var query = _context.StaffDemographyVerificationStatus.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<MM_VerificationStatus, bool>>>
                {
                    c => c.IsDelete == false
                };

                //if (!string.IsNullOrEmpty(staffDemographyVerificationStatusListParams.FacilityIds))
                //{
                //    var facilityIds = staffDemographyVerificationStatusListParams.FacilityIds
                //                      .Split(',')
                //                      .Select(id => int.Parse(id.Trim()))
                //                      .ToList();

                //    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                //}
                //else
                //{
                //    filters.Add(c => c.FacilityId == staffDemographyVerificationStatusListParams.HeaderFacility);
                //}
                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from a in query
                                  join b in _context.UserMaster on a.CreatedBy equals b.UserId
                                  join c in _context.UserMaster on a.ModifiedBy equals c.UserId
                                  select new MM_VerificationStatus
                                  {
                                      VerificationId = a.VerificationId,
                                      VerificationStatus = a.VerificationStatus,                                  
                                      IsDelete = a.IsDelete,
                                      ScreenName = a.ScreenName,
                                      CreatedByName = b.UserName,  // Ensure MM_Tabs has these properties
                                      ModifiedByName = c.UserName,
                                      CreatedDate = a.CreatedDate,
                                      ModifiedDate = a.ModifiedDate,
                                      Added_EditedDate = a.ModifiedDate ?? a.CreatedDate
                                  };



                var resultList = await resultQuery.OrderByDescending(x => x.Added_EditedDate).ToListAsync();

                return resultList.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffDemographyVerificationStatusListParams.ModuleId, staffDemographyVerificationStatusListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, staffDemographyVerificationStatusListParams.LoginUserId);
                throw;
            }
        }

        public async Task<MM_VerificationStatus> CreateStaffDemographyVerificationStatus(MM_VerificationStatus mm_verification)
        {
            try
            {
                mm_verification.CreatedDate = DateTime.Now;
                mm_verification.CreatedBy = mm_verification.LoginUserId;
                mm_verification.ModifiedBy = mm_verification.LoginUserId;
                mm_verification.ModifiedDate = DateTime.Now;
                mm_verification.IsDelete = false;
                mm_verification.ScreenName = "Staff Demogaphy Master";
                _context.StaffDemographyVerificationStatus.Add(mm_verification);
                await _context.SaveChangesAsync();
                return mm_verification;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(mm_verification.ModuleId, mm_verification.MenuId, "CreateCertification - Repository", ex.Message, ex.StackTrace, mm_verification.LoginUserId);
                throw;
            }
        }

        public async Task<MM_VerificationStatus> UpdateStaffDemographyVerificationStatus(MM_VerificationStatus mm_verification)
        {
            var existingcerti = await _context.StaffDemographyVerificationStatus.FindAsync(mm_verification.VerificationId);

            if (existingcerti == null)
            {
                return null; // Facility not found
            }

            var oldAdditionaldata = existingcerti.Clone();  //Cloning original for comparison

            // Update the values from the provided facility object
            _context.Entry(existingcerti).CurrentValues.SetValues(mm_verification);

            // Set metadata for tracking
            existingcerti.IsDelete = oldAdditionaldata.IsDelete;
            existingcerti.CreatedDate = oldAdditionaldata.CreatedDate;
            existingcerti.CreatedBy = oldAdditionaldata.CreatedBy;
            existingcerti.ModifiedBy = mm_verification.LoginUserId;
            existingcerti.ModifiedDate = DateTime.Now;
            existingcerti.IsDelete = false;
            existingcerti.ScreenName = "Staff Demography Master";
            try
            {
                await _context.SaveChangesAsync();
                long eventId = _eventLogService.LogEvent(mm_verification.VerificationId, "", mm_verification.ModuleId, mm_verification.MenuId, "Update", $"Update Addition Tab Button Clicked for {mm_verification.VerificationStatus}", mm_verification.LoginUserId);
                _context.AddAuditLogs(eventId, mm_verification.VerificationId, "", mm_verification.ModuleId, mm_verification.MenuId, mm_verification.LoginUserId, oldAdditionaldata, mm_verification);
                return mm_verification;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(mm_verification.ModuleId, mm_verification.MenuId, "UpdateCertification - Repository", ex.Message, ex.StackTrace, mm_verification.LoginUserId);
                throw;
            }
        }

        public async Task<object> GetStaffdemographyVerificationStatusById(int VerificationId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {
                //var wares = await _context.Facility.Where(u => u.FacilityId == FacilityId && u.IsDelete == false).FirstAsync();

                var additional = await (from a in _context.StaffDemographyVerificationStatus
                                        join b in _context.UserMaster on a.CreatedBy equals b.UserId
                                        join c in _context.UserMaster on a.ModifiedBy equals c.UserId
                                        where a.IsDelete == false && a.VerificationId == VerificationId
                                        select new
                                        {
                                            a.VerificationId,
                                            a.VerificationStatus,                                         
                                            CreatedByName = b.UserName,
                                            ModifiedByName = c.UserName,
                                            a.CreatedDate,
                                            a.ModifiedDate,
                                        }).FirstOrDefaultAsync();



                return additional; // Return the result
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetDemographybyID", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        //Verification By HR
        public async Task<PaginatedResponse<object>> GetStaffDemographyAllVerificationByHR(StaffDemographyVerificationByHRListParams staffDemographyVerificationByHRListParams)
        {
            try
            {
                // Fetch query results asynchronously
                var queryResult = await GetQueryExecutionVerificationByHR(staffDemographyVerificationByHRListParams);

                // Calculate total records
                var totalRecords = queryResult.Count;

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<object>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<object>() // Match return type with MM_Certification
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)staffDemographyVerificationByHRListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = queryResult
                    .Skip((staffDemographyVerificationByHRListParams.PageIndex - 1) * staffDemographyVerificationByHRListParams.PageSize)
                    .Take(staffDemographyVerificationByHRListParams.PageSize)
                    .Select(r => new  // Map to MM_Certification object directly
                    {
                        ((dynamic)r).HRVerificationId,
                        ((dynamic)r).HRVerificationStatus,
                        ((dynamic)r).CreatedByName,
                        ((dynamic)r).Added_EditedDate,

                    })
                    .Cast<object>()
                    .ToList();

                // Return paginated response
                return new PaginatedResponse<object>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                return null; // Return null in case of exception (can be replaced with a meaningful error response)
            }
        }
        public async Task<List<object>> GetQueryExecutionVerificationByHR(StaffDemographyVerificationByHRListParams staffDemographyVerificationByHRListParams)
        {
            try
            {
                var query = _context.StaffDemographyVerificationByHR.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<MM_VerificationByHR, bool>>>
                {
                    c => c.IsDelete == false
                };

                //if (!string.IsNullOrEmpty(staffDemographyVerificationByHRListParams.FacilityIds))
                //{
                //    var facilityIds = staffDemographyVerificationByHRListParams.FacilityIds
                //                      .Split(',')
                //                      .Select(id => int.Parse(id.Trim()))
                //                      .ToList();

                //    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                //}
                //else
                //{
                //    filters.Add(c => c.FacilityId == staffDemographyVerificationByHRListParams.HeaderFacility);
                //}
                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from a in query
                                  join b in _context.UserMaster on a.CreatedBy equals b.UserId
                                  join c in _context.UserMaster on a.ModifiedBy equals c.UserId
                                  select new MM_VerificationByHR
                                  {
                                      HRVerificationId = a.HRVerificationId,
                                      HRVerificationStatus = a.HRVerificationStatus,
                                      IsDelete = a.IsDelete,
                                      ScreenName = a.ScreenName,
                                      CreatedByName = b.UserName,  // Ensure MM_Tabs has these properties
                                      ModifiedByName = c.UserName,
                                      CreatedDate = a.CreatedDate,
                                      ModifiedDate = a.ModifiedDate,
                                      Added_EditedDate = a.ModifiedDate ?? a.CreatedDate
                                  };



                var resultList = await resultQuery.OrderByDescending(x => x.Added_EditedDate).ToListAsync();

                return resultList.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(staffDemographyVerificationByHRListParams.ModuleId, staffDemographyVerificationByHRListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, staffDemographyVerificationByHRListParams.LoginUserId);
                throw;
            }
        }

        public async Task<MM_VerificationByHR> CreateStaffDemographyVerificationByHR(MM_VerificationByHR mm_verificationbyhr)
        {
            try
            {
                mm_verificationbyhr.CreatedDate = DateTime.Now;
                mm_verificationbyhr.CreatedBy = mm_verificationbyhr.LoginUserId;
                mm_verificationbyhr.ModifiedBy = mm_verificationbyhr.LoginUserId;
                mm_verificationbyhr.ModifiedDate = DateTime.Now;
                mm_verificationbyhr.IsDelete = false;
                mm_verificationbyhr.ScreenName = "Staff Demogaphy Master";
                _context.StaffDemographyVerificationByHR.Add(mm_verificationbyhr);
                await _context.SaveChangesAsync();
                return mm_verificationbyhr;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(mm_verificationbyhr.ModuleId, mm_verificationbyhr.MenuId, "CreateCertification - Repository", ex.Message, ex.StackTrace, mm_verificationbyhr.LoginUserId);
                throw;
            }
        }

        public async Task<MM_VerificationByHR> UpdateStaffDemographyVerificationByHR(MM_VerificationByHR mm_verificationbyhr)
        {
            var existingcerti = await _context.StaffDemographyVerificationByHR.FindAsync(mm_verificationbyhr.HRVerificationId);

            if (existingcerti == null)
            {
                return null; // Facility not found
            }

            var oldAdditionaldata = existingcerti.Clone();  //Cloning original for comparison

            // Update the values from the provided facility object
            _context.Entry(existingcerti).CurrentValues.SetValues(mm_verificationbyhr);

            // Set metadata for tracking
            existingcerti.IsDelete = oldAdditionaldata.IsDelete;
            existingcerti.CreatedDate = oldAdditionaldata.CreatedDate;
            existingcerti.CreatedBy = oldAdditionaldata.CreatedBy;
            existingcerti.ModifiedBy = mm_verificationbyhr.LoginUserId;
            existingcerti.ModifiedDate = DateTime.Now;
            existingcerti.IsDelete = false;
            existingcerti.ScreenName = "Staff Demography Master";
            try
            {
                await _context.SaveChangesAsync();
                long eventId = _eventLogService.LogEvent(mm_verificationbyhr.HRVerificationId, "", mm_verificationbyhr.ModuleId, mm_verificationbyhr.MenuId, "Update", $"Update Addition Tab Button Clicked for {mm_verificationbyhr.HRVerificationStatus}", mm_verificationbyhr.LoginUserId);
                _context.AddAuditLogs(eventId, mm_verificationbyhr.HRVerificationId, "", mm_verificationbyhr.ModuleId, mm_verificationbyhr.MenuId, mm_verificationbyhr.LoginUserId, oldAdditionaldata, mm_verificationbyhr);
                return mm_verificationbyhr;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(mm_verificationbyhr.ModuleId, mm_verificationbyhr.MenuId, "UpdateCertification - Repository", ex.Message, ex.StackTrace, mm_verificationbyhr.LoginUserId);
                throw;
            }
        }

        public async Task<object> GetStaffdemographyVerificationByHRById(int HRVerificationId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {
                //var wares = await _context.Facility.Where(u => u.FacilityId == FacilityId && u.IsDelete == false).FirstAsync();

                var additional = await (from a in _context.StaffDemographyVerificationByHR
                                        join b in _context.UserMaster on a.CreatedBy equals b.UserId
                                        join c in _context.UserMaster on a.ModifiedBy equals c.UserId
                                        where a.IsDelete == false && a.HRVerificationId == HRVerificationId
                                        select new
                                        {
                                            a.HRVerificationId,
                                            a.HRVerificationStatus,
                                            CreatedByName = b.UserName,
                                            ModifiedByName = c.UserName,
                                            a.CreatedDate,
                                            a.ModifiedDate,
                                        }).FirstOrDefaultAsync();



                return additional; // Return the result
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetDemographybyID", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
    }
}
