using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;

namespace WebAPI.Services.Implementation.MainMaster
{
    public class LocationTypeService : ILocationTypeService
    {
        private readonly AppDbContext _context;
        private readonly ILocationTypeRepo _locationTypeRepository;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public LocationTypeService(AppDbContext context, ILocationTypeRepo locationTypeRepository, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _locationTypeRepository = locationTypeRepository;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        public async Task<Result> PageLoadLocationTypeData(long MenuId, long LoginUserId, int HeaderFacilityId)
        {
            int moduleId = await (from um in _context.Menu
                      .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;
            try
            {
                

                var locationList = await _locationTypeRepository.PageLoadLocationTypeData(LoginUserId, moduleId, (int)MenuId, HeaderFacilityId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = locationList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, (int)MenuId, "Location", "PageLoadLocationTypeData - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetAllLocationTypes(LocationListParams locationListParams)
        {
            try
            {
                var paginatedResponse = await _locationTypeRepository.GetAllLocationTypes(locationListParams);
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
                    await _eventLogService.LogEventAsync(locationListParams.HeaderFacilityId, "", locationListParams.ModuleId, locationListParams.MenuId, "View", "Viewed All Location Types", locationListParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(locationListParams.ModuleId, locationListParams.MenuId, "GetAllLocationTypes", ex.Message, ex.StackTrace, locationListParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }


        public async Task<Result> CreateLocationType(MM_LocationType location)
        {
            try
            {

                var createdLocation = await _locationTypeRepository.CreateLocationType(location);
                if (createdLocation.Count == 0)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Success,
                        Data = location
                    };
                }
                
                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = location
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(location.ModuleId, location.MenuId, "Location Type", "Create Location Type", ex.Message, location.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateLocationType(MM_LocationType location)
        {
            try
            {
                var existingLocation = await _context.LocationType.FindAsync(location.LocationId);
                if (existingLocation == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = location
                    };
                }

                // Check for existing Location Type by code
                bool isExistingLocation = await _locationTypeRepository.IsLocationTypeExists(location);
                if (isExistingLocation)
                {
                    return new Result
                    {
                        Message = Message.Exist,
                        Status = Status.Success,
                        Data = location.LocationName
                    };
                }

                

                var updatedLocation = await _locationTypeRepository.UpdateLocationType(location);
                if (updatedLocation == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                // Log the update event
                long eventId = _eventLogService.LogEvent((long)location.FacilityId, "", location.ModuleId, location.MenuId, "Update", $"Updated Location Type: {location.LocationName}", location.LoginUserId);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = location
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(location.ModuleId, location.MenuId, "Update Location Type", ex.Message, ex.StackTrace, location.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DeleteLocationType(int LocationId, long LoginUserId, int MenuId)
        {
            var existingLocation = await (from um in _context.LocationType
                    .Where(u => u.LocationId == LocationId)
                    .DefaultIfEmpty()
                                            select um
            ).FirstOrDefaultAsync();

            if (existingLocation == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = LocationId.ToString()

                };
            }
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;

            try
            {
                string locationName = await (from um in _context.LocationType
               .Where(u => u.LocationId == LocationId)
                                               select um.LocationName).FirstOrDefaultAsync();

                await _locationTypeRepository.DeleteLocationType(LocationId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent((long)existingLocation.FacilityId, "",moduleId, MenuId, "Delete", $"Deleted Location Type - {locationName}", (int)LoginUserId);
                //_context.AddAuditLogs(eventId, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = LocationId.ToString()

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Location Type", "Delete", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetLocationTypeById(int LocationId, long LoginUserId, int MenuId)
        {
            var existingLocation = await (from um in _context.LocationType
           .Where(u => u.LocationId == LocationId)
           .DefaultIfEmpty()
                                            select um).FirstOrDefaultAsync();

            if (existingLocation == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = LocationId.ToString()

                };
            }
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;

            try
            {
                string locationName = await (from um in _context.LocationType
                .Where(u => u.LocationId == LocationId)
                                               select um.LocationName).FirstOrDefaultAsync();

                var locationList = await _locationTypeRepository.GetLocationTypebyID(LocationId, LoginUserId, moduleId, MenuId);
                await _eventLogService.LogEventAsync((long)existingLocation.FacilityId, "",moduleId, MenuId, "Get Location Type By Id", $"Searched for Location Type - {locationName} ", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = locationList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Location Type", "Get Location Type By Id - Service", ex.Message, (int)LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadData(LocationListParams locationListParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(locationListParams.HeaderFacilityId, "",locationListParams.ModuleId, locationListParams.MenuId, "DownloadData", "Initiated Staff records download", locationListParams.LoginUserId);


                // Fetch query results
                var records = await _locationTypeRepository.DownloadData(locationListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == locationListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from f in _context.Facility
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where f.FacilityId == locationListParams.HeaderFacilityId
                                     select new { Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                var UserName = await _context.UserMaster.Where(x => x.UserId == locationListParams.LoginUserId).Select(x => x.UserName).FirstOrDefaultAsync();


                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 6
                                                            && !string.IsNullOrEmpty(lr.TableColumnMapping)
                                                            && pu.ScreenSection != "Search"
                                                      select new
                                                      {
                                                          lr.FieldEnglishLabel,
                                                          lr.TableColumnMapping,
                                                          IsShow = pu.IsShow ?? true // Convert nullable bool to non-nullable
                                                      })
                                 .Distinct()
                                 .ToListAsync();

                    var formattedMapping = labelResourceMapping
                    .Select(lr => (lr.TableColumnMapping, lr.FieldEnglishLabel, lr.IsShow))
                    .ToList();

                    if (downloadType.Equals("PDF", StringComparison.OrdinalIgnoreCase))
                    {
                        var pdfFile = PDFDownload.GeneratePdfFile(records, logo, MenuName, Company.Company,UserName, formattedMapping);
                        fileBytes = pdfFile.FileContents;
                        mimeType = PDFDownload.PdfMimeType;
                        fileExtension = "pdf";
                    }
                    else // Default to Excel
                    {
                        var excelFile = ExcelDownload.GenerateExcelFile(records, formattedMapping);
                        fileBytes = excelFile.FileContents;
                        mimeType = ExcelDownload.ExcelMimeType;
                        fileExtension = "xlsx";
                    }

                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.FileSuccess,
                        Data = new { fileBytes, mimeType, fileExtension }
                    };
                }
                else
                {
                    return new Result
                    {
                        Status = Status.Success,
                        Message = Message.NoRecord,
                        Data = null
                    };
                }
            }
            catch (Exception ex)
            {
                // Log the error
                await _errorLogService.LogErrorAsync(locationListParams.ModuleId, locationListParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, locationListParams.LoginUserId);

                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        public async Task<Result> ImportLocationType([FromForm] ExcelUploadRequest request)
        {
            try
            {
                var paginatedResponse = await _locationTypeRepository.ImportLocationType(request);
                if (paginatedResponse == "")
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
                await _errorLogService.LogErrorAsync(request.ModuleId, request.MenuId, "ImportLocationType", ex.Message, ex.StackTrace, request.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetLocationTypebyFacility(long FacilityId, long LoginUserId,int ModuleId, int MenuId)
        {
            try
            {
                var locationList = await _locationTypeRepository.GetLocationTypebyFacility(FacilityId, LoginUserId, ModuleId, MenuId);
                await _eventLogService.LogEventAsync(FacilityId, "", ModuleId, MenuId, "Get Location Type by Facility", $"Searched for All Location Types", (int)LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = locationList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Location Type", "Get Location Type by Facility - Service", ex.Message, (int)LoginUserId);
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
