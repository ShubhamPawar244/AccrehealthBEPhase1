using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.Incident;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using WebAPI.Helpers.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.Common;

namespace WebAPI.Services.Implementation.Incident
{
    public class IncidentCategoryService : IIncidentCategoryService
    {

        private readonly IAffectedCategoryRepo _affectedCategoryRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;
        private readonly IMainCategoryRepo _mainCategoryRepository;
        private readonly IMainCategoryQuestionsRepo _mainCategoryQuestionsRepository;
        private readonly ISubCategoryRepo _subCategoryRepository;
        private readonly ISubCategoryQuestionsRepo _subCategoryQuestionsRepository;
        private readonly IIncidentDetailRepo _incidentDetailRepository;
        private readonly IIncidentDetailQuestionsRepo _incidentDetailQuestionsRepository;
        private readonly IMenuRepo _menuRepository;
        public IncidentCategoryService(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService, IAffectedCategoryRepo affectedCategoryRepository, IMainCategoryRepo mainCategoryRepository, IMainCategoryQuestionsRepo mainCategoryQuestionsRepository,ISubCategoryRepo subCategoryRepository,ISubCategoryQuestionsRepo subCategoryQuestionsRepository, IIncidentDetailRepo incidentDetailRepository,IIncidentDetailQuestionsRepo incidentDetailQuestionsRepository, IMenuRepo menuRepository)
        {
            _context = context;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
            _affectedCategoryRepository = affectedCategoryRepository;
            _mainCategoryRepository = mainCategoryRepository;
            _mainCategoryQuestionsRepository = mainCategoryQuestionsRepository;
            _subCategoryRepository = subCategoryRepository;
            _subCategoryQuestionsRepository = subCategoryQuestionsRepository;
            _incidentDetailRepository = incidentDetailRepository;
            _incidentDetailQuestionsRepository = incidentDetailQuestionsRepository;
            _menuRepository = menuRepository;
        }
        #region Page Load
        public async Task<Result> GetPageLoadPageName(int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var loadList = await _menuRepository.GetQuestionsMenuList(ModuleId, MenuId, LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = loadList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get Page Load Page Name", "PageLoadData - Service", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetPageLoadFacility(int ModuleId, int MenuId, long LoginUserId)
        {
            try
            {
                var loadList = await _affectedCategoryRepository.GetPageLoadFacility(ModuleId, MenuId, LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = loadList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get Page Load Facility", "PageLoadData - Service", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetPageLoadAffectedCategory(int ModuleId, int MenuId, long LoginUserId, long HeaderFacilityId)
        {
            try
            {


                var loadList = await _affectedCategoryRepository.GetPageLoadAffectedCategory(ModuleId, MenuId, LoginUserId, HeaderFacilityId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = loadList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get Page Load Affected Category", "PageLoadData - Service", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetPageLoadMainCategory(int ModuleId, int MenuId, long LoginUserId, int AffectedCategoryId, long HeaderFacilityId)
        {
            try
            {


                var loadList = await _mainCategoryRepository.GetPageLoadMainCategory(ModuleId, MenuId, LoginUserId, AffectedCategoryId, HeaderFacilityId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = loadList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get Page Load Main Category", "PageLoadData - Service", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetPageLoadSubCategory(int ModuleId, int MenuId, long LoginUserId, long MainCategoryId)
        {
            try
            {


                var loadList = await _subCategoryRepository.GetPageLoadSubCategory(ModuleId, MenuId, LoginUserId, MainCategoryId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = loadList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get Page Load Sub Category", "PageLoadData - Service", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetPageLoadIncidentDetail(int ModuleId, int MenuId, long LoginUserId, long SubCategoryId)
        {
            try
            {


                var loadList = await _incidentDetailRepository.GetPageLoadIncidentDetail(ModuleId, MenuId, LoginUserId, SubCategoryId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = loadList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Get Page Load Incident Detail", "PageLoadData - Service", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion

        #region Affected Category
        public async Task<Result> GetAllAffectedCategory(AffectedCategoryParams affectedCategoryParams)
        {
            try
            {
                var paginatedResponse = await _affectedCategoryRepository.GetAllAffectedCategory(affectedCategoryParams);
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
                    await _eventLogService.LogEventAsync(affectedCategoryParams.HeaderFacilityId, "", affectedCategoryParams.ModuleId, affectedCategoryParams.MenuId, "Get All Category Affected", "Searched for All Category Affected", affectedCategoryParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(affectedCategoryParams.ModuleId, affectedCategoryParams.MenuId, "GetAllAffectedCategory", ex.Message, ex.StackTrace, affectedCategoryParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetAffectedCategoryById(int AffectedCategoryId, long LoginUserId, int MenuId)
        {

            var existingCA = await (from ca in _context.AffectedCategory
           .Where(u => u.AffectedCategoryId == AffectedCategoryId).DefaultIfEmpty()
                                    select ca).FirstOrDefaultAsync();
            if (existingCA == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from ca in _context.Menu
           .Where(u => u.MenuId == MenuId)
                                  select (int)ca.ModuleId).FirstOrDefaultAsync();

            try
            {
                string affectedCategory = await (from ca in _context.AffectedCategory
           .Where(u => u.AffectedCategoryId == AffectedCategoryId)
                                                 select ca.AffectedCategory).FirstOrDefaultAsync();


                var CA = await _affectedCategoryRepository.GetAffectedCategoryById(AffectedCategoryId, LoginUserId, moduleId, MenuId);
                await _eventLogService.LogEventAsync(existingCA.FacilityId, "", moduleId, MenuId, "Get Affected Category By Id", $"Searched for Affected Category {affectedCategory} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = CA
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Facility", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateAffectedCategory(IM_AffectedCategory affectedCategory)
        {
            try
            {
                if (string.IsNullOrEmpty(affectedCategory.FacilityIds))
                {
                    return new Result
                    {
                        Message = "FacilityIds cannot be null or empty.",
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Check for existing records and create new ones for each facility
                var createdRecords = await _affectedCategoryRepository.CreateAffectedCategory(affectedCategory);

                if (createdRecords.Count == 0 || createdRecords == null || !createdRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.CAExist,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Log events for created records
                foreach (var created in createdRecords)
                {
                    _eventLogService.LogEvent(created.FacilityId, "", created.ModuleId, created.MenuId, "Create", $"Created Affected Category: {created.AffectedCategory}", created.LoginUserId);
                }

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = createdRecords
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(affectedCategory.ModuleId, affectedCategory.MenuId, "AffectedCategory", "Affected Category", ex.Message, affectedCategory.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateAffectedCategory(IM_AffectedCategory affectedCategory)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existingCA = await _context.AffectedCategory.FindAsync(affectedCategory.AffectedCategoryId);
                var oldcadata = existingCA.Clone();

                var updatedCA = await _affectedCategoryRepository.UpdateAffectedCategory(affectedCategory);
                if (updatedCA == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                await transaction.CommitAsync();
                long eventId = _eventLogService.LogEvent(affectedCategory.FacilityId, "", affectedCategory.ModuleId, affectedCategory.MenuId, "Update", $"Updated Affected Category for {affectedCategory.AffectedCategory}", affectedCategory.LoginUserId);
                _context.AddAuditLogs(eventId, affectedCategory.FacilityId, "", affectedCategory.ModuleId, affectedCategory.MenuId, affectedCategory.LoginUserId, oldcadata, affectedCategory);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = affectedCategory
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(affectedCategory.ModuleId, affectedCategory.MenuId, "UpdateAffectedCategory - Service",
                    ex.Message, ex.StackTrace, affectedCategory.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DeleteAffectedCategory(int AffectedCategoryId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existingCA = await (from ca in _context.AffectedCategory
                   .Where(u => u.AffectedCategoryId == AffectedCategoryId)
                   .DefaultIfEmpty()
                                    select ca).FirstOrDefaultAsync();
            if (existingCA == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = AffectedCategoryId

                };
            }

            try
            {
                await _affectedCategoryRepository.DeleteAffectedCategory(AffectedCategoryId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(existingCA.FacilityId, "", moduleId, MenuId, "Delete", $"Deleted Affected Category - {existingCA.AffectedCategory}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = AffectedCategoryId

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Affected Category", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadData(AffectedCategoryParams affectedCategoryParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(affectedCategoryParams.HeaderFacilityId, "", affectedCategoryParams.ModuleId, affectedCategoryParams.MenuId, "DownloadData", "Initiated Affected Category records download", affectedCategoryParams.LoginUserId);

                // Fetch query results
                var records = await _affectedCategoryRepository.DownloadData(affectedCategoryParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == affectedCategoryParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from f in _context.Facility
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where f.FacilityId == affectedCategoryParams.HeaderFacilityId
                                     select new { Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                var UserName = await _context.UserMaster.Where(x => x.UserId == affectedCategoryParams.LoginUserId).Select(x => x.UserName).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 21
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
                        var pdfFile = PDFDownload.GeneratePdfFile(records, logo, MenuName, Company.Company, UserName, formattedMapping);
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
                await _errorLogService.LogErrorAsync(affectedCategoryParams.ModuleId, affectedCategoryParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, affectedCategoryParams.LoginUserId);

                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        #endregion

        #region Main Category
        public async Task<Result> GetAllMainCategory(MainCategoryParams mainCategoryParams)
        {
            try
            {
                var paginatedResponse = await _mainCategoryRepository.GetAllMainCategory(mainCategoryParams);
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
                    await _eventLogService.LogEventAsync(mainCategoryParams.HeaderFacilityId, "", mainCategoryParams.ModuleId, mainCategoryParams.MenuId, "Get All Main Category", "Searched for All Main Category", mainCategoryParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(mainCategoryParams.ModuleId, mainCategoryParams.MenuId, "GetAllMainCategory", ex.Message, ex.StackTrace, mainCategoryParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetMainCategoryById(int MainCategoryId, long LoginUserId, int MenuId)
        {

            var existingCA = await (from ca in _context.MainCategory
           .Where(u => u.MainCategoryId == MainCategoryId).DefaultIfEmpty()
                                    select ca).FirstOrDefaultAsync();
            if (existingCA == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from ca in _context.Menu
           .Where(u => u.MenuId == MenuId)
                                  select (int)ca.ModuleId).FirstOrDefaultAsync();

            try
            {
                string mainCategory = await (from ca in _context.MainCategory.Where(u => u.MainCategoryId == MainCategoryId)
                                                 select ca.MainCategory).FirstOrDefaultAsync();

                var CA = await _mainCategoryRepository.GetMainCategoryById(MainCategoryId, LoginUserId, moduleId, MenuId);
                await _eventLogService.LogEventAsync(existingCA.FacilityId, "", moduleId, MenuId, "Get Main Category By Id", $"Searched for Main Category {mainCategory} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = CA
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Facility", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateMainCategory(IM_MainCategory mainCategory)
        {
            try
            {
                if (string.IsNullOrEmpty(mainCategory.FacilityIds))
                {
                    return new Result
                    {
                        Message = "FacilityIds cannot be null or empty.",
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Check for existing records and create new ones for each facility
                var createdRecords = await _mainCategoryRepository.CreateMainCategory(mainCategory);

                if (createdRecords.Count == 0 || createdRecords == null || !createdRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.MCExist,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Log events for created records
                foreach (var created in createdRecords)
                {
                    _eventLogService.LogEvent(created.FacilityId, "", created.ModuleId, created.MenuId, "Create", $"Created Main Category: {created.MainCategory}", created.LoginUserId);
                }

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = createdRecords
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mainCategory.ModuleId, mainCategory.MenuId, "MainCategory", "Main Category", ex.Message, mainCategory.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateMainCategory(IM_MainCategory mainCategory)
        {
            try
            {
                var existingCA = await _context.MainCategory.FindAsync(mainCategory.MainCategoryId);
                var oldcadata = existingCA.Clone();

                var updatedCA = await _mainCategoryRepository.UpdateMainCategory(mainCategory);
                if (updatedCA == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                long eventId = _eventLogService.LogEvent(mainCategory.FacilityId, "", mainCategory.ModuleId, mainCategory.MenuId, "Update", $"Updated Main Category for {mainCategory.MainCategory}", mainCategory.LoginUserId);
                _context.AddAuditLogs(eventId, mainCategory.FacilityId, "", mainCategory.ModuleId, mainCategory.MenuId, mainCategory.LoginUserId, oldcadata, mainCategory);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = mainCategory
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mainCategory.ModuleId, mainCategory.MenuId, "UpdateMainCategory - Service",
                    ex.Message, ex.StackTrace, mainCategory.LoginUserId);

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DeleteMainCategory(int MainCategoryId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existingCA = await (from ca in _context.MainCategory
                   .Where(u => u.MainCategoryId == MainCategoryId)
                   .DefaultIfEmpty()
                                    select ca).FirstOrDefaultAsync();
            if (existingCA == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = MainCategoryId

                };
            }

            try
            {
                await _mainCategoryRepository.DeleteMainCategory(MainCategoryId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(existingCA.FacilityId, "", moduleId, MenuId, "Delete", $"Deleted Main Category - {existingCA.MainCategory}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = MainCategoryId

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Main Category", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadData(MainCategoryParams mainCategoryParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(mainCategoryParams.HeaderFacilityId, "", mainCategoryParams.ModuleId, mainCategoryParams.MenuId, "DownloadData", "Initiated Main Category records download", mainCategoryParams.LoginUserId);

                // Fetch query results
                var records = await _mainCategoryRepository.DownloadData(mainCategoryParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == mainCategoryParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from f in _context.Facility
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where f.FacilityId == mainCategoryParams.HeaderFacilityId
                                     select new { Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                var UserName = await _context.UserMaster.Where(x => x.UserId == mainCategoryParams.LoginUserId).Select(x => x.UserName).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 21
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
                        var pdfFile = PDFDownload.GeneratePdfFile(records, logo, MenuName, Company.Company, UserName, formattedMapping);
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
                await _errorLogService.LogErrorAsync(mainCategoryParams.ModuleId, mainCategoryParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, mainCategoryParams.LoginUserId);

                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        #endregion

        #region Main Category Questions
        public async Task<Result> GetMainCategoryFormBuilderById(MainCategoryQuestionsParams mainCategoryQuestionsParams)
        {
            try
            {
                string menuName = await (from um in _context.Menu
                .Where(u => u.MenuId == mainCategoryQuestionsParams.MenuId)
                                         select um.MenuName).FirstOrDefaultAsync();

                var formBuilderList = await _mainCategoryQuestionsRepository.GetFormBuilderDatabyID(mainCategoryQuestionsParams);

                await _eventLogService.LogEventAsync(mainCategoryQuestionsParams.HeaderFacilityId, "", mainCategoryQuestionsParams.PageModuleId, mainCategoryQuestionsParams.PageMenuId, "Get Main Category Form Builder By Id", $"Searched for Main Category Form Builder - {menuName} ", mainCategoryQuestionsParams.LoginUserId);

                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = formBuilderList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(mainCategoryQuestionsParams.PageModuleId, mainCategoryQuestionsParams.PageMenuId, "Form Builder", "Get Form Builder By Id - Service", ex.Message, mainCategoryQuestionsParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> SaveMainCategoryFormBuilder(MainCategoryFormBuilder formBuilder)
        {
            try
            {
                var menuName = await _context.Menu.Where(x => x.MenuId == formBuilder.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                long eventId = _eventLogService.LogEvent(formBuilder.HeaderFacilityId, "", formBuilder.PageModuleId, formBuilder.PageMenuId, "Create/Update", $"Save Main Category Form Builder : {menuName}", formBuilder.LoginUserId);

                var saveFormBuilder = await _mainCategoryQuestionsRepository.SaveFormBuilder(formBuilder);

                return new Result
                {
                    Message = Message.Submit,
                    Status = Status.Success,
                    Data = saveFormBuilder
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(formBuilder.PageModuleId, formBuilder.PageMenuId, "Form Builder", "Save Main Category Form Builder", ex.Message, formBuilder.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion

        #region Sub Category
        public async Task<Result> GetAllSubCategory(SubCategoryParams subCategoryParams)
        {
            try
            {
                var paginatedResponse = await _subCategoryRepository.GetAllSubCategory(subCategoryParams);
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
                    await _eventLogService.LogEventAsync(subCategoryParams.HeaderFacilityId, "", subCategoryParams.ModuleId, subCategoryParams.MenuId, "Get All Sub Category", "Searched for All Sub Category", subCategoryParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(subCategoryParams.ModuleId, subCategoryParams.MenuId, "GetAllSubCategory", ex.Message, ex.StackTrace, subCategoryParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetSubCategoryById(int SubCategoryId, long LoginUserId, int MenuId)
        {

            var existingCA = await (from ca in _context.IncidentSubCategory
           .Where(u => u.SubCategoryId == SubCategoryId).DefaultIfEmpty()
                                    select ca).FirstOrDefaultAsync();
            if (existingCA == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from ca in _context.Menu
           .Where(u => u.MenuId == MenuId)
                                  select (int)ca.ModuleId).FirstOrDefaultAsync();

            try
            {
                string subCategory = await (from ca in _context.IncidentSubCategory.Where(u => u.SubCategoryId == SubCategoryId)
                                             select ca.SubCategory).FirstOrDefaultAsync();

                var CA = await _subCategoryRepository.GetSubCategoryById(SubCategoryId, LoginUserId, moduleId, MenuId);
                await _eventLogService.LogEventAsync(existingCA.FacilityId, "", moduleId, MenuId, "Get Sub Category By Id", $"Searched for Sub Category {subCategory} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = CA
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Facility", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateSubCategory(IM_IncidentSubCategory subCategory)
        {
            try
            {
                if (string.IsNullOrEmpty(subCategory.FacilityIds))
                {
                    return new Result
                    {
                        Message = "FacilityIds cannot be null or empty.",
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Check for existing records and create new ones for each facility
                var createdRecords = await _subCategoryRepository.CreateSubCategory(subCategory);

                if (createdRecords.Count == 0 || createdRecords == null || !createdRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.SCExist,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Log events for created records
                foreach (var created in createdRecords)
                {
                    _eventLogService.LogEvent(created.FacilityId, "", created.ModuleId, created.MenuId, "Create", $"Created Sub Category: {created.SubCategory}", created.LoginUserId);
                }

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = createdRecords
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(subCategory.ModuleId, subCategory.MenuId, "SubCategory", "Sub Category", ex.Message, subCategory.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateSubCategory(IM_IncidentSubCategory subCategory)
        {
            try
            {
                var existingCA = await _context.IncidentSubCategory.FindAsync(subCategory.SubCategoryId);
                var oldcadata = existingCA.Clone();

                var updatedCA = await _subCategoryRepository.UpdateSubCategory(subCategory);
                if (updatedCA == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                long eventId = _eventLogService.LogEvent(subCategory.FacilityId, "", subCategory.ModuleId, subCategory.MenuId, "Update", $"Updated Sub Category for {subCategory.SubCategory}", subCategory.LoginUserId);
                _context.AddAuditLogs(eventId, subCategory.FacilityId, "", subCategory.ModuleId, subCategory.MenuId, subCategory.LoginUserId, oldcadata, subCategory);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = subCategory
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(subCategory.ModuleId, subCategory.MenuId, "UpdateSubCategory - Service",
                    ex.Message, ex.StackTrace, subCategory.LoginUserId);

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DeleteSubCategory(int SubCategoryId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existingCA = await (from ca in _context.IncidentSubCategory
                   .Where(u => u.SubCategoryId == SubCategoryId)
                   .DefaultIfEmpty()
                                    select ca).FirstOrDefaultAsync();
            if (existingCA == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = SubCategoryId

                };
            }

            try
            {
                await _subCategoryRepository.DeleteSubCategory(SubCategoryId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(existingCA.FacilityId, "", moduleId, MenuId, "Delete", $"Deleted Sub Category - {existingCA.SubCategory}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = SubCategoryId

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Sub Category", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadData(SubCategoryParams subCategoryParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(subCategoryParams.HeaderFacilityId, "", subCategoryParams.ModuleId, subCategoryParams.MenuId, "DownloadData", "Initiated Sub Category records download", subCategoryParams.LoginUserId);

                // Fetch query results
                var records = await _subCategoryRepository.DownloadData(subCategoryParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == subCategoryParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from f in _context.Facility
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where f.FacilityId == subCategoryParams.HeaderFacilityId
                                     select new { Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                var UserName = await _context.UserMaster.Where(x => x.UserId == subCategoryParams.LoginUserId).Select(x => x.UserName).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 21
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
                        var pdfFile = PDFDownload.GeneratePdfFile(records, logo, MenuName, Company.Company, UserName, formattedMapping);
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
                await _errorLogService.LogErrorAsync(subCategoryParams.ModuleId, subCategoryParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, subCategoryParams.LoginUserId);

                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        #endregion

        #region Sub Category Questions
        public async Task<Result> GetSubCategoryFormBuilderById(SubCategoryQuestionsParams subCategoryQuestionsParams)
        {
            try
            {
                string menuName = await (from um in _context.Menu
                .Where(u => u.MenuId == subCategoryQuestionsParams.MenuId)
                                         select um.MenuName).FirstOrDefaultAsync();

                var formBuilderList = await _subCategoryQuestionsRepository.GetFormBuilderDatabyID(subCategoryQuestionsParams);

                await _eventLogService.LogEventAsync(subCategoryQuestionsParams.HeaderFacilityId, "", subCategoryQuestionsParams.PageModuleId, subCategoryQuestionsParams.PageMenuId, "Get Sub Category Form Builder By Id", $"Searched for Main Category Form Builder - {menuName} ", subCategoryQuestionsParams.LoginUserId);

                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = formBuilderList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(subCategoryQuestionsParams.PageModuleId, subCategoryQuestionsParams.PageMenuId, "Form Builder", "Get Sub Category Form Builder By Id - Service", ex.Message, subCategoryQuestionsParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> SaveSubCategoryFormBuilder(SubCategoryFormBuilder formBuilder)
        {
            try
            {
                var menuName = await _context.Menu.Where(x => x.MenuId == formBuilder.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                long eventId = _eventLogService.LogEvent(formBuilder.HeaderFacilityId, "", formBuilder.PageModuleId, formBuilder.PageMenuId, "Create/Update", $"Save Sub Category Form Builder : {menuName}", formBuilder.LoginUserId);

                var saveFormBuilder = await _subCategoryQuestionsRepository.SaveFormBuilder(formBuilder);

                return new Result
                {
                    Message = Message.Submit,
                    Status = Status.Success,
                    Data = saveFormBuilder
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(formBuilder.PageModuleId, formBuilder.PageMenuId, "Form Builder", "Save Sub Category Form Builder", ex.Message, formBuilder.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion

        #region Incident Detail
        public async Task<Result> GetAllIncidentDetail(IncidentDetailParams incidentDetailParams)
        {
            try
            {
                var paginatedResponse = await _incidentDetailRepository.GetAllIncidentDetail(incidentDetailParams);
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
                    await _eventLogService.LogEventAsync(incidentDetailParams.HeaderFacilityId, "", incidentDetailParams.ModuleId, incidentDetailParams.MenuId, "Get All incident Detail", "Searched for All incident Detail", incidentDetailParams.LoginUserId);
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
                await _errorLogService.LogErrorAsync(incidentDetailParams.ModuleId, incidentDetailParams.MenuId, "GetAllIncidentDetail", ex.Message, ex.StackTrace, incidentDetailParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetIncidentDetailById(int IncidentDetailId, long LoginUserId, int MenuId)
        {

            var existingCA = await (from ca in _context.IncidentDetail
           .Where(u => u.IncidentDetailId == IncidentDetailId).DefaultIfEmpty()
                                    select ca).FirstOrDefaultAsync();
            if (existingCA == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = null
                };
            }
            int moduleId = await (from ca in _context.Menu
           .Where(u => u.MenuId == MenuId)
                                  select (int)ca.ModuleId).FirstOrDefaultAsync();

            try
            {
                string incidentDetail = await (from ca in _context.IncidentDetail.Where(u => u.IncidentDetailId == IncidentDetailId)
                                            select ca.IncidentDetail).FirstOrDefaultAsync();

                var CA = await _incidentDetailRepository.GetIncidentDetailById(IncidentDetailId, LoginUserId, moduleId, MenuId);
                await _eventLogService.LogEventAsync(existingCA.FacilityId, "", moduleId, MenuId, "Get Incident Detail By Id", $"Searched for Incident Detail {incidentDetail} ", LoginUserId);
                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = CA
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Facility", "Search By Id", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> CreateIncidentDetail(IM_IncidentDetail incidentDetail)
        {
            try
            {
                if (string.IsNullOrEmpty(incidentDetail.FacilityIds))
                {
                    return new Result
                    {
                        Message = "FacilityIds cannot be null or empty.",
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Check for existing records and create new ones for each facility
                var createdRecords = await _incidentDetailRepository.CreateIncidentDetail(incidentDetail);

                if (createdRecords.Count == 0 || createdRecords == null || !createdRecords.Any())
                {
                    return new Result
                    {
                        Message = Message.IDExist,
                        Status = Status.Success,
                        Data = null
                    };
                }

                // Log events for created records
                foreach (var created in createdRecords)
                {
                    _eventLogService.LogEvent(created.FacilityId, "", created.ModuleId, created.MenuId, "Create", $"Created Incident Detail: {created.IncidentDetail}", created.LoginUserId);
                }

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = createdRecords
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentDetail.ModuleId, incidentDetail.MenuId, "IncidentDetail", "Incident Detail", ex.Message, incidentDetail.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateIncidentDetail(IM_IncidentDetail incidentDetail)
        {
            try
            {
                var existingCA = await _context.IncidentDetail.FindAsync(incidentDetail.IncidentDetailId);
                var oldcadata = existingCA.Clone();

                var updatedCA = await _incidentDetailRepository.UpdateIncidentDetail(incidentDetail);
                if (updatedCA == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }

                long eventId = _eventLogService.LogEvent(incidentDetail.FacilityId, "", incidentDetail.ModuleId, incidentDetail.MenuId, "Update", $"Updated Incident Detail for {incidentDetail.IncidentDetail}", incidentDetail.LoginUserId);
                _context.AddAuditLogs(eventId, incidentDetail.FacilityId, "", incidentDetail.ModuleId, incidentDetail.MenuId, incidentDetail.LoginUserId, oldcadata, incidentDetail);
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = incidentDetail
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentDetail.ModuleId, incidentDetail.MenuId, "UpdateIncidentDetail - Service",
                    ex.Message, ex.StackTrace, incidentDetail.LoginUserId);

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DeleteIncidentDetail(int IncidentDetailId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existingCA = await (from ca in _context.IncidentDetail
                   .Where(u => u.IncidentDetailId == IncidentDetailId)
                   .DefaultIfEmpty()
                                    select ca).FirstOrDefaultAsync();
            if (existingCA == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = IncidentDetailId

                };
            }

            try
            {
                await _incidentDetailRepository.DeleteIncidentDetail(IncidentDetailId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(existingCA.FacilityId, "", moduleId, MenuId, "Delete", $"Deleted Incident Detail - {existingCA.IncidentDetail}", LoginUserId);
                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = IncidentDetailId

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Incident Detail", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> DownloadData(IncidentDetailParams incidentDetailParams, string downloadType = "Excel")
        {
            try
            {
                // Log the event
                await _eventLogService.LogEventAsync(incidentDetailParams.HeaderFacilityId, "", incidentDetailParams.ModuleId, incidentDetailParams.MenuId, "DownloadData", "Initiated Incident Detail records download", incidentDetailParams.LoginUserId);

                // Fetch query results
                var records = await _incidentDetailRepository.DownloadData(incidentDetailParams);

                //fetch Group logo
                var logo = await _context.GroupConfig.Select(x => x.GroupLogo).FirstOrDefaultAsync();
                var MenuName = await _context.Menu.Where(x => x.MenuId == incidentDetailParams.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                var Company = await (from f in _context.Facility
                                     join c in _context.Company on f.CompanyId equals c.CompanyId
                                     where f.FacilityId == incidentDetailParams.HeaderFacilityId
                                     select new { Company = c.CompanyName + " - " + f.FacilityName }).FirstOrDefaultAsync();
                var UserName = await _context.UserMaster.Where(x => x.UserId == incidentDetailParams.LoginUserId).Select(x => x.UserName).FirstOrDefaultAsync();

                if (records.Count > 0)
                {
                    byte[] fileBytes;
                    string mimeType;
                    string fileExtension;

                    // Fetch the mapping from "tbl_mm_labelresources"
                    var labelResourceMapping = await (from lr in _context.LabelResource
                                                      join pu in _context.PageUtility on lr.FieldLabelId equals pu.FieldLabelId
                                                      where lr.MenuId == 21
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
                        var pdfFile = PDFDownload.GeneratePdfFile(records, logo, MenuName, Company.Company, UserName, formattedMapping);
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
                await _errorLogService.LogErrorAsync(incidentDetailParams.ModuleId, incidentDetailParams.MenuId, "DownloadData - Service", ex.Message, ex.StackTrace, incidentDetailParams.LoginUserId);

                return new Result
                {
                    Status = Status.Failure,
                    Message = Message.FileFailure,
                    Data = null
                };
            }
        }

        #endregion

        #region Incident Detail Questions
        public async Task<Result> GetIncidentDetailFormBuilderById(IncidentDetailQuestionsParams incidentDetailQuestionsParams)
        {
            try
            {
                string menuName = await (from um in _context.Menu
                .Where(u => u.MenuId == incidentDetailQuestionsParams.MenuId)
                                         select um.MenuName).FirstOrDefaultAsync();

                var formBuilderList = await _incidentDetailQuestionsRepository.GetFormBuilderDatabyID(incidentDetailQuestionsParams);

                await _eventLogService.LogEventAsync(incidentDetailQuestionsParams.HeaderFacilityId, "", incidentDetailQuestionsParams.PageModuleId, incidentDetailQuestionsParams.PageMenuId, "Get Incident Detail Form Builder By Id", $"Searched for Main Category Form Builder - {menuName} ", incidentDetailQuestionsParams.LoginUserId);

                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = formBuilderList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(incidentDetailQuestionsParams.PageModuleId, incidentDetailQuestionsParams.PageMenuId, "Form Builder", "Get Incident Detail Form Builder By Id - Service", ex.Message, incidentDetailQuestionsParams.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> SaveIncidentDetailFormBuilder(IncidentDetailFormBuilder formBuilder)
        {
            try
            {
                var menuName = await _context.Menu.Where(x => x.MenuId == formBuilder.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                long eventId = _eventLogService.LogEvent(formBuilder.HeaderFacilityId, "", formBuilder.PageModuleId, formBuilder.PageMenuId, "Create/Update", $"Save Incident Detail Form Builder : {menuName}", formBuilder.LoginUserId);

                var saveFormBuilder = await _incidentDetailQuestionsRepository.SaveFormBuilder(formBuilder);

                return new Result
                {
                    Message = Message.Submit,
                    Status = Status.Success,
                    Data = saveFormBuilder
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(formBuilder.PageModuleId, formBuilder.PageMenuId, "Form Builder", "Save Incident Detail Form Builder", ex.Message, formBuilder.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }
        #endregion
    }
}
