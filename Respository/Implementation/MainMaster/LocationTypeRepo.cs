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
using Microsoft.AspNetCore.Http;
using System.IO;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Bibliography;
using Newtonsoft.Json;
using Microsoft.IdentityModel.Tokens;

namespace WebAPI.Respository.Implementation.MainMaster
{
    public class LocationTypeRepo : ILocationTypeRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public LocationTypeRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<object> PageLoadLocationTypeData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId)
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

                // Location List
                var locationList = await (from D in _context.LocationType
                                          where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                          select new
                                          {
                                              D.LocationId,
                                              D.LocationName
                                          }).OrderBy(f => f.LocationName).ToListAsync();

                // Construct the final JSON response
                var response = new
                {
                    FacilityList = facilityList,
                    LocationList = locationList,
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadLocationTypeData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }


        public async Task<List<MM_LocationType>> CreateLocationType(MM_LocationType location)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (string.IsNullOrEmpty(location.FacilityIds))
                {
                    throw new Exception("null");
                }

                var facilityIds = location.FacilityIds.Split(',')
                                   .Select(id => id.Trim())
                                   .Where(id => long.TryParse(id, out _))
                                   .Select(long.Parse)
                                   .ToList();

                if (!facilityIds.Any())
                {
                    throw new Exception("FacilityInvalid");
                }
                var LocationTypeList = new List<MM_LocationType>();

                foreach (var facilityId in facilityIds)
                {
                    // Check if the record already exists for the given facility
                    var existingRecord = await _context.LocationType
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == facilityId && x.LocationName == location.LocationName)
                        .FirstOrDefaultAsync();

                    if (existingRecord != null)
                    {
                        // Skip adding if record exists
                        continue;
                    }
                    //var maxOrderSequence = await _context.LocationType
                    //                     .Where(x => x.IsDelete == false
                    //                     && x.FacilityId == facilityId
                    //                     ).ToListAsync();

                    var newLocationType = new MM_LocationType
                    {
                        LocationId = location.LocationId,
                        LocationName = location.LocationName,
                        FacilityId = facilityId,
                        CreatedDate = DateTime.Now,
                        CreatedBy = location.LoginUserId,
                        IsDelete = false,
                        ModifiedBy = null,
                        ModifiedDate = null,
                        FormData = JsonConvert.SerializeObject(location.FormBuilderData),
                    };

                    LocationTypeList.Add(newLocationType);
                }

                if (LocationTypeList.Any())
                {
                    _context.LocationType.AddRange(LocationTypeList);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                        long eventId = _eventLogService.LogEvent(location.HeaderFacilityId, "", location.ModuleId, location.MenuId, "Create", $"Created Location Type: {location.LocationName}", location.LoginUserId);
                        
                }

                return LocationTypeList;

            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(location.ModuleId, location.MenuId, "CreateLocationType - Repository", ex.Message, ex.StackTrace, location.LoginUserId);
                return null;
            }

        }

        public async Task<MM_LocationType> UpdateLocationType(MM_LocationType location)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var existingLocation = await _context.LocationType.FindAsync(location.LocationId);
            
            if (existingLocation == null)
            {
                return null; // Location not found
            }

            var originalLocation = existingLocation.Clone(); // Cloning original for comparison           

            // Set metadata for tracking
            location.ModifiedBy = location.LoginUserId;
            location.ModifiedDate = DateTime.Now;
            location.IsDelete = false;
            location.CreatedBy = existingLocation.CreatedBy;
            location.CreatedDate = existingLocation.CreatedDate;

            if (!location.FormBuilderData.IsNullOrEmpty())
            {
                if (location.FormBuilderData.Count > 0)
                    location.FormData = JsonConvert.SerializeObject(location.FormBuilderData);
            }

            // Update the values from the provided Location object
            _context.Entry(existingLocation).CurrentValues.SetValues(location);
            try
            {
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent((long)location.FacilityId, "", location.ModuleId, location.MenuId, "Update", $"Updated Location Type {location.LocationName}", location.LoginUserId);
                _context.AddAuditLogs(eventId, (long)location.FacilityId, null, location.ModuleId, location.MenuId, location.LoginUserId, originalLocation, location);
                
                return location;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await _errorLogService.LogErrorAsync(location.ModuleId, location.MenuId, "UpdateLocationType - Repository", ex.Message, ex.StackTrace, location.LoginUserId);

                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<MM_LocationType> DeleteLocationType(int id, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.LocationType
                .FirstOrDefaultAsync(u => u.LocationId == id && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteLocationType - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<bool> IsLocationTypeExists(MM_LocationType location)
        {
            try
            {
                return await _context.LocationType.AnyAsync(e => e.LocationName == location.LocationName && e.FacilityId == location.FacilityId && e.LocationId != location.LocationId && e.IsDelete == false);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(location.ModuleId, location.MenuId, "CheckLocationTypeExist - Repository", ex.Message, ex.StackTrace, (int)location.LoginUserId);
                throw;
            }
        }

        public async Task<MM_LocationType> GetLocationTypebyID(int Id, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var wares = await _context.LocationType.Where(u => u.LocationId == Id && u.IsDelete == false).FirstOrDefaultAsync();
                if (wares.FormData != "" && wares.FormData != null)
                    wares.FormBuilderData = JsonConvert.DeserializeObject<List<FormMetaData>>(wares.FormData);
                return wares;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetLocationTypebyID - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<PaginatedResponse<object>> GetAllLocationTypes(LocationListParams locationListParams)
        {
            try
            {

                var queryResult = await GetQueryExecution(locationListParams);

                // Post-query processing: Handle Incharge Id split and fetch related designations
                var totalRecords = queryResult.Count;

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<object>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<object>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)locationListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = queryResult
                    .Skip((locationListParams.PageIndex - 1) * locationListParams.PageSize)
                    .Take(locationListParams.PageSize)
                    .Select(r => new
                    {
                        // Select only the needed columns from the queryResult
                        ((dynamic)r).LocationId,
                        ((dynamic)r).Facility,
                        ((dynamic)r).Location_Type,
                        ((dynamic)r).Added_EditedBy,
                        ((dynamic)r).Added_EditedDate,
                    })
                    .Cast<object>() // Cast to object as per the method's return type
                    .ToList();

                return new PaginatedResponse<object>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<object>> GetQueryExecution(LocationListParams locationListParams)
        {
            try
            {
                var query = _context.LocationType.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<MM_LocationType, bool>>>
                {
                    c => c.IsDelete == false
                };

                if (!string.IsNullOrEmpty(locationListParams.FacilityIds))
                {
                    var facilityIds = locationListParams.FacilityIds
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == locationListParams.HeaderFacilityId);
                }

                if (locationListParams.LocationId > 0)
                {
                    filters.Add(c => c.LocationId == locationListParams.LocationId);
                }

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                // Retrieve departments that are not marked as deleted
                var resultQuery = from F in query
                                  join C in _context.Facility on F.FacilityId equals C.FacilityId
                                  join AD in _context.UserMaster on F.ModifiedBy ?? F.CreatedBy equals AD.UserId
                                  join CP in _context.Company on C.CompanyId equals CP.CompanyId
                                  where F.IsDelete == false
                                  select new
                                  {
                                      LocationId = F.LocationId,
                                      Facility = CP.CompanyName + " - " + C.FacilityName,
                                      Location_Type = F.LocationName,
                                      Added_EditedBy = AD.UserName,
                                      Added_EditedDate = F.ModifiedDate ?? F.CreatedDate
                                  };

                var resultList = await resultQuery.OrderByDescending(x => x.Added_EditedDate).ToListAsync();

                return resultList.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(locationListParams.ModuleId, locationListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, locationListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> DownloadData(LocationListParams locationListParams)
        {
            try
            {
                var query = _context.LocationType.AsQueryable();

                // Apply optional filters dynamically
                var filters = new List<Expression<Func<MM_LocationType, bool>>>
                {
                    c => c.IsDelete == false
                };

                if (!string.IsNullOrEmpty(locationListParams.FacilityIds))
                {
                    var facilityIds = locationListParams.FacilityIds
                                      .Split(',')
                                      .Select(id => int.Parse(id.Trim()))
                                      .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == locationListParams.HeaderFacilityId);
                }

                if (locationListParams.LocationId > 0)
                {
                    filters.Add(c => c.LocationId == locationListParams.LocationId);
                }

                // Apply all filters to the query
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                // Retrieve departments that are not marked as deleted
                var resultQuery = from F in query
                                  join C in _context.Facility on F.FacilityId equals C.FacilityId
                                  join CO in _context.Company on C.CompanyId equals CO.CompanyId
                                  join AD in _context.UserMaster on F.ModifiedBy ?? F.CreatedBy equals AD.UserId

                                  where F.IsDelete == false
                                  select new
                                  {
                                      Facility = CO.CompanyName +" - "+ C.FacilityName,
                                      Location_Type = F.LocationName,
                                      AddedEditedBy = AD.UserName,
                                      AddedEditedDate = F.ModifiedDate ?? F.CreatedDate
                                  };

                var resultList = await resultQuery.OrderByDescending(x => x.AddedEditedDate).ToListAsync();

                return resultList.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(locationListParams.ModuleId, locationListParams.MenuId, "GetQueryExecution - Repository", ex.Message, ex.StackTrace, locationListParams.LoginUserId);
                throw;
            }
        }

        public async Task<string> ImportLocationType([FromForm] ExcelUploadRequest request)
        {
            try
            {
                using (var stream = new MemoryStream())
                {
                    request.File.CopyTo(stream);
                    stream.Position = 0;

                    using (var workbook = new XLWorkbook(stream))
                    {
                        var worksheet = workbook.Worksheet(1);
                        var cellValue = worksheet.Cell("A1").Value.ToString();
                    }
                }

                return "File processed successfully";
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(request.ModuleId, request.MenuId, "ImportLocationType - Repository", ex.Message, ex.StackTrace, request.LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> GetLocationTypebyFacility(long FacilityId, long LoginUserId, int ModuleId, int MenuId)
        {
            try
            {
                var wares = await _context.LocationType.Where(u => u.FacilityId == FacilityId && u.IsDelete == false).Select(x => new { x.LocationId, x.LocationName }).ToListAsync();

                return wares.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "GetLocationTypebyFacility - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }
    }
}
