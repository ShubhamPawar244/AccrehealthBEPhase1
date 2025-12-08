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
using WebAPI.Services.Implementation.Common;

namespace WebAPI.Services.Implementation.MainMaster
{
    public class V1V2IntegrationService : IV1V2IntegrationService
    {
        private readonly IV1V2IntegrationRepo _v1v2IntegrationRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public V1V2IntegrationService(AppDbContext context, IV1V2IntegrationRepo v1v2IntegrationRepository, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _v1v2IntegrationRepository = v1v2IntegrationRepository;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        public async Task<Result> DownloadData(IntegrationListParams integrationListParams, string DownloadType = "Excel")
        {
            try
            {
                var records = await _v1v2IntegrationRepository.DownloadData(integrationListParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == integrationListParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await(from f in _context.Facility
                                    join c in _context.Company on f.CompanyId equals c.CompanyId
                                    where f.FacilityId == integrationListParams.HeaderFacility
                                    select new { Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                var UserName = await _context.UserMaster.Where(x => x.UserId == integrationListParams.LoginUserId).Select(x => x.UserName).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await(from lr in _context.LabelResource
                                                     join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                     where lr.MenuId == 3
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

                    //if (DownloadType.Equals("PDF", StringComparison.OrdinalIgnoreCase))
                    //{
                    //    var pdfFile = PDFDownload.GeneratePdfFile(records, logo, MenuName, Company.Company, UserName, formattedMapping);
                    //    fileBytes = pdfFile.FileContents;
                    //    mimeType = PDFDownload.PdfMimeType;
                    //    fileExtension = "pdf";
                    //}
                    
                        var excelFile = ExcelDownload.GenerateExcelFile(records, formattedMapping);
                        fileBytes = excelFile.FileContents;
                        mimeType = ExcelDownload.ExcelMimeType;
                        fileExtension = "xlsx";

                    await _eventLogService.LogEventAsync(integrationListParams.HeaderFacility, "", integrationListParams.ModuleId, integrationListParams.MenuId, "DownloadData", $"Integration List Downloaded as {DownloadType}", integrationListParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(integrationListParams.ModuleId, integrationListParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, integrationListParams.LoginUserId);

                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }

        }

        public async Task<Result> GetAllIntegartion(IntegrationListParams integrationListParams)
        {
            try
            {


                var paginatedResponse = await _v1v2IntegrationRepository.GetAllIntegration(integrationListParams);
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
                    await _eventLogService.LogEventAsync(integrationListParams.HeaderFacility, "", integrationListParams.ModuleId, integrationListParams.MenuId, "Get All Company", "Searched for All Company", integrationListParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(integrationListParams.ModuleId, integrationListParams.MenuId, "GetAllCompany", ex.Message, ex.StackTrace, integrationListParams.LoginUserId);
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
