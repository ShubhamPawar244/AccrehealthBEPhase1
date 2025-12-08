using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using WebAPI.Models.MainMaster;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models.Incident;
using System.Linq.Expressions;
using Elastic.Clients.Elasticsearch.MachineLearning;
namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentSubMasterRepo : IIncidentSubMasterRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;

        public IncidentSubMasterRepo(AppDbContext context, IErrorLogService errorLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
        }
        public async Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId)
        {
            try
            {
                // Dateformat
                var dateformatList = await (from D in _context.CommonListOfValues
                                            where D.IsDelete == false && D.ListGroupKey == "DateFormat"
                                            select new
                                            {
                                                D.ListOfValueId,
                                                D.ListOfValue,
                                                D.ListGroupKey,
                                                D.OrderSequence
                                            }).ToListAsync();
                // Dateformat
                var ResetNumberingList = await (from D in _context.CommonListOfValues
                                            where D.IsDelete == false && D.ListGroupKey == "ResetNumbering"
                                            select new
                                            {
                                                D.ListOfValueId,
                                                D.ListOfValue,
                                                D.ListGroupKey,
                                                D.OrderSequence
                                            }).ToListAsync();

                // Facility List
                var facilityList = await (from F in _context.Facility
                                          join C in _context.Company on F.CompanyId equals C.CompanyId
                                          where F.IsDelete == false && F.IsActive == true && F.FacilityId != 1
                                          && C.IsDelete==false && C.IsActive == true
                                          select new
                                          {
                                              F.FacilityId,
                                              FacilityName = C.CompanyName+"-"+F.FacilityName,
                                              F.FacilityCode
                                          }).OrderBy(f => f.FacilityName).ToListAsync();

                //common setup sub master

                var commonSetupSubMaster = await (from CS in _context.CommonSetupSubMaster
                                                  join CB in _context.UserMaster on CS.CreatedBy equals CB.UserId
                                                  join MB in _context.UserMaster on CS.ModifiedBy equals MB.UserId into MBgroup
                                                  from MB in MBgroup.DefaultIfEmpty()
                                                  where CB.IsDelete == false && CB.ActiveStatus == "Active"
                                                  select new
                                                  {
                                                      CS.CommonSetupId,
                                                      CS.IsLatestValueUpdate,
                                                      CS.IsAnyInvestigationComplete,
                                                      CS.IsJAWDALevel,
                                                      CS.IncidentPendingReminder,
                                                      CS.ReoccurrenceDays,
                                                      CretedByName=CB.UserName,
                                                      ModifiedByName=MB.UserName
                                                  }).ToListAsync();

                // Search Data Access
                //var incidentSearchDataAccess = await (from IN in _context.IncidentSearchDataAccess
                //                                      join UM in _context.UserMaster on IN.UserId equals UM.UserId into UMgroup
                //                                      from UM in UMgroup.DefaultIfEmpty()
                //                                      join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                //                                      join Desig in _context.DesignationMaster on IN.DesignationId equals Desig.DesignationId into Dgroup
                //                                      from Desig in Dgroup.DefaultIfEmpty()
                //                                      join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                //                                      from MB in MBgroup.DefaultIfEmpty()
                //                                      where CB.IsDelete == false && CB.ActiveStatus == "Active" && IN.IsDelete == false
                //                                      select new { 
                //                                        IN.IncidentSearchDataId,
                //                                        IN.UserAccessType,
                //                                        IN.DesignationId,
                //                                        IN.UserId,
                //                                        IN.ListingRights,
                //                                        IN.DetailRights,
                //                                        IN.IsDelete,
                //                                        Desig.DesignationName,
                //                                        UM.UserName,
                //                                          CretedByName = CB.UserName,
                //                                          ModifiedByName = MB.UserName
                //                                      }).ToListAsync();

                var incidentSearchDataAccess = await (from IN in _context.IncidentSearchDataAccess
                                                      join UM in _context.UserMaster on IN.UserId equals UM.UserId into UMgroup
                                                      from UM in UMgroup.DefaultIfEmpty()
                                                      join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                                      join Desig in _context.DesignationMaster on IN.DesignationId equals Desig.DesignationId into Dgroup
                                                      from Desig in Dgroup.DefaultIfEmpty()
                                                      join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                                      from MB in MBgroup.DefaultIfEmpty()
                                                      where CB.IsDelete == false && CB.ActiveStatus == "Active" && IN.IsDelete == false
                                                      select new
                                                      {
                                                          IN.IncidentSearchDataId,
                                                          IN.UserAccessType,
                                                          IN.DesignationId,
                                                          IN.UserId,
                                                          ListingRights = IN.ListingRights, // Keep as string for now
                                                          DetailRights = IN.DetailRights,   // Keep as string for now
                                                          IN.IsDelete,
                                                          Desig.DesignationName,
                                                          UM.UserName,
                                                          CretedByName = CB.UserName,
                                                          ModifiedByName = MB.UserName
                                                      }).ToListAsync();

                // Separate the "Staff" record
                var staffRecord = incidentSearchDataAccess
                    .FirstOrDefault(x => x.UserAccessType == "Staff");

                // Parse ListingRights and DetailRights into arrays only for the "Staff" record
                var parsedStaffRecord = staffRecord != null
     ? new
     {
         staffRecord.IncidentSearchDataId,
         staffRecord.UserAccessType,
         ListingRights = !string.IsNullOrEmpty(staffRecord.ListingRights)
             ? staffRecord.ListingRights.Split(',').Select(int.Parse).ToArray()
             : Array.Empty<int>(), // Default to an empty array if null or empty
         DetailRights = !string.IsNullOrEmpty(staffRecord.DetailRights)
             ? staffRecord.DetailRights.Split(',').Select(int.Parse).ToArray()
             : Array.Empty<int>(), // Default to an empty array if null or empty
         staffRecord.IsDelete
     }
     : null;


                // Keep other records as-is with ListingRights and DetailRights as boolean
                var otherRecords = incidentSearchDataAccess
                    //.Where(x => x.UserAccessType != "Staff")
                    .Select(x => new
                    {
                        x.IncidentSearchDataId,
                        x.UserAccessType,
                        x.DesignationId,
                        x.UserId,
                        x.ListingRights,
                        x.DetailRights,
                        x.IsDelete,
                        x.DesignationName,
                        x.UserName,
                        x.CretedByName,
                        x.ModifiedByName
                    })
                    .ToList();

                // Final object with separated "Staff" record
                var searchdataaccessresult = new
                {
                    Staff = parsedStaffRecord,
                    IncidentSearchDataAccess = otherRecords
                };


                // Incident Closure TAT

                var incidentClosureTAT = await (from IN in _context.IncidentClosureTAT
                                                       join M in _context.Menu on IN.MenuId equals M.MenuId
                                                       join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                                       join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                                       from MB in MBgroup.DefaultIfEmpty()
                                                       where CB.IsDelete == false && CB.ActiveStatus == "Active" && IN.IsDelete == false
                                                       select new
                                                       {
                                                           IN.IncidentClosureTATId,
                                                           IN.SLAPriority,
                                                           IN.MenuId,
                                                           M.MenuName,
                                                           IN.ClosureTATDays,
                                                           IN.TATCalculationType,
                                                           IN.WorkingDaysList,
                                                           IN.IsDelete,
                                                           CreatedByName = CB.UserName,
                                                           ModifiedByName = MB.UserName
                                                       })
                                      .GroupBy(x => x.SLAPriority)
                                      .Select(g => new
                                      {
                                          SLAPriority = g.Key,
                                          IncidentClosureTATDetails = g.ToList()
                                      })
                                      .ToListAsync();

                // Report Customization
                
                var reportCustomize = await (from D in _context.CommonListOfValues
                                                where D.IsDelete == false && D.ListGroupKey == "ReportCustomize"
                                             select new
                                                {
                                                    D.ListOfValueId,
                                                 D.ListGroupKey,
                                                 D.ListOfValue,
                                                    D.OrderSequence,
                                                    D.IsEnabled
                                                }).ToListAsync();



                // Construct the final JSON response
                var response = new
                {
                    DateFormat = dateformatList,
                    ResetNumbering= ResetNumberingList,
                    Facilitylist= facilityList,
                    CommonSetupSubMaster=commonSetupSubMaster,
                    IncidentSearchDataAccess= searchdataaccessresult,
                    IncidentClosureTAT= incidentClosureTAT,
                    ReportCustomize = reportCustomize
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }


        #region Reference Number
        public async Task<PaginatedResponse<IM_IncidentReferenceNo>> GetAllIncidentReferenceNumber(IncidentRefNoParams incidentSubMasterParams)
        {
            try
            {
                var query = _context.IncidentReferenceNo.AsQueryable();

                var filters = new List<Expression<Func<IM_IncidentReferenceNo, bool>>>
                {
                    c => c.IsDelete == false //&& c.FacilityId==incidentSubMasterParams.HeaderFacility
                };
                if (!string.IsNullOrEmpty(incidentSubMasterParams.FacilityIds))
                {
                    var facilityIds = incidentSubMasterParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == incidentSubMasterParams.HeaderFacility);
                }
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from CA in query
                                  join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  && CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  orderby CA.ModifiedDate descending
                                  select new IM_IncidentReferenceNo
                                  {
                                      IncidentReferenceId=CA.IncidentReferenceId,
                                      IncidentReferenceNo=CA.IncidentReferenceNo,
                                      DateFormat=CA.DateFormat,
                                      NumberReset=CA.NumberReset,
                                      LastResetDate=CA.LastResetDate,
                                      OpinionPrefix=CA.OpinionPrefix,
                                      OpinionLastNumber=CA.OpinionLastNumber,
                                      NumberSequence=CA.NumberSequence,
                                      FacilityId = CA.FacilityId,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = CA.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = CA.ModifiedDate,
                                      IsDelete = CA.IsDelete
                                  };


                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IM_IncidentReferenceNo>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IM_IncidentReferenceNo>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentSubMasterParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((incidentSubMasterParams.PageIndex - 1) * incidentSubMasterParams.PageSize)
                    .Take(incidentSubMasterParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<IM_IncidentReferenceNo>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
                //  return facilities;
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(incidentSubMasterParams.ModuleId, incidentSubMasterParams.MenuId, "GetAllReferenceNumber", ex.Message, ex.StackTrace, incidentSubMasterParams.LoginUserId);
                throw;
            }
        }
        public async Task<object> GetIncidentReferenceNumberById(int IncidentReferenceId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {

                var IncidentReference = await (from CA in _context.IncidentReferenceNo
                                              join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                              join C in _context.Company on F.CompanyId equals C.CompanyId
                                              join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                              join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                              from MB in MBgroup.DefaultIfEmpty()

                                              where CA.IncidentReferenceId == IncidentReferenceId && CA.IsDelete == false && F.FacilityId == CA.FacilityId && F.IsDelete == false && F.IsActive == true
                                              select new
                                              {
                                                  CA.IncidentReferenceId,
                                                  CA.IncidentReferenceNo,
                                                  CA.FacilityId,
                                                  Facility = C.CompanyName + " - " + F.FacilityName,
                                                  CA.DateFormat,
                                                  CA.NumberReset,
                                                  CA.LastResetDate,
                                                  CA.NumberSequence,
                                                  CA.OpinionPrefix,
                                                  CA.OpinionLastNumber,
                                                  CreatedByName = CB.UserName,
                                                  CA.CreatedDate,
                                                  ModifiedByName = MB.UserName,
                                                  CA.ModifiedDate,
                                                  CA.IsDelete,
                                              }).FirstOrDefaultAsync();


                return IncidentReference;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetIncidentReferenceNumberById", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<IM_IncidentReferenceNo>> CreateIncidentReferenceNumber(IM_IncidentReferenceNo incidentReferenceNo)
        {
            try
            {
                if (string.IsNullOrEmpty(incidentReferenceNo.FacilityIds))
                {
                    throw new Exception("null");
                }

                var facilityIds = incidentReferenceNo.FacilityIds.Split(',')
                                   .Select(id => id.Trim())
                                   .Where(id => long.TryParse(id, out _))
                                   .Select(long.Parse)
                                   .ToList();

                if (!facilityIds.Any())
                {
                    throw new Exception("FacilityInvalid");
                }


                var IncidentRefNoList = new List<IM_IncidentReferenceNo>();

                foreach (var facilityId in facilityIds)
                {
                    // Check if the record already exists for the given facility
                    var existingRecord = await _context.IncidentReferenceNo
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == facilityId
                                    && x.IncidentReferenceNo == incidentReferenceNo.IncidentReferenceNo)
                        .FirstOrDefaultAsync();

                    if (existingRecord != null)
                    {
                        // Skip adding if record exists
                        continue;
                    }

                    var newIncidentRefno = new IM_IncidentReferenceNo
                    {

                        IncidentReferenceNo = incidentReferenceNo.IncidentReferenceNo,
                        DateFormat=incidentReferenceNo.DateFormat,
                        NumberReset=incidentReferenceNo.NumberReset,
                        LastResetDate=DateTime.Now,
                        NumberSequence=0,
                        OpinionPrefix="op",
                        OpinionLastNumber=0,
                        FacilityId = facilityId,
                        CreatedDate = DateTime.Now,
                        CreatedBy = incidentReferenceNo.LoginUserId,
                        ModifiedDate = DateTime.Now,
                        ModifiedBy = incidentReferenceNo.LoginUserId,
                        IsDelete = false
                    };

                    IncidentRefNoList.Add(newIncidentRefno);
                }

                // Add new records to the context
                if (IncidentRefNoList.Any())
                {
                    _context.IncidentReferenceNo.AddRange(IncidentRefNoList);
                    await _context.SaveChangesAsync();
                }

                return IncidentRefNoList;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(incidentReferenceNo.ModuleId, incidentReferenceNo.MenuId, "CreateIncidentReferenceNo - Repository", ex.Message, ex.StackTrace, incidentReferenceNo.LoginUserId);
                throw;
            }

        }
        public async Task<IM_IncidentReferenceNo> UpdateIncidentReferenceNumber(IM_IncidentReferenceNo incidentReferenceNo)
        {
            var existing = await _context.IncidentReferenceNo.FindAsync(incidentReferenceNo.IncidentReferenceId);

            if (existing == null)
            {
                return null;
            }

            var existingRecord = await _context.IncidentReferenceNo
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == incidentReferenceNo.FacilityId
                                    && x.IncidentReferenceNo == incidentReferenceNo.IncidentReferenceNo && x.IncidentReferenceId != incidentReferenceNo.IncidentReferenceId)
                        .FirstOrDefaultAsync();

            if (existingRecord != null)
            {
                // if record exists
                throw new Exception("Exist");
            }

            var olddata = existing.Clone();  //Cloning original for comparison

            _context.Entry(existing).CurrentValues.SetValues(incidentReferenceNo);

            // Set metadata for tracking
            existing.IsDelete = existing.IsDelete;
            existing.CreatedDate = olddata.CreatedDate;
            existing.CreatedBy = olddata.CreatedBy;
            existing.ModifiedBy = incidentReferenceNo.LoginUserId;
            existing.ModifiedDate = DateTime.Now;
            existing.LastResetDate = olddata.LastResetDate;
            existing.NumberSequence = olddata.NumberSequence;
            existing.OpinionPrefix = olddata.OpinionPrefix;
            existing.OpinionLastNumber = olddata.OpinionLastNumber;

            try
            {
                await _context.SaveChangesAsync();
                return existing;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(incidentReferenceNo.ModuleId, incidentReferenceNo.MenuId, "UpdateIncidentReferenceNo - Repository", ex.Message, ex.StackTrace, incidentReferenceNo.LoginUserId);
                throw;
            }
        }
        public async Task<IM_IncidentReferenceNo> DeleteIncidentReferenceNumber(int IncidentReferenceId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.IncidentReferenceNo
                .FirstOrDefaultAsync(u => u.IncidentReferenceId == IncidentReferenceId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteIncidentReferenceNo - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        #endregion

        #region Incident Type
        public async Task<PaginatedResponse<IncidentType>> GetAllIncidentType(IncidentTypeParams incidentTypeParams)
        {
            try
            {
                var query = _context.IncidentType.AsQueryable();

                var filters = new List<Expression<Func<IncidentType, bool>>>
                {
                    c => c.IsDelete == false //&& c.FacilityId==incidentTypeParams.HeaderFacility
                };
                if (!string.IsNullOrEmpty(incidentTypeParams.FacilityIds))
                {
                    var facilityIds = incidentTypeParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == incidentTypeParams.HeaderFacility);
                }
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from IN in query
                                  join F in _context.Facility on IN.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  && CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  orderby IN.ModifiedDate descending
                                  select new IncidentType
                                  {
                                      IncidentTypeId = IN.IncidentTypeId,
                                      IncidentTypeName = IN.IncidentTypeName,
                                      TypeDefinition=IN.TypeDefinition,
                                      FacilityId = IN.FacilityId,
                                      NotifyStaffId=IN.NotifyStaffId,
                                      OrderSequence=IN.OrderSequence,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = IN.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = IN.ModifiedDate,
                                      IsDelete = IN.IsDelete,
                                      IsSentinel=IN.IsSentinel,
                                  };

                var resultList = await resultQuery.ToListAsync();

                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentType>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentType>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentTypeParams.PageSize);

                // Fetch the paginated records
                List<IncidentType> paginatedRecords;
                if (incidentTypeParams.PageIndex == -1)
                {
                    // Fetch all records in one page
                    paginatedRecords = await resultQuery.ToListAsync();
                }
                else
                {
                    // Apply pagination logic
                    paginatedRecords = await resultQuery
                        .Skip((incidentTypeParams.PageIndex - 1) * incidentTypeParams.PageSize)
                        .Take(incidentTypeParams.PageSize)
                        .ToListAsync();
                }
                var finalPaginatedList = paginatedRecords.Select(item =>
                {
                    var notifyStaffIds = item.NotifyStaffId?.Split(',') ?? new string[0];
                    var notifyStaffNames = _context.UserMaster
                        .Where(user => notifyStaffIds.Contains(user.UserId.ToString())&&user.IsDelete==false&&user.ActiveStatus=="Active")
                        .Select(user => user.UserName)
                        .ToList();

                    return new IncidentType
                    {
                        IncidentTypeId = item.IncidentTypeId,
                        IncidentTypeName = item.IncidentTypeName,
                        TypeDefinition = item.TypeDefinition,
                        FacilityId = item.FacilityId,
                        NotifyStaffId = item.NotifyStaffId,
                        NotifyStaffs = notifyStaffNames.Any() ? string.Join(",", notifyStaffNames) : "Not applicable",
                        OrderSequence = item.OrderSequence,
                        Facility = item.Facility,
                        CreatedByName = item.CreatedByName,
                        CreatedDate = item.CreatedDate,
                        ModifiedByName = item.ModifiedByName,
                        ModifiedDate = item.ModifiedDate,
                        IsDelete = item.IsDelete,
                        IsSentinel = item.IsSentinel
                    };
                }).ToList();

                return new PaginatedResponse<IncidentType>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = finalPaginatedList
                };
                //  return facilities;
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(incidentTypeParams.ModuleId, incidentTypeParams.MenuId, "GetAllIncidentTypeParams", ex.Message, ex.StackTrace, incidentTypeParams.LoginUserId);
                throw;
            }
        }
        public async Task<object> GetIncidentTypeById(int IncidentTypeId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {

                var incidentType = await (from IN in _context.IncidentType
                                               join F in _context.Facility on IN.FacilityId equals F.FacilityId
                                               join C in _context.Company on F.CompanyId equals C.CompanyId
                                               join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                               join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                               from MB in MBgroup.DefaultIfEmpty()
                                               where IN.IncidentTypeId == IncidentTypeId && IN.IsDelete == false 
                                               && F.FacilityId == IN.FacilityId && F.IsDelete == false && F.IsActive == true
                                               select new 
                                               {
                                                   IN.IncidentTypeId,
                                                   IN.IncidentTypeName,
                                                   IN.FacilityId,
                                                   IN.TypeDefinition,
                                                   IN.NotifyStaffId,
                                                   IN.OrderSequence,
                                                   Facility = C.CompanyName + " - " + F.FacilityName,
                                                   CreatedByName = CB.UserName,
                                                   IN.CreatedDate,
                                                   ModifiedByName = MB.UserName,
                                                   IN.ModifiedDate,
                                                   IN.IsDelete,
                                                   IN.IsSentinel
                                               }).FirstOrDefaultAsync();
                if (incidentType == null)
                {
                    return null;
                }


                // Handling NotifyStaffId to create sub-array
                List<NotifyStaff> notifyStaffList = new List<NotifyStaff>();

                if (!string.IsNullOrEmpty(incidentType.NotifyStaffId))
                {
                    // Split the NotifyStaffId (comma-separated values) into a list of User IDs
                    var userIds = incidentType.NotifyStaffId.Split(',')
                                     .Where(id => long.TryParse(id, out _))
                                     .Select(long.Parse)
                                     .ToList();

                    // Fetch user details for the given User IDs
                    notifyStaffList = await (from UM in _context.UserMaster
                                             join F in _context.Facility on UM.DefaultFacilityId equals F.FacilityId
                                             join C in _context.Company on F.CompanyId equals C.CompanyId
                                             join D in _context.DepartmentMaster on UM.DepartmentId equals D.DepartmentId into DeptGroup
                                             from D in DeptGroup.DefaultIfEmpty()
                                             join Des in _context.DesignationMaster on UM.DesignationId equals Des.DesignationId into DesigGroup
                                             from Des in DesigGroup.DefaultIfEmpty()
                                             where userIds.Contains(UM.UserId) && UM.IsDelete == false && UM.ActiveStatus=="Active"
                                             select new NotifyStaff
                                             {
                                                 UserId = UM.UserId,
                                                 UserName = UM.UserName,
                                                 StaffFacility = C.CompanyName + " - " + F.FacilityName,
                                                 DepartmentId = D.DepartmentId,
                                                 DepartmentName = D.DepartmentName,
                                                 DesignationId = Des.DesignationId,
                                                 DesignationName = Des.DesignationName
                                                 

                                             }).ToListAsync();
                }

                // Return the result including NotifyStaff list
                var result = new
                {
                    incidentType.IncidentTypeId,
                    incidentType.IncidentTypeName,
                    incidentType.FacilityId,
                    incidentType.Facility,
                    incidentType.TypeDefinition,
                    incidentType.OrderSequence,
                    incidentType.CreatedByName,
                    incidentType.CreatedDate,
                    incidentType.ModifiedByName,
                    incidentType.ModifiedDate,
                    incidentType.IsDelete,
                    incidentType.IsSentinel,
                    NotifyStaff = notifyStaffList // Sub-array
                };

                return result;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetIncidentTypeById", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<IncidentType>> CreateIncidentType(IncidentType incidentType)
        {
            try
            {
                if (string.IsNullOrEmpty(incidentType.FacilityIds))
                {
                    throw new Exception("null");
                }

                var facilityIds = incidentType.FacilityIds.Split(',')
                                   .Select(id => id.Trim())
                                   .Where(id => long.TryParse(id, out _))
                                   .Select(long.Parse)
                                   .ToList();

                if (!facilityIds.Any())
                {
                    throw new Exception("FacilityInvalid");
                }


                var IncidentTypeList = new List<IncidentType>();

                foreach (var facilityId in facilityIds)
                {
                    // Check if the record already exists for the given facility
                    var existingRecord = await _context.IncidentType
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == facilityId
                                    && x.IncidentTypeName == incidentType.IncidentTypeName)
                        .FirstOrDefaultAsync();

                    if (existingRecord != null)
                    {
                        // Skip adding if record exists
                        continue;
                    }
                    var maxOrderSequence = await _context.IncidentType
                                         .Where(x => x.IsDelete == false 
                                         && x.FacilityId== facilityId
                                         )
                                         .MaxAsync(x => (int?)x.OrderSequence) ?? 0;

                    var newIncidentType = new IncidentType
                    {

                        IncidentTypeId = incidentType.IncidentTypeId,
                        IncidentTypeName = incidentType.IncidentTypeName,
                        TypeDefinition=incidentType.TypeDefinition,
                        NotifyStaffId=incidentType.NotifyStaffId,
                        OrderSequence=maxOrderSequence+1,
                        FacilityId = facilityId,
                        CreatedDate = DateTime.Now,
                        CreatedBy = incidentType.LoginUserId,
                        ModifiedDate = DateTime.Now,
                        ModifiedBy = incidentType.LoginUserId,
                        IsDelete = false,
                        IsSentinel=incidentType.IsSentinel
                    };

                    IncidentTypeList.Add(newIncidentType);
                }

                // Add new records to the context
                if (IncidentTypeList.Any())
                {
                    _context.IncidentType.AddRange(IncidentTypeList);
                    await _context.SaveChangesAsync();
                }

                return IncidentTypeList;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(incidentType.ModuleId, incidentType.MenuId, "CreateIncidentType - Repository", ex.Message, ex.StackTrace, incidentType.LoginUserId);
                throw;
            }

        }
        public async Task<IncidentType> UpdateIncidentType(IncidentType incidentType)
        {
            var existing = await _context.IncidentType.FindAsync(incidentType.IncidentTypeId);

            if (existing == null)
            {
                return null;
            }
            //var duplicateINT = await _context.IncidentType.FindAsync(incidentType.IncidentTypeName);
            //if (duplicateINT.FacilityId==incidentType.FacilityId && duplicateINT.IncidentTypeId != incidentType.IncidentTypeId && duplicateINT.IsDelete == false && duplicateINT.IncidentTypeName == incidentType.IncidentTypeName)
            //{
            //    throw new Exception("Exist");
            //}

            var existingRecord = await _context.IncidentType
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == incidentType.FacilityId
                                    && x.IncidentTypeName == incidentType.IncidentTypeName 
                                    && x.IncidentTypeId != incidentType.IncidentTypeId)
                        .FirstOrDefaultAsync();

            if (existingRecord != null)
            {
                // if record exists
                throw new Exception("Exist");
            }

            var oldcadata = existing.Clone();  //Cloning original for comparison

            _context.Entry(existing).CurrentValues.SetValues(incidentType);

            // Set metadata for tracking
            existing.OrderSequence = oldcadata.OrderSequence;
            existing.IsDelete = oldcadata.IsDelete;
            existing.CreatedDate = oldcadata.CreatedDate;
            existing.CreatedBy = oldcadata.CreatedBy;
            existing.ModifiedBy = incidentType.LoginUserId;
            existing.ModifiedDate = DateTime.Now;
            try
            {
                await _context.SaveChangesAsync();
                return existing;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(incidentType.ModuleId, incidentType.MenuId, "UpdateIncidentType - Repository", ex.Message, ex.StackTrace, incidentType.LoginUserId);
                throw;
            }
        }
        public async Task<IncidentType> DeleteIncidentType(int IncidentTypeId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.IncidentType
                .FirstOrDefaultAsync(u => u.IncidentTypeId == IncidentTypeId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteIncidentType - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<IncidentType>> ReorderIncidentType(List<IncidentType> incidentTypes)
        {
            try
            {
                foreach (var incidentType in incidentTypes)
                {
                    var existing = await _context.IncidentType.FindAsync(incidentType.IncidentTypeId);

                    if (existing != null)
                    {

                        existing.OrderSequence = incidentType.OrderSequence;
                        existing.ModifiedBy = incidentType.LoginUserId;
                        existing.ModifiedDate = DateTime.Now;
                    }
                }

                await _context.SaveChangesAsync();
                return incidentTypes;
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Repository", ex.Message, ex.StackTrace, categoryAffected.LoginUserId);
                throw;
            }
        }
        public async Task<List<object>> DownloadData(IncidentTypeParams incidentTypeParams)
        {
            try
            {
                var query = _context.IncidentType.AsQueryable();

                var filters = new List<Expression<Func<IncidentType, bool>>>
                {
                    c => c.IsDelete == false && c.FacilityId==incidentTypeParams.HeaderFacility
                };
                if (!string.IsNullOrEmpty(incidentTypeParams.FacilityIds))
                {
                    var facilityIds = incidentTypeParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == incidentTypeParams.HeaderFacility);
                }
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from IN in query
                                  join F in _context.Facility on IN.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  && CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  select new IncidentType
                                  {
                                      IncidentTypeId = IN.IncidentTypeId,
                                      IncidentTypeName = IN.IncidentTypeName,
                                      TypeDefinition = IN.TypeDefinition,
                                      FacilityId = IN.FacilityId,
                                      NotifyStaffId = IN.NotifyStaffId,
                                      OrderSequence = IN.OrderSequence,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = IN.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = IN.ModifiedDate,
                                      IsDelete = IN.IsDelete,
                                      IsSentinel = IN.IsSentinel,
                                  };

                var resultList = await resultQuery.ToListAsync();


                // Post-processing to fetch NotifyStaffs
                var finalList = resultList.Select(item =>
                {
                    var notifyStaffIds = item.NotifyStaffId?.Split(',') ?? new string[0];
                    var notifyStaffNames = _context.UserMaster
                        .Where(user => notifyStaffIds.Contains(user.UserId.ToString()))
                        .Select(user => user.UserName)
                        .ToList();

                    return new IncidentType
                    {
                        IncidentTypeId = item.IncidentTypeId,
                        IncidentTypeName = item.IncidentTypeName,
                        TypeDefinition = item.TypeDefinition,
                        FacilityId = item.FacilityId,
                        NotifyStaffId = item.NotifyStaffId,
                        NotifyStaffs = notifyStaffNames.Any() ? string.Join(",", notifyStaffNames) : "Not applicable",
                        OrderSequence = item.OrderSequence,
                        Facility = item.Facility,
                        CreatedByName = item.CreatedByName,
                        CreatedDate = item.CreatedDate,
                        ModifiedByName = item.ModifiedByName,
                        ModifiedDate = item.ModifiedDate,
                        IsDelete = item.IsDelete,
                        IsSentinel = item.IsSentinel
                    };
                }).ToList();

                // Apply serial numbers on the client side
                var processedResults = finalList
                    .Select((item, index) => new
                    {
                        SNo = index + 1, // Serial number starting from 1
                        item.IncidentTypeName,
                        item.TypeDefinition,
                        item.NotifyStaffs
                    })
                    .ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(
                    incidentTypeParams.ModuleId,
                    incidentTypeParams.MenuId,
                    "IncidentTypeDownloadData - Repository",
                    ex.Message,
                    ex.StackTrace,
                    incidentTypeParams.LoginUserId
                );
                throw;
            }
        }
        #endregion

        #region Harm Level
        public async Task<PaginatedResponse<IM_IncidentHarmLevel>> GetAllHarmLevel(HarmLevelParams harmLevelParams)
        {
            try
            {
                var query = _context.IncidentHarmLevel.AsQueryable();

                var filters = new List<Expression<Func<IM_IncidentHarmLevel, bool>>>
                {
                    c => c.IsDelete == false //&& c.FacilityId==harmLevelParams.HeaderFacility
                };
                if (!string.IsNullOrEmpty(harmLevelParams.FacilityIds))
                {
                    var facilityIds = harmLevelParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == harmLevelParams.HeaderFacility);
                }
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from IN in query
                                  join F in _context.Facility on IN.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  && CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  orderby IN.ModifiedDate descending
                                  select new IM_IncidentHarmLevel
                                  {
                                      IncidentHarmLevelId=IN.IncidentHarmLevelId,
                                      IncidentHarmLevel=IN.IncidentHarmLevel,
                                      HarmLevelDefinition=IN.HarmLevelDefinition,
                                      FacilityId = IN.FacilityId,
                                      NotifyStaffId = IN.NotifyStaffId,
                                      OrderSequence = IN.OrderSequence,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = IN.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = IN.ModifiedDate,
                                      IsDelete = IN.IsDelete,
                                      
                                  };

                var totalRecords = await resultQuery.CountAsync();



                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IM_IncidentHarmLevel>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IM_IncidentHarmLevel>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)harmLevelParams.PageSize);

                // Fetch the paginated records
                List<IM_IncidentHarmLevel> paginatedRecords;
                if (harmLevelParams.PageIndex == -1)
                {
                    // Fetch all records in one page
                    paginatedRecords = await resultQuery.ToListAsync();
                }
                else
                {
                     paginatedRecords = await resultQuery
                    .Skip((harmLevelParams.PageIndex - 1) * harmLevelParams.PageSize)
                    .Take(harmLevelParams.PageSize)
                    .ToListAsync();
                }

              


                var finalPaginatedList = paginatedRecords.Select(item =>
                {
                    var notifyStaffIds = item.NotifyStaffId?.Split(',') ?? new string[0];
                    var notifyStaffNames = _context.UserMaster
                        .Where(user => notifyStaffIds.Contains(user.UserId.ToString()) && user.IsDelete == false && user.ActiveStatus == "Active")
                        .Select(user => user.UserName)
                        .ToList();

                    return new IM_IncidentHarmLevel
                    {
                        IncidentHarmLevelId = item.IncidentHarmLevelId,
                        IncidentHarmLevel = item.IncidentHarmLevel,
                        HarmLevelDefinition = item.HarmLevelDefinition,
                        FacilityId = item.FacilityId,
                        NotifyStaffId = item.NotifyStaffId,
                        NotifyStaffs = notifyStaffNames.Any() ? string.Join(",", notifyStaffNames) : "Not applicable",
                        OrderSequence = item.OrderSequence,
                        Facility = item.Facility,
                        CreatedByName = item.CreatedByName,
                        CreatedDate = item.CreatedDate,
                        ModifiedByName = item.ModifiedByName,
                        ModifiedDate = item.ModifiedDate,
                        IsDelete = item.IsDelete,
                        
                    };
                }).ToList();

                return new PaginatedResponse<IM_IncidentHarmLevel>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = finalPaginatedList
                };
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(harmLevelParams.ModuleId, harmLevelParams.MenuId, "GetAllHarmLevel", ex.Message, ex.StackTrace, harmLevelParams.LoginUserId);
                throw;
            }
        }
        public async Task<object> GetIncidentHarmLevelById(int IncidentHarmLevelId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {

                var IncidentHarmLevel = await (from IN in _context.IncidentHarmLevel
                                          join F in _context.Facility on IN.FacilityId equals F.FacilityId
                                          join C in _context.Company on F.CompanyId equals C.CompanyId
                                          join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                          join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                          from MB in MBgroup.DefaultIfEmpty()
                                          where IN.IncidentHarmLevelId == IncidentHarmLevelId && IN.IsDelete == false
                                          && F.FacilityId == IN.FacilityId && F.IsDelete == false && F.IsActive == true
                                          select new
                                          {
                                              IN.IncidentHarmLevelId,
                                              IN.IncidentHarmLevel,
                                              IN.FacilityId,
                                              IN.HarmLevelDefinition,
                                              IN.NotifyStaffId,
                                              IN.OrderSequence,
                                              Facility = C.CompanyName + " - " + F.FacilityName,
                                              CreatedByName = CB.UserName,
                                              IN.CreatedDate,
                                              ModifiedByName = MB.UserName,
                                              IN.ModifiedDate,
                                              IN.IsDelete,
                                              
                                          }).FirstOrDefaultAsync();
                if (IncidentHarmLevel == null)
                {
                    return null;
                }


                // Handling NotifyStaffId to create sub-array
                List<HarmLevelNotifyStaff> notifyStaffList = new List<HarmLevelNotifyStaff>();

                if (!string.IsNullOrEmpty(IncidentHarmLevel.NotifyStaffId))
                {
                    // Split the NotifyStaffId (comma-separated values) into a list of User IDs
                    var userIds = IncidentHarmLevel.NotifyStaffId.Split(',')
                                     .Where(id => long.TryParse(id, out _))
                                     .Select(long.Parse)
                                     .ToList();

                    // Fetch user details for the given User IDs
                    notifyStaffList = await (from UM in _context.UserMaster
                                             join F in _context.Facility on UM.DefaultFacilityId equals F.FacilityId
                                             join C in _context.Company on F.CompanyId equals C.CompanyId
                                             join D in _context.DepartmentMaster on UM.DepartmentId equals D.DepartmentId into DeptGroup
                                             from D in DeptGroup.DefaultIfEmpty()
                                             join Des in _context.DesignationMaster on UM.DesignationId equals Des.DesignationId into DesigGroup
                                             from Des in DesigGroup.DefaultIfEmpty()
                                             where userIds.Contains(UM.UserId) && UM.IsDelete == false && UM.ActiveStatus == "Active"
                                             select new HarmLevelNotifyStaff
                                             {
                                                 UserId = UM.UserId,
                                                 UserName = UM.UserName,
                                                 StaffFacility = C.CompanyName + " - " + F.FacilityName,
                                                 DepartmentId = D.DepartmentId,
                                                 DepartmentName = D.DepartmentName,
                                                 DesignationId = Des.DesignationId,
                                                 DesignationName = Des.DesignationName
                                             }).ToListAsync();
                }

                // Return the result including NotifyStaff list
                var result = new
                {
                    IncidentHarmLevel.IncidentHarmLevelId,
                    IncidentHarmLevel.IncidentHarmLevel,
                    IncidentHarmLevel.FacilityId,
                    IncidentHarmLevel.Facility,
                    IncidentHarmLevel.HarmLevelDefinition,
                    IncidentHarmLevel.OrderSequence,
                    IncidentHarmLevel.CreatedByName,
                    IncidentHarmLevel.CreatedDate,
                    IncidentHarmLevel.ModifiedByName,
                    IncidentHarmLevel.ModifiedDate,
                    IncidentHarmLevel.IsDelete,
                    NotifyStaff = notifyStaffList // Sub-array
                };

                return result;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetIncidentHarmLevelById", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<IM_IncidentHarmLevel>> CreateIncidentHarmLevel(IM_IncidentHarmLevel incidentHarmLevel)
        {
            try
            {
                if (string.IsNullOrEmpty(incidentHarmLevel.FacilityIds))
                {
                    throw new Exception("null");
                }

                var facilityIds = incidentHarmLevel.FacilityIds.Split(',')
                                   .Select(id => id.Trim())
                                   .Where(id => long.TryParse(id, out _))
                                   .Select(long.Parse)
                                   .ToList();

                if (!facilityIds.Any())
                {
                    throw new Exception("FacilityInvalid");
                }


                var IncidentList = new List<IM_IncidentHarmLevel>();

                foreach (var facilityId in facilityIds)
                {
                    // Check if the record already exists for the given facility
                    var existingRecord = await _context.IncidentHarmLevel
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == facilityId
                                    && x.IncidentHarmLevel == incidentHarmLevel.IncidentHarmLevel)
                        .FirstOrDefaultAsync();

                    if (existingRecord != null)
                    {
                        // Skip adding if record exists
                        continue;
                    }
                    var maxOrderSequence = await _context.IncidentHarmLevel
                                         .Where(x => x.IsDelete == false
                                         && x.FacilityId == facilityId
                                         )
                                         .MaxAsync(x => (int?)x.OrderSequence) ?? 0;

                    var newIncidentharmlevel = new IM_IncidentHarmLevel
                    {

                        IncidentHarmLevelId = incidentHarmLevel.IncidentHarmLevelId,
                        IncidentHarmLevel= incidentHarmLevel.IncidentHarmLevel,
                        HarmLevelDefinition= incidentHarmLevel.HarmLevelDefinition,
                        OrderSequence = maxOrderSequence + 1,
                        NotifyStaffId= incidentHarmLevel.NotifyStaffId,
                        FacilityId = facilityId,
                        CreatedDate = DateTime.Now,
                        CreatedBy = incidentHarmLevel.LoginUserId,
                        ModifiedDate = DateTime.Now,
                        ModifiedBy = incidentHarmLevel.LoginUserId,
                        IsDelete = false
                    };

                    IncidentList.Add(newIncidentharmlevel);
                }

                // Add new records to the context
                if (IncidentList.Any())
                {
                    _context.IncidentHarmLevel.AddRange(IncidentList);
                    await _context.SaveChangesAsync();
                }

                return IncidentList;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(incidentHarmLevel.ModuleId, incidentHarmLevel.MenuId, "CreateIncidentHarmLevel - Repository", ex.Message, ex.StackTrace, incidentHarmLevel.LoginUserId);
                throw;
            }

        }
        public async Task<IM_IncidentHarmLevel> UpdateIncidentHarmLevel(IM_IncidentHarmLevel incidentHarmLevel)
        {
            var existing = await _context.IncidentHarmLevel.FindAsync(incidentHarmLevel.IncidentHarmLevelId);

            if (existing == null)
            {
                return null;
            }
           

            var existingRecord = await _context.IncidentHarmLevel
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == incidentHarmLevel.FacilityId
                                    && x.IncidentHarmLevel == incidentHarmLevel.IncidentHarmLevel
                                    && x.IncidentHarmLevelId != incidentHarmLevel.IncidentHarmLevelId)
                        .FirstOrDefaultAsync();

            if (existingRecord != null)
            {
                // if record exists
                throw new Exception("Exist");
            }

            var oldcadata = existing.Clone();  //Cloning original for comparison

            _context.Entry(existing).CurrentValues.SetValues(incidentHarmLevel);

            // Set metadata for tracking
            existing.OrderSequence = oldcadata.OrderSequence;
            existing.IsDelete = oldcadata.IsDelete;
            existing.CreatedDate = oldcadata.CreatedDate;
            existing.CreatedBy = oldcadata.CreatedBy;
            existing.ModifiedBy = incidentHarmLevel.LoginUserId;
            existing.ModifiedDate = DateTime.Now;
            try
            {
                await _context.SaveChangesAsync();
                return existing;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(incidentHarmLevel.ModuleId, incidentHarmLevel.MenuId, "UpdateIncidentHarmLevel - Repository", ex.Message, ex.StackTrace, incidentHarmLevel.LoginUserId);
                throw;
            }
        }
        public async Task<IM_IncidentHarmLevel> DeleteIncidentHarmLevel(int IncidentHarmLevelId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.IncidentHarmLevel
                .FirstOrDefaultAsync(u => u.IncidentHarmLevelId == IncidentHarmLevelId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteIncidentHarmLevel - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<IM_IncidentHarmLevel>> ReorderIncidentHarmLevel(List<IM_IncidentHarmLevel> incidentHarmLevels)
        {
            try
            {
                foreach (var incidentHarmLevel in incidentHarmLevels)
                {
                    var existing = await _context.IncidentHarmLevel.FindAsync(incidentHarmLevel.IncidentHarmLevelId);

                    if (existing != null)
                    {

                        existing.OrderSequence = incidentHarmLevel.OrderSequence;
                        existing.ModifiedBy = incidentHarmLevel.LoginUserId;
                        existing.ModifiedDate = DateTime.Now;
                    }
                }

                await _context.SaveChangesAsync();
                return incidentHarmLevels;
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Repository", ex.Message, ex.StackTrace, categoryAffected.LoginUserId);
                throw;
            }
        }
        public async Task<List<object>> HarmLevelDownloadData(HarmLevelParams harmLevelParams)
        {
            try
            {
                var query = _context.IncidentHarmLevel.AsQueryable();

                var filters = new List<Expression<Func<IM_IncidentHarmLevel, bool>>>
                {
                    c => c.IsDelete == false //&& c.FacilityId==harmLevelParams.HeaderFacility
                };
                if (!string.IsNullOrEmpty(harmLevelParams.FacilityIds))
                {
                    var facilityIds = harmLevelParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == harmLevelParams.HeaderFacility);
                }
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from IN in query
                                  join F in _context.Facility on IN.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  && CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  select new IM_IncidentHarmLevel
                                  {
                                      IncidentHarmLevelId = IN.IncidentHarmLevelId,
                                      IncidentHarmLevel = IN.IncidentHarmLevel,
                                      HarmLevelDefinition = IN.HarmLevelDefinition,
                                      FacilityId = IN.FacilityId,
                                      NotifyStaffId = IN.NotifyStaffId,
                                      OrderSequence = IN.OrderSequence,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = IN.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = IN.ModifiedDate,
                                      IsDelete = IN.IsDelete,

                                  };

                var resultList = await resultQuery.ToListAsync();


                // Post-processing to fetch NotifyStaffs
                var finalList = resultList.Select(item =>
                {
                    var notifyStaffIds = item.NotifyStaffId?.Split(',') ?? new string[0];
                    var notifyStaffNames = _context.UserMaster
                        .Where(user => notifyStaffIds.Contains(user.UserId.ToString()))
                        .Select(user => user.UserName)
                        .ToList();

                    return new IM_IncidentHarmLevel
                    {
                        IncidentHarmLevelId = item.IncidentHarmLevelId,
                        IncidentHarmLevel = item.IncidentHarmLevel,
                        HarmLevelDefinition = item.HarmLevelDefinition,
                        FacilityId = item.FacilityId,
                        NotifyStaffId = item.NotifyStaffId,
                        NotifyStaffs = notifyStaffNames.Any() ? string.Join(",", notifyStaffNames) : "Not applicable",
                        OrderSequence = item.OrderSequence,
                        Facility = item.Facility,
                        CreatedByName = item.CreatedByName,
                        CreatedDate = item.CreatedDate,
                        ModifiedByName = item.ModifiedByName,
                        ModifiedDate = item.ModifiedDate,
                        IsDelete = item.IsDelete,

                    };
                }).ToList();

                // Apply serial numbers on the client side
                var processedResults = finalList
                    .Select((item, index) => new
                    {
                        SNo = index + 1, // Serial number starting from 1
                        item.IncidentHarmLevel,
                        item.HarmLevelDefinition,
                        item.NotifyStaffs
                    })
                    .ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(
                    harmLevelParams.ModuleId,
                    harmLevelParams.MenuId,
                    "IncidentHarmLevelDownloadData - Repository",
                    ex.Message,
                    ex.StackTrace,
                    harmLevelParams.LoginUserId
                );
                throw;
            }
        }
        #endregion

        #region Medication Harm Level
        public async Task<PaginatedResponse<IM_IncidentMedicationHarmLevel>> GetAllMedicationHarmLevel(MedicationHarmLevelParams harmLevelParams)
        {
            try
            {
                var query = _context.IncidentMedicationHarmLevel.AsQueryable();

                var filters = new List<Expression<Func<IM_IncidentMedicationHarmLevel, bool>>>
                {
                    c => c.IsDelete == false //&& c.FacilityId==harmLevelParams.HeaderFacility
                };
                if (!string.IsNullOrEmpty(harmLevelParams.FacilityIds))
                {
                    var facilityIds = harmLevelParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == harmLevelParams.HeaderFacility);
                }
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }
                

                var resultQuery = from IN in query
                                  join F in _context.Facility on IN.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  && CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  orderby IN.ModifiedDate descending
                                  select new IM_IncidentMedicationHarmLevel
                                  {
                                      IncidentMedicationHarmId = IN.IncidentMedicationHarmId,
                                      IncidentMedicationHarmLevel = IN.IncidentMedicationHarmLevel,
                                      MedicationHarmDefinition=IN.MedicationHarmDefinition,
                                      FacilityId = IN.FacilityId,
                                      OrderSequence = IN.OrderSequence,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = IN.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = IN.ModifiedDate,
                                      IsDelete = IN.IsDelete,

                                  };

                var totalRecords = await resultQuery.CountAsync();



                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IM_IncidentMedicationHarmLevel>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IM_IncidentMedicationHarmLevel>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)harmLevelParams.PageSize);

                // Fetch the paginated records
                List<IM_IncidentMedicationHarmLevel> paginatedRecords;
                if (harmLevelParams.PageIndex == -1)
                {
                    // Fetch all records in one page
                    paginatedRecords = await resultQuery.ToListAsync();
                }
                else
                {
                     paginatedRecords = await resultQuery
                    .Skip((harmLevelParams.PageIndex - 1) * harmLevelParams.PageSize)
                    .Take(harmLevelParams.PageSize)
                    .ToListAsync();
                }
                return new PaginatedResponse<IM_IncidentMedicationHarmLevel>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(harmLevelParams.ModuleId, harmLevelParams.MenuId, "GetAllMedicationHarmLevel", ex.Message, ex.StackTrace, harmLevelParams.LoginUserId);
                throw;
            }
        }
        public async Task<object> GetIncidentMedicationHarmLevelById(int IncidentMedicationHarmId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {

                var IncidentMedicationHarmLevel = await (from IN in _context.IncidentMedicationHarmLevel
                                               join F in _context.Facility on IN.FacilityId equals F.FacilityId
                                               join C in _context.Company on F.CompanyId equals C.CompanyId
                                               join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                               join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                               from MB in MBgroup.DefaultIfEmpty()
                                               where IN.IncidentMedicationHarmId == IncidentMedicationHarmId && IN.IsDelete == false
                                               && F.FacilityId == IN.FacilityId && F.IsDelete == false && F.IsActive == true
                                               select new
                                               {
                                                   IN.IncidentMedicationHarmId,
                                                   IN.IncidentMedicationHarmLevel,
                                                   IN.MedicationHarmDefinition,
                                                   IN.FacilityId,
                                                   IN.OrderSequence,
                                                   Facility = C.CompanyName + " - " + F.FacilityName,
                                                   CreatedByName = CB.UserName,
                                                   IN.CreatedDate,
                                                   ModifiedByName = MB.UserName,
                                                   IN.ModifiedDate,
                                                   IN.IsDelete,

                                               }).FirstOrDefaultAsync();

                if (IncidentMedicationHarmLevel == null)
                {
                    return null;
                }

                return IncidentMedicationHarmLevel;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetIncidentMedicationHarmLevelById", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<List<IM_IncidentMedicationHarmLevel>> CreateIncidentMedicationHarmLevel(IM_IncidentMedicationHarmLevel incidentMedicationHarmLevel)
        {
            try
            {
                if (string.IsNullOrEmpty(incidentMedicationHarmLevel.FacilityIds))
                {
                    throw new Exception("null");
                }

                var facilityIds = incidentMedicationHarmLevel.FacilityIds.Split(',')
                                   .Select(id => id.Trim())
                                   .Where(id => long.TryParse(id, out _))
                                   .Select(long.Parse)
                                   .ToList();

                if (!facilityIds.Any())
                {
                    throw new Exception("FacilityInvalid");
                }


                var IncidentList = new List<IM_IncidentMedicationHarmLevel>();

                foreach (var facilityId in facilityIds)
                {
                    // Check if the record already exists for the given facility
                    var existingRecord = await _context.IncidentMedicationHarmLevel
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == facilityId
                                    && x.IncidentMedicationHarmLevel == incidentMedicationHarmLevel.IncidentMedicationHarmLevel)
                        .FirstOrDefaultAsync();

                    if (existingRecord != null)
                    {
                        // Skip adding if record exists
                        continue;
                    }
                    var maxOrderSequence = await _context.IncidentMedicationHarmLevel
                                         .Where(x => x.IsDelete == false
                                         && x.FacilityId == facilityId
                                         )
                                         .MaxAsync(x => (int?)x.OrderSequence) ?? 0;

                    var newIncidentharmlevel = new IM_IncidentMedicationHarmLevel
                    {

                        IncidentMedicationHarmId = incidentMedicationHarmLevel.IncidentMedicationHarmId,
                        IncidentMedicationHarmLevel = incidentMedicationHarmLevel.IncidentMedicationHarmLevel,
                        MedicationHarmDefinition = incidentMedicationHarmLevel.MedicationHarmDefinition,
                        OrderSequence = maxOrderSequence + 1,
                        FacilityId = facilityId,
                        CreatedDate = DateTime.Now,
                        CreatedBy = incidentMedicationHarmLevel.LoginUserId,
                        ModifiedDate = DateTime.Now,
                        ModifiedBy = incidentMedicationHarmLevel.LoginUserId,
                        IsDelete = false
                    };

                    IncidentList.Add(newIncidentharmlevel);
                }

                // Add new records to the context
                if (IncidentList.Any())
                {
                    _context.IncidentMedicationHarmLevel.AddRange(IncidentList);
                    await _context.SaveChangesAsync();
                }

                return IncidentList;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(incidentMedicationHarmLevel.ModuleId, incidentMedicationHarmLevel.MenuId, "CreateIncidentMedicationHarmLevel - Repository", ex.Message, ex.StackTrace, incidentMedicationHarmLevel.LoginUserId);
                throw;
            }

        }
        public async Task<IM_IncidentMedicationHarmLevel> UpdateIncidentMedicationHarmLevel(IM_IncidentMedicationHarmLevel incidentMedicationHarmLevel)
        {
            var existing = await _context.IncidentMedicationHarmLevel.FindAsync(incidentMedicationHarmLevel.IncidentMedicationHarmId);

            if (existing == null)
            {
                return null;
            }
            
            var existingRecord = await _context.IncidentMedicationHarmLevel
                       .Where(x => x.IsDelete == false
                                    && x.IncidentMedicationHarmId != incidentMedicationHarmLevel.IncidentMedicationHarmId
                                   && x.FacilityId == incidentMedicationHarmLevel.FacilityId
                                   && x.IncidentMedicationHarmLevel == incidentMedicationHarmLevel.IncidentMedicationHarmLevel)
                       .FirstOrDefaultAsync();

            if (existingRecord != null)
            {
                // Skip adding if record exists
                throw new Exception("Exist");
            }

            var olddata = existing.Clone();  //Cloning original for comparison

            _context.Entry(existing).CurrentValues.SetValues(incidentMedicationHarmLevel);

            // Set metadata for tracking
            existing.OrderSequence = olddata.OrderSequence;
            existing.IsDelete = olddata.IsDelete;
            existing.CreatedDate = olddata.CreatedDate;
            existing.CreatedBy = olddata.CreatedBy;
            existing.ModifiedBy = incidentMedicationHarmLevel.LoginUserId;
            existing.ModifiedDate = DateTime.Now;
            try
            {
                await _context.SaveChangesAsync();
                return existing;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(incidentMedicationHarmLevel.ModuleId, incidentMedicationHarmLevel.MenuId, "UpdateIncidentMedicationHarmLevel - Repository", ex.Message, ex.StackTrace, incidentMedicationHarmLevel.LoginUserId);
                throw;
            }
        }
        public async Task<IM_IncidentMedicationHarmLevel> DeleteIncidentMedicationHarmLevel(int IncidentMedicationHarmId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.IncidentMedicationHarmLevel
                .FirstOrDefaultAsync(u => u.IncidentMedicationHarmId == IncidentMedicationHarmId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteIncidentMedicationHarmLevel - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<IM_IncidentMedicationHarmLevel>> ReorderIncidentMedicationHarmLevel(List<IM_IncidentMedicationHarmLevel> incidentMedicationHarmLevels)
        {
            try
            {
                foreach (var incidentHarmLevel in incidentMedicationHarmLevels)
                {
                    var existing = await _context.IncidentMedicationHarmLevel.FindAsync(incidentHarmLevel.IncidentMedicationHarmId);

                    if (existing != null)
                    {

                        existing.OrderSequence = incidentHarmLevel.OrderSequence;
                        existing.ModifiedBy = incidentHarmLevel.LoginUserId;
                        existing.ModifiedDate = DateTime.Now;
                    }
                }

                await _context.SaveChangesAsync();
                return incidentMedicationHarmLevels;
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Repository", ex.Message, ex.StackTrace, categoryAffected.LoginUserId);
                throw;
            }
        }
        public async Task<List<object>> MedicationHarmlevelDownloadData(MedicationHarmLevelParams harmLevelParams)
        {
            try
            {
                var query = _context.IncidentMedicationHarmLevel.AsQueryable();

                var filters = new List<Expression<Func<IM_IncidentMedicationHarmLevel, bool>>>
                {
                    c => c.IsDelete == false //&& c.FacilityId==harmLevelParams.HeaderFacility
                };
                if (!string.IsNullOrEmpty(harmLevelParams.FacilityIds))
                {
                    var facilityIds = harmLevelParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == harmLevelParams.HeaderFacility);
                }
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }


                var resultQuery = from IN in query
                                  join F in _context.Facility on IN.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  && CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  select new IM_IncidentMedicationHarmLevel
                                  {
                                      IncidentMedicationHarmId = IN.IncidentMedicationHarmId,
                                      IncidentMedicationHarmLevel = IN.IncidentMedicationHarmLevel,
                                      MedicationHarmDefinition = IN.MedicationHarmDefinition,
                                      FacilityId = IN.FacilityId,
                                      OrderSequence = IN.OrderSequence,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = IN.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = IN.ModifiedDate,
                                      IsDelete = IN.IsDelete,

                                  };



                var resultList = await resultQuery.ToListAsync();


                // Apply serial numbers on the client side
                var processedResults = resultList
                    .Select((item, index) => new
                    {
                        SNo = index + 1, // Serial number starting from 1
                        item.Facility,
                        item.IncidentMedicationHarmLevel,
                        item.MedicationHarmDefinition,
                        
                    })
                    .ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(
                    harmLevelParams.ModuleId,
                    harmLevelParams.MenuId,
                    "IncidentHarmLevelDownloadData - Repository",
                    ex.Message,
                    ex.StackTrace,
                    harmLevelParams.LoginUserId
                );
                throw;
            }
        }
        #endregion

        #region Contributing Main Factor
        public async Task<PaginatedResponse<IM_ContributingFactor>> GetAllContributingMainFactor(MainFactorParams mainFactorParams)
        {
            try
            {
                var query = _context.ContributingFactor.AsQueryable();

                var filters = new List<Expression<Func<IM_ContributingFactor, bool>>>
                {
                    c => c.IsDelete == false //&& c.FacilityId==mainFactorParams.HeaderFacility
                };
                if (!string.IsNullOrEmpty(mainFactorParams.FacilityIds))
                {
                    var facilityIds = mainFactorParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == mainFactorParams.HeaderFacility);
                }
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }
                

                var resultQuery = from CA in query
                                  join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  && CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  orderby CA.ModifiedDate descending
                                  select new IM_ContributingFactor
                                  {
                                     MainFactorId=CA.MainFactorId,
                                     ContributingFactor=CA.ContributingFactor,
                                     ContributingFactorCode=CA.ContributingFactorCode,
                                     OrderSequence=CA.OrderSequence,


                                      FacilityId = CA.FacilityId,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = CA.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = CA.ModifiedDate,
                                      IsDelete = CA.IsDelete
                                  };


                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IM_ContributingFactor>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IM_ContributingFactor>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)mainFactorParams.PageSize);

                List<IM_ContributingFactor> paginatedRecords;
                if (mainFactorParams.PageIndex == -1)
                {
                    // Fetch all records in one page
                    paginatedRecords = await resultQuery.ToListAsync();
                }
                else
                {
                    // Fetch the paginated records
                     paginatedRecords = await resultQuery
                    .Skip((mainFactorParams.PageIndex - 1) * mainFactorParams.PageSize)
                    .Take(mainFactorParams.PageSize)
                    .ToListAsync();
                }
                return new PaginatedResponse<IM_ContributingFactor>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
                //  return facilities;
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(mainFactorParams.ModuleId, mainFactorParams.MenuId, "GetAllContributingMainFactor", ex.Message, ex.StackTrace, mainFactorParams.LoginUserId);
                throw;
            }
        }
        public async Task<PaginatedResponse<IM_ContributingFactor>> GetAllMainFactor(MainFactorParams mainFactorParams)
        {
            try
            {
                var query = _context.ContributingFactor.AsQueryable();

                var filters = new List<Expression<Func<IM_ContributingFactor, bool>>>
                {
                    c => c.IsDelete == false //&& c.FacilityId==mainFactorParams.HeaderFacility
                };
                if (!string.IsNullOrEmpty(mainFactorParams.FacilityIds))
                {
                    var facilityIds = mainFactorParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == mainFactorParams.HeaderFacility);
                }
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }


                var resultQuery = from CA in query
                                  join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  && CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  select new IM_ContributingFactor
                                  {
                                      MainFactorId = CA.MainFactorId,
                                      MainFactor = CA.ContributingFactorCode+" - "+CA.ContributingFactor
                                  };


                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IM_ContributingFactor>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IM_ContributingFactor>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)mainFactorParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((mainFactorParams.PageIndex - 1) * mainFactorParams.PageSize)
                    .Take(mainFactorParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<IM_ContributingFactor>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
                //  return facilities;
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(mainFactorParams.ModuleId, mainFactorParams.MenuId, "GetAllContributingMainFactor", ex.Message, ex.StackTrace, mainFactorParams.LoginUserId);
                throw;
            }
        }
        public async Task<object> GetContributingMainFactorById(int MainFactorId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {

                var Data = await (from CA in _context.ContributingFactor
                                               join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                               join C in _context.Company on F.CompanyId equals C.CompanyId
                                               join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                               join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                               from MB in MBgroup.DefaultIfEmpty()
                                               where CA.MainFactorId == MainFactorId && CA.IsDelete == false 
                                               && F.FacilityId == CA.FacilityId && F.IsDelete == false && F.IsActive == true
                                               select new
                                               {
                                                   CA.MainFactorId,
                                                   CA.ContributingFactor,
                                                   CA.FacilityId,
                                                   CA.ContributingFactorCode,
                                                   CA.OrderSequence,

                                                   Facility = C.CompanyName + " - " + F.FacilityName,
                                                   CreatedByName = CB.UserName,
                                                   CA.CreatedDate,
                                                   ModifiedByName = MB.UserName,
                                                   CA.ModifiedDate,
                                                   CA.IsDelete,
                                               }).FirstOrDefaultAsync();


                return Data;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetContributingMainFactorById", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<IM_ContributingFactor>> CreateContributingMainFactor(IM_ContributingFactor contributingFactor)
        {
            try
            {
                if (string.IsNullOrEmpty(contributingFactor.FacilityIds))
                {
                    throw new Exception("null");
                }

                var facilityIds = contributingFactor.FacilityIds.Split(',')
                                   .Select(id => id.Trim())
                                   .Where(id => long.TryParse(id, out _))
                                   .Select(long.Parse)
                                   .ToList();

                if (!facilityIds.Any())
                {
                    throw new Exception("FacilityInvalid");
                }


                var dataList = new List<IM_ContributingFactor>();

                foreach (var facilityId in facilityIds)
                {
                    // Check if the record already exists for the given facility
                    var existingRecord = await _context.ContributingFactor
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == facilityId
                                    && (x.ContributingFactor == contributingFactor.ContributingFactor||
                                        x.ContributingFactorCode ==contributingFactor.ContributingFactorCode))
                        .FirstOrDefaultAsync();

                    if (existingRecord != null)
                    {
                        // Skip adding if record exists
                        continue;
                    }
                    var maxOrderSequence = await _context.ContributingFactor
                                        .Where(x => x.IsDelete == false
                                        && x.FacilityId == facilityId
                                        ).MaxAsync(x => (int?)x.OrderSequence) ?? 0;
                    var newdata = new IM_ContributingFactor
                    {

                        ContributingFactor = contributingFactor.ContributingFactor,
                        ContributingFactorCode = contributingFactor.ContributingFactorCode,
                        OrderSequence=maxOrderSequence+1,
                        FacilityId = facilityId,
                        CreatedDate = DateTime.Now,
                        CreatedBy = contributingFactor.LoginUserId,
                        ModifiedDate = DateTime.Now,
                        ModifiedBy = contributingFactor.LoginUserId,
                        IsDelete = false
                    };

                    dataList.Add(newdata);
                }

                // Add new records to the context
                if (dataList.Any())
                {
                    _context.ContributingFactor.AddRange(dataList);
                    await _context.SaveChangesAsync();
                }

                return dataList;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(contributingFactor.ModuleId, contributingFactor.MenuId, "CreateIncidentReferenceNo - Repository", ex.Message, ex.StackTrace, contributingFactor.LoginUserId);
                throw;
            }

        }
        public async Task<IM_ContributingFactor> UpdateContributingMainFactor(IM_ContributingFactor contributingFactor)
        {
            var existing = await _context.ContributingFactor.FindAsync(contributingFactor.MainFactorId);

            if (existing == null)
            {
                return null;
            }

            var existingRecord = await _context.ContributingFactor
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == contributingFactor.FacilityId
                                    && x.ContributingFactor == contributingFactor.ContributingFactor && x.MainFactorId != contributingFactor.MainFactorId)
                        .FirstOrDefaultAsync();

            if (existingRecord != null)
            {
                // if record exists
                throw new Exception("Exist");
            }

            var olddata = existing.Clone();  //Cloning original for comparison

            
            _context.Entry(existing).CurrentValues.SetValues(contributingFactor);

            // Set metadata for tracking
            existing.IsDelete = existing.IsDelete;
            existing.CreatedDate = olddata.CreatedDate;
            existing.CreatedBy = olddata.CreatedBy;
            existing.ModifiedBy = contributingFactor.LoginUserId;
            existing.ModifiedDate = DateTime.Now;
            existing.OrderSequence = olddata.OrderSequence;
           

            try
            {
                await _context.SaveChangesAsync();
                return existing;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(contributingFactor.ModuleId, contributingFactor.MenuId, "UpdatecontributingFactor - Repository", ex.Message, ex.StackTrace, contributingFactor.LoginUserId);
                throw;
            }
        }
        public async Task<IM_ContributingFactor> DeleteContributingMainFactor(int MainFactorId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.ContributingFactor
                .FirstOrDefaultAsync(u => u.MainFactorId == MainFactorId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteContributingMainFactor - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<object>> MainFactorDownloadData(MainFactorParams mainFactorParams)
        {
            try
            {
                var query = _context.ContributingFactor.AsQueryable();

                var filters = new List<Expression<Func<IM_ContributingFactor, bool>>>
                {
                    c => c.IsDelete == false //&& c.FacilityId==mainFactorParams.HeaderFacility
                };
                if (!string.IsNullOrEmpty(mainFactorParams.FacilityIds))
                {
                    var facilityIds = mainFactorParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == mainFactorParams.HeaderFacility);
                }
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }
                

                var resultQuery = from CA in query
                                  join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  && CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  select new IM_ContributingFactor
                                  {
                                      MainFactorId = CA.MainFactorId,
                                      ContributingFactor = CA.ContributingFactor,
                                      ContributingFactorCode = CA.ContributingFactorCode,
                                      OrderSequence = CA.OrderSequence,


                                      FacilityId = CA.FacilityId,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = CA.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = CA.ModifiedDate,
                                      IsDelete = CA.IsDelete
                                  };

                var resultList = await resultQuery.ToListAsync();
                // Apply serial numbers on the client side
                var processedResults = resultList
                    .Select((item, index) => new
                    {
                        SNo = index + 1, // Serial number starting from 1
                        item.Facility,
                        item.ContributingFactorCode,
                        item.ContributingFactor,
                    })
                    .ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(
                    mainFactorParams.ModuleId,
                    mainFactorParams.MenuId,
                    "MainFactorParamsDownloadData - Repository",
                    ex.Message,
                    ex.StackTrace,
                    mainFactorParams.LoginUserId
                );
                throw;
            }
        }
        public async Task<List<IM_ContributingFactor>> ReorderContributingMainFactor(List<IM_ContributingFactor> contributingFactors)
        {
            try
            {
                foreach (var contributingFactor in contributingFactors)
                {
                    var existing = await _context.ContributingFactor.FindAsync(contributingFactor.MainFactorId);

                    if (existing != null)
                    {

                        existing.OrderSequence = contributingFactor.OrderSequence;
                        existing.ModifiedBy = contributingFactor.LoginUserId;
                        existing.ModifiedDate = DateTime.Now;
                    }
                }

                await _context.SaveChangesAsync();
                return contributingFactors;
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Repository", ex.Message, ex.StackTrace, categoryAffected.LoginUserId);
                throw;
            }
        }
        #endregion

        #region Contributing Sub Factor
        public async Task<PaginatedResponse<IM_ContributingSubFactor>> GetAllContributingSubFactor(SubFactorParams subFactorParams)
        {
            try
            {
                var query = _context.ContributingSubFactor.AsQueryable();

                var filters = new List<Expression<Func<IM_ContributingSubFactor, bool>>>
                {
                    c => c.IsDelete == false //&& c.FacilityId==mainFactorParams.HeaderFacility
                };
                if (!string.IsNullOrEmpty(subFactorParams.FacilityIds))
                {
                    var facilityIds = subFactorParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == subFactorParams.HeaderFacility);
                }
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from CA in query
                                  join MF in _context.ContributingFactor on CA.MainFactorId equals MF.MainFactorId
                                  join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  && CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  orderby CA.ModifiedDate descending
                                  select new IM_ContributingSubFactor
                                  {
                                      SubFactorId = CA.SubFactorId,
                                      ContributingSubFactor = CA.ContributingSubFactor,
                                      ContributingSubFactorCode = CA.ContributingSubFactorCode,
                                      MainFactorId=CA.MainFactorId,
                                      MainFactor=MF.MainFactor,
                                      MainFactorCode=MF.ContributingFactorCode,
                                      OrderSequence = CA.OrderSequence,
                                      FacilityId = CA.FacilityId,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = CA.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = CA.ModifiedDate,
                                      IsDelete = CA.IsDelete
                                  };


                var totalRecords = await resultQuery.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IM_ContributingSubFactor>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IM_ContributingSubFactor>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)subFactorParams.PageSize);

                List<IM_ContributingSubFactor> paginatedRecords;
                if (subFactorParams.PageIndex == -1)
                {
                    // Fetch all records in one page
                    paginatedRecords = await resultQuery.ToListAsync();
                }
                else
                {
                    // Fetch the paginated records
                     paginatedRecords = await resultQuery
                    .Skip((subFactorParams.PageIndex - 1) * subFactorParams.PageSize)
                    .Take(subFactorParams.PageSize)
                    .ToListAsync();
                }
                return new PaginatedResponse<IM_ContributingSubFactor>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
                //  return facilities;
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(subFactorParams.ModuleId, subFactorParams.MenuId, "GetAllContributingSubFactor", ex.Message, ex.StackTrace, subFactorParams.LoginUserId);
                throw;
            }
        }
        public async Task<object> GetContributingSubFactorById(int SubFactorId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {

                var Data = await (from CA in _context.ContributingSubFactor
                                  join MF in _context.ContributingFactor on CA.MainFactorId equals MF.MainFactorId
                                  join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where CA.SubFactorId == SubFactorId && CA.IsDelete == false
                                  && F.FacilityId == CA.FacilityId && F.IsDelete == false && F.IsActive == true
                                  select new
                                  {
                                      CA.SubFactorId,
                                      CA.ContributingSubFactorCode,
                                      CA.ContributingSubFactor,
                                      CA.MainFactorId,
                                      MF.ContributingFactorCode,
                                      MF.ContributingFactor,
                                      CA.FacilityId,
                                      CA.OrderSequence,

                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      CreatedByName = CB.UserName,
                                      CA.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      CA.ModifiedDate,
                                      CA.IsDelete,
                                  }).FirstOrDefaultAsync();


                return Data;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetContributingMainFactorById", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<IM_ContributingSubFactor>> CreateContributingSubFactor(IM_ContributingSubFactor contributingFactor)
        {
            try
            {
                if (string.IsNullOrEmpty(contributingFactor.FacilityIds))
                {
                    throw new Exception("null");
                }

                var facilityIds = contributingFactor.FacilityIds.Split(',')
                                   .Select(id => id.Trim())
                                   .Where(id => long.TryParse(id, out _))
                                   .Select(long.Parse)
                                   .ToList();

                if (!facilityIds.Any())
                {
                    throw new Exception("FacilityInvalid");
                }


                var dataList = new List<IM_ContributingSubFactor>();

                foreach (var facilityId in facilityIds)
                {
                    // Check if the record already exists for the given facility
                    var existingRecord = await _context.ContributingSubFactor
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == facilityId
                                    && (x.ContributingSubFactor == contributingFactor.ContributingSubFactor ||
                                        x.ContributingSubFactorCode == contributingFactor.ContributingSubFactorCode))
                        .FirstOrDefaultAsync();

                    if (existingRecord != null)
                    {
                        // Skip adding if record exists
                        continue;
                    }
                    var maxOrderSequence = await _context.ContributingSubFactor
                                        .Where(x => x.IsDelete == false
                                        && x.FacilityId == facilityId
                                        ).MaxAsync(x => (int?)x.OrderSequence) ?? 0;
                    var newdata = new IM_ContributingSubFactor
                    {

                        ContributingSubFactor = contributingFactor.ContributingSubFactor,
                        ContributingSubFactorCode = contributingFactor.ContributingSubFactorCode,
                        MainFactorId=contributingFactor.MainFactorId,
                        OrderSequence = maxOrderSequence + 1,
                        FacilityId = facilityId,
                        CreatedDate = DateTime.Now,
                        CreatedBy = contributingFactor.LoginUserId,
                        ModifiedDate = DateTime.Now,
                        ModifiedBy = contributingFactor.LoginUserId,
                        IsDelete = false
                    };

                    dataList.Add(newdata);
                }

                // Add new records to the context
                if (dataList.Any())
                {
                    _context.ContributingSubFactor.AddRange(dataList);
                    await _context.SaveChangesAsync();
                }

                return dataList;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(contributingFactor.ModuleId, contributingFactor.MenuId, "CreateContributingSubFactor - Repository", ex.Message, ex.StackTrace, contributingFactor.LoginUserId);
                throw;
            }

        }
        public async Task<IM_ContributingSubFactor> UpdateContributingSubFactor(IM_ContributingSubFactor contributingFactor)
        {
            var existing = await _context.ContributingSubFactor.FindAsync(contributingFactor.SubFactorId);

            if (existing == null)
            {
                return null;
            }

            var existingRecord = await _context.ContributingSubFactor
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == contributingFactor.FacilityId 
                                    && x.MainFactorId == contributingFactor.MainFactorId
                                    && x.SubFactorId !=contributingFactor.SubFactorId
                                    && (x.ContributingSubFactorCode == contributingFactor.ContributingSubFactorCode||
                                    x.ContributingSubFactor == contributingFactor.ContributingSubFactor))
                        .FirstOrDefaultAsync();

            if (existingRecord != null)
            {
                // if record exists
                throw new Exception("Exist");
            }

            var olddata = existing.Clone();  //Cloning original for comparison

            
            _context.Entry(existing).CurrentValues.SetValues(contributingFactor);

            // Set metadata for tracking
            existing.IsDelete = existing.IsDelete;
            existing.CreatedDate = olddata.CreatedDate;
            existing.CreatedBy = olddata.CreatedBy;
            existing.ModifiedBy = contributingFactor.LoginUserId;
            existing.ModifiedDate = DateTime.Now;
            existing.OrderSequence = olddata.OrderSequence;


            try
            {
                await _context.SaveChangesAsync();
                return existing;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(contributingFactor.ModuleId, contributingFactor.MenuId, "UpdatecontributingSubFactor - Repository", ex.Message, ex.StackTrace, contributingFactor.LoginUserId);
                throw;
            }
        }
        public async Task<IM_ContributingSubFactor> DeleteContributingSubFactor(int SubFactorId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.ContributingSubFactor
                .FirstOrDefaultAsync(u => u.SubFactorId == SubFactorId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteContributingSubFactor - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<object>> SubFactorDownloadData(SubFactorParams subFactorParams)
        {
            try
            {
                var query = _context.ContributingSubFactor.AsQueryable();

                var filters = new List<Expression<Func<IM_ContributingSubFactor, bool>>>
                {
                    c => c.IsDelete == false //&& c.FacilityId==mainFactorParams.HeaderFacility
                };
                if (!string.IsNullOrEmpty(subFactorParams.FacilityIds))
                {
                    var facilityIds = subFactorParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == subFactorParams.HeaderFacility);
                }
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }

                var resultQuery = from CA in query
                                  join MF in _context.ContributingFactor on CA.MainFactorId equals MF.MainFactorId
                                  join F in _context.Facility on CA.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on CA.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on CA.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  && CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  select new IM_ContributingSubFactor
                                  {
                                      SubFactorId = CA.SubFactorId,
                                      ContributingSubFactor = CA.ContributingSubFactor,
                                      ContributingSubFactorCode = CA.ContributingSubFactorCode,
                                      MainFactorId = CA.MainFactorId,
                                      MainFactor = CA.MainFactor,
                                      MainFactorCode = CA.MainFactorCode,
                                      OrderSequence = CA.OrderSequence,

                                      FacilityId = CA.FacilityId,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = CA.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = CA.ModifiedDate,
                                      IsDelete = CA.IsDelete
                                  };


                var resultList = await resultQuery.ToListAsync();
                // Apply serial numbers on the client side
                var processedResults = resultList
                    .Select((item, index) => new
                    {
                        SNo = index + 1, // Serial number starting from 1
                        item.Facility,
                        item.MainFactorCode,
                        item.ContributingSubFactorCode,
                        item.ContributingSubFactor
                    })
                    .ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(
                    subFactorParams.ModuleId,
                    subFactorParams.MenuId,
                    "SubFactorParamsDownloadData - Repository",
                    ex.Message,
                    ex.StackTrace,
                    subFactorParams.LoginUserId
                );
                throw;
            }
        }
        public async Task<List<IM_ContributingSubFactor>> ReorderContributingSubFactor(List<IM_ContributingSubFactor> contributingSubFactors)
        {
            try
            {
                foreach (var contributingSubFactor in contributingSubFactors)
                {
                    var existing = await _context.ContributingSubFactor.FindAsync(contributingSubFactor.SubFactorId);

                    if (existing != null)
                    {

                        existing.OrderSequence = contributingSubFactor.OrderSequence;
                        existing.ModifiedBy = contributingSubFactor.LoginUserId;
                        existing.ModifiedDate = DateTime.Now;
                    }
                }

                await _context.SaveChangesAsync();
                return contributingSubFactors;
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Repository", ex.Message, ex.StackTrace, categoryAffected.LoginUserId);
                throw;
            }
        }
        #endregion

        #region Staff Negligence
        public async Task<PaginatedResponse<StaffNegligence>> GetAllStaffNegligence(StaffNegligenceParams staffNegligenceParams)
        {
            try
            {
                var query = _context.StaffNegligence.AsQueryable();

                var filters = new List<Expression<Func<StaffNegligence, bool>>>
                {
                    c => c.IsDelete == false //&& c.FacilityId==harmLevelParams.HeaderFacility
                };
                if (!string.IsNullOrEmpty(staffNegligenceParams.FacilityIds))
                {
                    var facilityIds = staffNegligenceParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == staffNegligenceParams.HeaderFacility);
                }
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }


                var resultQuery = from IN in query
                                  join F in _context.Facility on IN.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  && CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  orderby IN.ModifiedDate descending
                                  select new StaffNegligence
                                  {
                                      StaffNegligenceId=IN.StaffNegligenceId,
                                      StaffNegligenceLevel=IN.StaffNegligenceLevel,
                                      Definition=IN.Definition,
                                      FacilityId = IN.FacilityId,
                                      OrderSequence = IN.OrderSequence,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = IN.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = IN.ModifiedDate,
                                      IsDelete = IN.IsDelete,

                                  };

                var totalRecords = await resultQuery.CountAsync();



                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<StaffNegligence>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<StaffNegligence>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)staffNegligenceParams.PageSize);

                List<StaffNegligence> paginatedRecords;
                if (staffNegligenceParams.PageIndex == -1)
                {
                    // Fetch all records in one page
                    paginatedRecords = await resultQuery.ToListAsync();
                }
                else
                {
                    // Fetch the paginated records
                     paginatedRecords = await resultQuery
                    .Skip((staffNegligenceParams.PageIndex - 1) * staffNegligenceParams.PageSize)
                    .Take(staffNegligenceParams.PageSize)
                    .ToListAsync();
                }
                return new PaginatedResponse<StaffNegligence>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(staffNegligenceParams.ModuleId, staffNegligenceParams.MenuId, "GetAllstaffNegligence", ex.Message, ex.StackTrace, staffNegligenceParams.LoginUserId);
                throw;
            }
        }
        public async Task<object> GetStaffNegligenceById(int StaffNegligenceId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {

                var StaffNegligence = await (from IN in _context.StaffNegligence
                                                         join F in _context.Facility on IN.FacilityId equals F.FacilityId
                                                         join C in _context.Company on F.CompanyId equals C.CompanyId
                                                         join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                                         join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                                         from MB in MBgroup.DefaultIfEmpty()
                                                         where IN.StaffNegligenceId == StaffNegligenceId && IN.IsDelete == false
                                                         && F.FacilityId == IN.FacilityId && F.IsDelete == false && F.IsActive == true
                                                         select new
                                                         {
                                                             IN.StaffNegligenceId,
                                                             IN.StaffNegligenceLevel,
                                                             IN.Definition,
                                                             IN.FacilityId,
                                                             IN.OrderSequence,
                                                             Facility = C.CompanyName + " - " + F.FacilityName,
                                                             CreatedByName = CB.UserName,
                                                             IN.CreatedDate,
                                                             ModifiedByName = MB.UserName,
                                                             IN.ModifiedDate,
                                                             IN.IsDelete,

                                                         }).FirstOrDefaultAsync();

                if (StaffNegligence == null)
                {
                    return null;
                }

                return StaffNegligence;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetStaffNegligenceById", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<StaffNegligence>> CreateStaffNegligence(StaffNegligence staffNegligence)
        {
            try
            {
                if (string.IsNullOrEmpty(staffNegligence.FacilityIds))
                {
                    throw new Exception("null");
                }

                var facilityIds = staffNegligence.FacilityIds.Split(',')
                                   .Select(id => id.Trim())
                                   .Where(id => long.TryParse(id, out _))
                                   .Select(long.Parse)
                                   .ToList();

                if (!facilityIds.Any())
                {
                    throw new Exception("FacilityInvalid");
                }


                var dataList = new List<StaffNegligence>();

                foreach (var facilityId in facilityIds)
                {
                    // Check if the record already exists for the given facility
                    var existingRecord = await _context.StaffNegligence
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == facilityId
                                    && x.StaffNegligenceLevel == staffNegligence.StaffNegligenceLevel)
                        .FirstOrDefaultAsync();

                    if (existingRecord != null)
                    {
                        // Skip adding if record exists
                        continue;
                    }
                    var maxOrderSequence = await _context.StaffNegligence
                                         .Where(x => x.IsDelete == false
                                         && x.FacilityId == facilityId
                                         )
                                         .MaxAsync(x => (int?)x.OrderSequence) ?? 0;

                    var newdata = new StaffNegligence
                    {

                        StaffNegligenceId = staffNegligence.StaffNegligenceId,
                        StaffNegligenceLevel= staffNegligence.StaffNegligenceLevel,
                        Definition= staffNegligence.Definition,
                        OrderSequence = maxOrderSequence + 1,
                        FacilityId = facilityId,
                        CreatedDate = DateTime.Now,
                        CreatedBy = staffNegligence.LoginUserId,
                        ModifiedDate = DateTime.Now,
                        ModifiedBy = staffNegligence.LoginUserId,
                        IsDelete = false
                    };

                    dataList.Add(newdata);
                }

                // Add new records to the context
                if (dataList.Any())
                {
                    _context.StaffNegligence.AddRange(dataList);
                    await _context.SaveChangesAsync();
                }

                return dataList;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(staffNegligence.ModuleId, staffNegligence.MenuId, "CreateStaffNegligence - Repository", ex.Message, ex.StackTrace, staffNegligence.LoginUserId);
                throw;
            }

        }
        public async Task<StaffNegligence> UpdateStaffNegligence(StaffNegligence staffNegligence)
        {
            var existing = await _context.StaffNegligence.FindAsync(staffNegligence.StaffNegligenceId);

            if (existing == null)
            {
                return null;
            }
           
            var existingRecord = await _context.StaffNegligence
                        .Where(x => x.IsDelete == false
                        && x.StaffNegligenceId != staffNegligence.StaffNegligenceId
                                    && x.FacilityId == staffNegligence.FacilityId
                                    && x.StaffNegligenceLevel == staffNegligence.StaffNegligenceLevel)
                        .FirstOrDefaultAsync();

            if (existingRecord != null)
            {
                // Skip adding if record exists
                throw new Exception("Exist");
            }

            var olddata = existing.Clone();  //Cloning original for comparison

            _context.Entry(existing).CurrentValues.SetValues(staffNegligence);

            // Set metadata for tracking
            existing.OrderSequence = olddata.OrderSequence;
            existing.IsDelete = olddata.IsDelete;
            existing.CreatedDate = olddata.CreatedDate;
            existing.CreatedBy = olddata.CreatedBy;
            existing.ModifiedBy = staffNegligence.LoginUserId;
            existing.ModifiedDate = DateTime.Now;
            try
            {
                await _context.SaveChangesAsync();
                return existing;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(staffNegligence.ModuleId, staffNegligence.MenuId, "UpdateStaffNegligence - Repository", ex.Message, ex.StackTrace, staffNegligence.LoginUserId);
                throw;
            }
        }
        public async Task<StaffNegligence> DeleteStaffNegligence(int StaffNegligenceId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.StaffNegligence
                .FirstOrDefaultAsync(u => u.StaffNegligenceId == StaffNegligenceId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteStaffNegligence - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<StaffNegligence>> ReorderStaffNegligence(List<StaffNegligence> staffNegligences)
        {
            try
            {
                foreach (var staffNegligence in staffNegligences)
                {
                    var existing = await _context.StaffNegligence.FindAsync(staffNegligence.StaffNegligenceId);

                    if (existing != null)
                    {

                        existing.OrderSequence = staffNegligence.OrderSequence;
                        existing.ModifiedBy = staffNegligence.LoginUserId;
                        existing.ModifiedDate = DateTime.Now;
                    }
                }

                await _context.SaveChangesAsync();
                return staffNegligences;
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Repository", ex.Message, ex.StackTrace, categoryAffected.LoginUserId);
                throw;
            }
        }
        public async Task<List<object>> StaffNegligenceDownloadData(StaffNegligenceParams staffNegligenceParams)
        {
            try
            {
                var query = _context.StaffNegligence.AsQueryable();

                var filters = new List<Expression<Func<StaffNegligence, bool>>>
                {
                    c => c.IsDelete == false //&& c.FacilityId==harmLevelParams.HeaderFacility
                };
                if (!string.IsNullOrEmpty(staffNegligenceParams.FacilityIds))
                {
                    var facilityIds = staffNegligenceParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == staffNegligenceParams.HeaderFacility);
                }
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }


                var resultQuery = from IN in query
                                  join F in _context.Facility on IN.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  && CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  select new StaffNegligence
                                  {
                                      StaffNegligenceId = IN.StaffNegligenceId,
                                      StaffNegligenceLevel = IN.StaffNegligenceLevel,
                                      Definition = IN.Definition,
                                      FacilityId = IN.FacilityId,
                                      OrderSequence = IN.OrderSequence,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = IN.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = IN.ModifiedDate,
                                      IsDelete = IN.IsDelete,

                                  };




                var resultList = await resultQuery.ToListAsync();


                // Apply serial numbers on the client side
                var processedResults = resultList
                    .Select((item, index) => new
                    {
                        SNo = index + 1, // Serial number starting from 1
                        item.Facility,
                        item.StaffNegligenceLevel,
                        item.Definition,

                    })
                    .ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(
                    staffNegligenceParams.ModuleId,
                    staffNegligenceParams.MenuId,
                    "StaffNegligenceDownloadData - Repository",
                    ex.Message,
                    ex.StackTrace,
                    staffNegligenceParams.LoginUserId
                );
                throw;
            }
        }
        #endregion

        #region Report To External Body
        public async Task<PaginatedResponse<ReportToExternalBody>> GetAllReportToExternalBody(ReportToExternalBodyParams reportToExternalBodyParams)
        {
            try
            {
                var query = _context.ReportToExternalBody.AsQueryable();

                var filters = new List<Expression<Func<ReportToExternalBody, bool>>>
                {
                    c => c.IsDelete == false //&& c.FacilityId==harmLevelParams.HeaderFacility
                };
                if (!string.IsNullOrEmpty(reportToExternalBodyParams.FacilityIds))
                {
                    var facilityIds = reportToExternalBodyParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == reportToExternalBodyParams.HeaderFacility);
                }
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }


                var resultQuery = from IN in query
                                  join F in _context.Facility on IN.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  && CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  orderby IN.ModifiedDate descending
                                  select new ReportToExternalBody
                                  {
                                      ExternalBodyId=IN.ExternalBodyId,
                                      ExternalBody=IN.ExternalBody,
                                      FacilityId = IN.FacilityId,
                                      OrderSequence = IN.OrderSequence,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = IN.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = IN.ModifiedDate,
                                      IsDelete = IN.IsDelete,

                                  };

                var totalRecords = await resultQuery.CountAsync();



                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<ReportToExternalBody>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<ReportToExternalBody>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)reportToExternalBodyParams.PageSize);

                List<ReportToExternalBody> paginatedRecords;
                if (reportToExternalBodyParams.PageIndex == -1)
                {
                    // Fetch all records in one page
                    paginatedRecords = await resultQuery.ToListAsync();
                }
                else
                {
                    // Fetch the paginated records
                     paginatedRecords = await resultQuery
                    .Skip((reportToExternalBodyParams.PageIndex - 1) * reportToExternalBodyParams.PageSize)
                    .Take(reportToExternalBodyParams.PageSize)
                    .ToListAsync();
                }
                return new PaginatedResponse<ReportToExternalBody>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(reportToExternalBodyParams.ModuleId, reportToExternalBodyParams.MenuId, "GetAllReportToExternalBody", ex.Message, ex.StackTrace, reportToExternalBodyParams.LoginUserId);
                throw;
            }
        }
        public async Task<object> GetReportToExternalBodyById(int ExternalBodyId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {

                var ExternalBody = await (from IN in _context.ReportToExternalBody
                                             join F in _context.Facility on IN.FacilityId equals F.FacilityId
                                             join C in _context.Company on F.CompanyId equals C.CompanyId
                                             join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                             join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                             from MB in MBgroup.DefaultIfEmpty()
                                             where IN.ExternalBodyId == ExternalBodyId && IN.IsDelete == false
                                             && F.FacilityId == IN.FacilityId && F.IsDelete == false && F.IsActive == true
                                             select new
                                             {
                                                 IN.ExternalBodyId,
                                                 IN.ExternalBody,
                                                 IN.FacilityId,
                                                 IN.OrderSequence,
                                                 Facility = C.CompanyName + " - " + F.FacilityName,
                                                 CreatedByName = CB.UserName,
                                                 IN.CreatedDate,
                                                 ModifiedByName = MB.UserName,
                                                 IN.ModifiedDate,
                                                 IN.IsDelete,

                                             }).FirstOrDefaultAsync();

                if (ExternalBody == null)
                {
                    return null;
                }

                return ExternalBody;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetReportToExternalBodyById", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<ReportToExternalBody>> CreateReportToExternalBody(ReportToExternalBody reportToExternalBody)
        {
            try
            {
                if (string.IsNullOrEmpty(reportToExternalBody.FacilityIds))
                {
                    throw new Exception("null");
                }

                var facilityIds = reportToExternalBody.FacilityIds.Split(',')
                                   .Select(id => id.Trim())
                                   .Where(id => long.TryParse(id, out _))
                                   .Select(long.Parse)
                                   .ToList();

                if (!facilityIds.Any())
                {
                    throw new Exception("FacilityInvalid");
                }


                var dataList = new List<ReportToExternalBody>();

                foreach (var facilityId in facilityIds)
                {
                    // Check if the record already exists for the given facility
                    var existingRecord = await _context.ReportToExternalBody
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == facilityId
                                    && x.ExternalBody == reportToExternalBody.ExternalBody)
                        .FirstOrDefaultAsync();

                    if (existingRecord != null)
                    {
                        // Skip adding if record exists
                        continue;
                    }
                    var maxOrderSequence = await _context.ReportToExternalBody
                                         .Where(x => x.IsDelete == false
                                         && x.FacilityId == facilityId
                                         )
                                         .MaxAsync(x => (int?)x.OrderSequence) ?? 0;

                    var newdata = new ReportToExternalBody
                    {

                        ExternalBodyId = reportToExternalBody.ExternalBodyId,
                        ExternalBody = reportToExternalBody.ExternalBody,
                        OrderSequence = maxOrderSequence + 1,
                        FacilityId = facilityId,
                        CreatedDate = DateTime.Now,
                        CreatedBy = reportToExternalBody.LoginUserId,
                        ModifiedDate = DateTime.Now,
                        ModifiedBy = reportToExternalBody.LoginUserId,
                        IsDelete = false
                    };

                    dataList.Add(newdata);
                }

                // Add new records to the context
                if (dataList.Any())
                {
                    _context.ReportToExternalBody.AddRange(dataList);
                    await _context.SaveChangesAsync();
                }

                return dataList;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(reportToExternalBody.ModuleId, reportToExternalBody.MenuId, "CreateReportToExternalBody - Repository", ex.Message, ex.StackTrace, reportToExternalBody.LoginUserId);
                throw;
            }

        }
        public async Task<ReportToExternalBody> UpdateReportToExternalBody(ReportToExternalBody reportToExternalBody)
        {
            var existing = await _context.ReportToExternalBody.FindAsync(reportToExternalBody.ExternalBodyId);

            if (existing == null)
            {
                return null;
            }
           
            var existingRecord = await _context.ReportToExternalBody
                       .Where(x => x.IsDelete == false
                       && x.ExternalBodyId != reportToExternalBody.ExternalBodyId
                                   && x.FacilityId == reportToExternalBody.FacilityId
                                   && x.ExternalBody == reportToExternalBody.ExternalBody)
                       .FirstOrDefaultAsync();

            if (existingRecord != null)
            {
                // Skip adding if record exists
                throw new Exception("Exist");
            }

            var olddata = existing.Clone();  //Cloning original for comparison

            _context.Entry(existing).CurrentValues.SetValues(reportToExternalBody);

            // Set metadata for tracking
            existing.OrderSequence = olddata.OrderSequence;
            existing.IsDelete = olddata.IsDelete;
            existing.CreatedDate = olddata.CreatedDate;
            existing.CreatedBy = olddata.CreatedBy;
            existing.ModifiedBy = reportToExternalBody.LoginUserId;
            existing.ModifiedDate = DateTime.Now;
            try
            {
                await _context.SaveChangesAsync();
                return existing;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(reportToExternalBody.ModuleId, reportToExternalBody.MenuId, "UpdateReportToExternalBody - Repository", ex.Message, ex.StackTrace, reportToExternalBody.LoginUserId);
                throw;
            }
        }
        public async Task<ReportToExternalBody> DeleteReportToExternalBody(int ExternalBodyId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.ReportToExternalBody
                .FirstOrDefaultAsync(u => u.ExternalBodyId == ExternalBodyId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteReportToExternalBody - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<ReportToExternalBody>> ReorderReportToExternalBody(List<ReportToExternalBody> reportToExternalBodies)
        {
            try
            {
                foreach (var reportToExternalBody in reportToExternalBodies)
                {
                    var existing = await _context.ReportToExternalBody.FindAsync(reportToExternalBody.ExternalBodyId);

                    if (existing != null)
                    {

                        existing.OrderSequence = reportToExternalBody.OrderSequence;
                        existing.ModifiedBy = reportToExternalBody.LoginUserId;
                        existing.ModifiedDate = DateTime.Now;
                    }
                }

                await _context.SaveChangesAsync();
                return reportToExternalBodies;
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Repository", ex.Message, ex.StackTrace, categoryAffected.LoginUserId);
                throw;
            }
        }
        #endregion

        #region Common Setup Sub Master
        public async Task<PaginatedResponse<CommonSetupSubMaster>> GetCommonSetupSubMaster(CommonSetupParams commonSetupParams)
        {
            try
            {
                var query = _context.CommonSetupSubMaster.AsQueryable();


                var resultQuery = from IN in query
                                  join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  select new CommonSetupSubMaster
                                  {
                                      CommonSetupId=IN.CommonSetupId,
                                      IsLatestValueUpdate=IN.IsLatestValueUpdate,
                                      IsAnyInvestigationComplete=IN.IsAnyInvestigationComplete,
                                      IncidentPendingReminder=IN.IncidentPendingReminder,
                                      IsJAWDALevel=IN.IsJAWDALevel,
                                      ReoccurrenceDays=IN.ReoccurrenceDays,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = IN.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = IN.ModifiedDate

                                  };

                var totalRecords = await resultQuery.CountAsync();



                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<CommonSetupSubMaster>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<CommonSetupSubMaster>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)commonSetupParams.PageSize);
                List<CommonSetupSubMaster> paginatedRecords;
                if (commonSetupParams.PageIndex == -1)
                {
                    // Fetch all records in one page
                    paginatedRecords = await resultQuery.ToListAsync();
                }
                else
                {
                    // Fetch the paginated records
                     paginatedRecords = await resultQuery
                    .Skip((commonSetupParams.PageIndex - 1) * commonSetupParams.PageSize)
                    .Take(commonSetupParams.PageSize)
                    .ToListAsync();
                }
                return new PaginatedResponse<CommonSetupSubMaster>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(commonSetupParams.ModuleId, commonSetupParams.MenuId, "GetCommonSetupSubMaster", ex.Message, ex.StackTrace, commonSetupParams.LoginUserId);
                throw;
            }
        }
        public async Task<CommonSetupSubMaster> SubmitCommonSetupSubMaster(CommonSetupSubMaster commonSetupSubMaster)
        {
            var existing = await _context.CommonSetupSubMaster.FindAsync(commonSetupSubMaster.CommonSetupId);

            if (existing == null)
            {
                return null;
            }
            var olddata = existing.Clone();  //Cloning original for comparison

            _context.Entry(existing).CurrentValues.SetValues(commonSetupSubMaster);

            // Set metadata for tracking
           
            existing.CreatedDate = olddata.CreatedDate;
            existing.CreatedBy = olddata.CreatedBy;
            existing.ModifiedBy = commonSetupSubMaster.LoginUserId;
            existing.ModifiedDate = DateTime.Now;
            try
            {
                await _context.SaveChangesAsync();
                return existing;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(commonSetupSubMaster.ModuleId, commonSetupSubMaster.MenuId, "SubmitCommonSetupSubMaster - Repository", ex.Message, ex.StackTrace, commonSetupSubMaster.LoginUserId);
                throw;
            }
        }
        #endregion

        #region JAWDA Incident Level
        public async Task<PaginatedResponse<JAWDAIncidentLevel>> GetAllJAWDAIncidentLevel(JAWDAParams jAWDAParams)
        {
            try
            {
                var query = _context.JAWDAIncidentLevel.AsQueryable();

                var filters = new List<Expression<Func<JAWDAIncidentLevel, bool>>>
                {
                    c => c.IsDelete == false //&& c.FacilityId==harmLevelParams.HeaderFacility
                };
                if (!string.IsNullOrEmpty(jAWDAParams.FacilityIds))
                {
                    var facilityIds = jAWDAParams.FacilityIds
                                        .Split(',')
                                        .Select(id => int.Parse(id.Trim()))
                                        .ToList();

                    filters.Add(c => facilityIds.Contains((int)c.FacilityId));
                }
                else
                {
                    filters.Add(c => c.FacilityId == jAWDAParams.HeaderFacility);
                }
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }


                var resultQuery = from IN in query
                                  join F in _context.Facility on IN.FacilityId equals F.FacilityId
                                  join C in _context.Company on F.CompanyId equals C.CompanyId
                                  join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where F.IsDelete == false && F.IsActive == true && C.IsDelete == false && C.IsActive == true
                                  && CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  orderby IN.ModifiedDate descending
                                  select new JAWDAIncidentLevel
                                  {
                                     JAWDALevelId=IN.JAWDALevelId,
                                     JAWDALevel=IN.JAWDALevel,
                                     Definition=IN.Definition,
                                      FacilityId = IN.FacilityId,
                                      OrderSequence = IN.OrderSequence,
                                      Facility = C.CompanyName + " - " + F.FacilityName,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = IN.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = IN.ModifiedDate,
                                      IsDelete = IN.IsDelete,

                                  };

                var totalRecords = await resultQuery.CountAsync();



                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<JAWDAIncidentLevel>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<JAWDAIncidentLevel>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)jAWDAParams.PageSize);

                List<JAWDAIncidentLevel> paginatedRecords;
                if (jAWDAParams.PageIndex == -1)
                {
                    // Fetch all records in one page
                    paginatedRecords = await resultQuery.ToListAsync();
                }
                else
                {
                    // Fetch the paginated records
                     paginatedRecords = await resultQuery
                    .Skip((jAWDAParams.PageIndex - 1) * jAWDAParams.PageSize)
                    .Take(jAWDAParams.PageSize)
                    .ToListAsync();
                }
                return new PaginatedResponse<JAWDAIncidentLevel>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(jAWDAParams.ModuleId, jAWDAParams.MenuId, "GetAllJAWDAIncidentLevel", ex.Message, ex.StackTrace, jAWDAParams.LoginUserId);
                throw;
            }
        }
        public async Task<object> GetJAWDAIncidentLevelById(int JAWDALevelId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {

                var ExternalBody = await (from IN in _context.JAWDAIncidentLevel
                                          join F in _context.Facility on IN.FacilityId equals F.FacilityId
                                          join C in _context.Company on F.CompanyId equals C.CompanyId
                                          join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                          join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                          from MB in MBgroup.DefaultIfEmpty()
                                          where IN.JAWDALevelId == JAWDALevelId && IN.IsDelete == false
                                          && F.FacilityId == IN.FacilityId && F.IsDelete == false && F.IsActive == true
                                          select new
                                          {
                                              IN.JAWDALevelId,
                                              IN.JAWDALevel,
                                              IN.Definition,
                                              IN.FacilityId,
                                              IN.OrderSequence,
                                              Facility = C.CompanyName + " - " + F.FacilityName,
                                              CreatedByName = CB.UserName,
                                              IN.CreatedDate,
                                              ModifiedByName = MB.UserName,
                                              IN.ModifiedDate,
                                              IN.IsDelete,

                                          }).FirstOrDefaultAsync();

                if (ExternalBody == null)
                {
                    return null;
                }

                return ExternalBody;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetJAWDAIncidentLevelById", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<JAWDAIncidentLevel>> CreateJAWDAIncidentLevel(JAWDAIncidentLevel jAWDAIncidentLevel)
        {
            try
            {
                if (string.IsNullOrEmpty(jAWDAIncidentLevel.FacilityIds))
                {
                    throw new Exception("null");
                }

                var facilityIds = jAWDAIncidentLevel.FacilityIds.Split(',')
                                   .Select(id => id.Trim())
                                   .Where(id => long.TryParse(id, out _))
                                   .Select(long.Parse)
                                   .ToList();

                if (!facilityIds.Any())
                {
                    throw new Exception("FacilityInvalid");
                }


                var dataList = new List<JAWDAIncidentLevel>();

                foreach (var facilityId in facilityIds)
                {
                    // Check if the record already exists for the given facility
                    var existingRecord = await _context.JAWDAIncidentLevel
                        .Where(x => x.IsDelete == false
                                    && x.FacilityId == facilityId
                                    && x.JAWDALevel == jAWDAIncidentLevel.JAWDALevel)
                        .FirstOrDefaultAsync();

                    if (existingRecord != null)
                    {
                        // Skip adding if record exists
                        continue;
                    }
                    var maxOrderSequence = await _context.JAWDAIncidentLevel
                                         .Where(x => x.IsDelete == false
                                         && x.FacilityId == facilityId
                                         )
                                         .MaxAsync(x => (int?)x.OrderSequence) ?? 0;

                    var newdata = new JAWDAIncidentLevel
                    {

                        JAWDALevelId = jAWDAIncidentLevel.JAWDALevelId,
                        JAWDALevel = jAWDAIncidentLevel.JAWDALevel,
                        Definition= jAWDAIncidentLevel.Definition,
                        OrderSequence = maxOrderSequence + 1,
                        FacilityId = facilityId,
                        CreatedDate = DateTime.Now,
                        CreatedBy = jAWDAIncidentLevel.LoginUserId,
                        ModifiedDate = DateTime.Now,
                        ModifiedBy = jAWDAIncidentLevel.LoginUserId,
                        IsDelete = false
                    };

                    dataList.Add(newdata);
                }

                // Add new records to the context
                if (dataList.Any())
                {
                    _context.JAWDAIncidentLevel.AddRange(dataList);
                    await _context.SaveChangesAsync();
                }

                return dataList;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(jAWDAIncidentLevel.ModuleId, jAWDAIncidentLevel.MenuId, "CreateJAWDAIncidentLevel - Repository", ex.Message, ex.StackTrace, jAWDAIncidentLevel.LoginUserId);
                throw;
            }

        }
        public async Task<JAWDAIncidentLevel> UpdateJAWDAIncidentLevel(JAWDAIncidentLevel jAWDAIncidentLevel)
        {
            var existing = await _context.JAWDAIncidentLevel.FindAsync(jAWDAIncidentLevel.JAWDALevelId);

            if (existing == null)
            {
                return null;
            }

            var existingRecord = await _context.JAWDAIncidentLevel
                       .Where(x => x.IsDelete == false
                       && x.JAWDALevelId != jAWDAIncidentLevel.JAWDALevelId
                                   && x.FacilityId == jAWDAIncidentLevel.FacilityId
                                   && x.JAWDALevel == jAWDAIncidentLevel.JAWDALevel)
                       .FirstOrDefaultAsync();

            if (existingRecord != null)
            {
                // Skip adding if record exists
                throw new Exception("Exist");
            }

            var olddata = existing.Clone();  //Cloning original for comparison

            _context.Entry(existing).CurrentValues.SetValues(jAWDAIncidentLevel);

            // Set metadata for tracking
            existing.OrderSequence = olddata.OrderSequence;
            existing.IsDelete = olddata.IsDelete;
            existing.CreatedDate = olddata.CreatedDate;
            existing.CreatedBy = olddata.CreatedBy;
            existing.ModifiedBy = jAWDAIncidentLevel.LoginUserId;
            existing.ModifiedDate = DateTime.Now;
            try
            {
                await _context.SaveChangesAsync();
                return existing;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(jAWDAIncidentLevel.ModuleId, jAWDAIncidentLevel.MenuId, "UpdateJAWDAIncidentLevel - Repository", ex.Message, ex.StackTrace, jAWDAIncidentLevel.LoginUserId);
                throw;
            }
        }
        public async Task<JAWDAIncidentLevel> DeleteJAWDAIncidentLevel(int JAWDALevelId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.JAWDAIncidentLevel
                .FirstOrDefaultAsync(u => u.JAWDALevelId == JAWDALevelId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteJAWDAIncidentLevel - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<JAWDAIncidentLevel>> ReorderJAWDAIncidentLevel(List<JAWDAIncidentLevel> jAWDAIncidentLevels)
        {
            try
            {
                foreach (var jAWDAIncidentLevel in jAWDAIncidentLevels)
                {
                    var existing = await _context.JAWDAIncidentLevel.FindAsync(jAWDAIncidentLevel.JAWDALevelId);

                    if (existing != null)
                    {

                        existing.OrderSequence = jAWDAIncidentLevel.OrderSequence;
                        existing.ModifiedBy = jAWDAIncidentLevel.LoginUserId;
                        existing.ModifiedDate = DateTime.Now;
                    }
                }

                await _context.SaveChangesAsync();
                return jAWDAIncidentLevels;
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Repository", ex.Message, ex.StackTrace, categoryAffected.LoginUserId);
                throw;
            }
        }
        #endregion

        #region Clinical and non clinical
        public async Task<PaginatedResponse<IM_ClinicalNonClinicalDefinition>> GetClinicalNonClinicalDefinition(CNCParams cNCParams)
        {
            try
            {
                var query = _context.ClinicalNonClinicalDefinition.AsQueryable();


                var resultQuery = from IN in query
                                  join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where CB.IsDelete == false && CB.ActiveStatus == "Active" && IN.IsDelete==false
                                  select new IM_ClinicalNonClinicalDefinition
                                  {
                                      DefinitionId=IN.DefinitionId,
                                      ClinicalDefinition=IN.ClinicalDefinition,
                                      NonClinicalDefinition=IN.NonClinicalDefinition,

                                      CreatedByName = CB.UserName,
                                      CreatedDate = IN.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = IN.ModifiedDate

                                  };

                var totalRecords = await resultQuery.CountAsync();



                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IM_ClinicalNonClinicalDefinition>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IM_ClinicalNonClinicalDefinition>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)cNCParams.PageSize);

                List<IM_ClinicalNonClinicalDefinition> paginatedRecords;
                if (cNCParams.PageIndex == -1)
                {
                    // Fetch all records in one page
                    paginatedRecords = await resultQuery.ToListAsync();
                }
                else
                {
                    // Fetch the paginated records
                     paginatedRecords = await resultQuery
                    .Skip((cNCParams.PageIndex - 1) * cNCParams.PageSize)
                    .Take(cNCParams.PageSize)
                    .ToListAsync();
                }
                return new PaginatedResponse<IM_ClinicalNonClinicalDefinition>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(cNCParams.ModuleId, cNCParams.MenuId, "GetClinicalNonClinicalDefinition", ex.Message, ex.StackTrace, cNCParams.LoginUserId);
                throw;
            }
        }
        public async Task<IM_ClinicalNonClinicalDefinition> SubmitClinicalNonClinicalDefinition(IM_ClinicalNonClinicalDefinition clinicalNonClinicalDefinition)
        {
            var existing = await _context.ClinicalNonClinicalDefinition.FindAsync(clinicalNonClinicalDefinition.DefinitionId);

            if (existing == null)
            {
                clinicalNonClinicalDefinition.CreatedDate = DateTime.Now;
                clinicalNonClinicalDefinition.CreatedBy = clinicalNonClinicalDefinition.LoginUserId;

                await _context.ClinicalNonClinicalDefinition.AddAsync(clinicalNonClinicalDefinition);

                try
                {
                    await _context.SaveChangesAsync();
                    return clinicalNonClinicalDefinition;
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    await _errorLogService.LogErrorAsync(clinicalNonClinicalDefinition.ModuleId, clinicalNonClinicalDefinition.MenuId, "SubmitClinicalNonClinicalDefinition - Repository", ex.Message, ex.StackTrace, clinicalNonClinicalDefinition.LoginUserId);
                    throw;
                }
            }
            var olddata = existing.Clone();  //Cloning original for comparison

            _context.Entry(existing).CurrentValues.SetValues(clinicalNonClinicalDefinition);

            // Set metadata for tracking

            existing.CreatedDate = olddata.CreatedDate;
            existing.CreatedBy = olddata.CreatedBy;
            existing.ModifiedBy = clinicalNonClinicalDefinition.LoginUserId;
            existing.ModifiedDate = DateTime.Now;
            try
            {
                await _context.SaveChangesAsync();
                return existing;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(clinicalNonClinicalDefinition.ModuleId, clinicalNonClinicalDefinition.MenuId, "SubmitClinicalNonClinicalDefinition - Repository", ex.Message, ex.StackTrace, clinicalNonClinicalDefinition.LoginUserId);
                throw;
            }
        }
        #endregion

        #region Report Customize
        public async Task<PaginatedResponse<CommonListOfValues>> GetReportCustomize(CommonValuesParams commonValuesParams)
        {
            try
            {
                var query = _context.CommonListOfValues.AsQueryable();


                var resultQuery = from IN in query
                                  join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where CB.IsDelete == false && CB.ActiveStatus == "Active" && IN.IsDelete == false
                                  && IN.ListGroupKey== "ReportCustomize"
                                  select new CommonListOfValues
                                  {
                                      ListOfValueId = IN.ListOfValueId,
                                      ListGroupKey = IN.ListGroupKey,
                                      ListOfValue = IN.ListOfValue,
                                      OrderSequence=IN.OrderSequence,
                                      IsEnabled=IN.IsEnabled,
                                      IsDelete=IN.IsDelete,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = IN.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = IN.ModifiedDate

                                  };

                var totalRecords = await resultQuery.CountAsync();



                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<CommonListOfValues>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<CommonListOfValues>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)commonValuesParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((commonValuesParams.PageIndex - 1) * commonValuesParams.PageSize)
                    .Take(commonValuesParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<CommonListOfValues>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(commonValuesParams.ModuleId, commonValuesParams.MenuId, "GetReportCustomize", ex.Message, ex.StackTrace, commonValuesParams.LoginUserId);
                throw;
            }
        }
        public async Task<List<CommonListOfValues>> SubmitReportCustomize(string listGroupKey, List<CommonListOfValues> updatedValues, int loginUserId, int moduleId, int menuId)
        {
            var existingRecords = await _context.CommonListOfValues
                                                .Where(x => x.ListGroupKey == listGroupKey)
                                                .ToListAsync();

            if (!existingRecords.Any())
            {
                throw new InvalidOperationException($"No records found for ListGroupKey: {listGroupKey}");
            }

            // Clone existing records for change tracking
            var oldData = existingRecords.Select(x => x.Clone()).ToList();

            foreach (var existing in existingRecords)
            {
                var updatedRecord = updatedValues.FirstOrDefault(x => x.ListOfValueId == existing.ListOfValueId);
                if (updatedRecord != null)
                {
                    _context.Entry(existing).CurrentValues.SetValues(updatedRecord);

                    // Preserve immutable fields
                    existing.ListGroupKey = oldData.First(x => x.ListOfValueId == existing.ListOfValueId).ListGroupKey;
                    existing.ListOfValue = oldData.First(x => x.ListOfValueId == existing.ListOfValueId).ListOfValue;
                    existing.OrderSequence = oldData.First(x => x.ListOfValueId == existing.ListOfValueId).OrderSequence;
                    existing.IsDelete = oldData.First(x => x.ListOfValueId == existing.ListOfValueId).IsDelete;
                    existing.CreatedDate = oldData.First(x => x.ListOfValueId == existing.ListOfValueId).CreatedDate;
                    existing.CreatedBy = oldData.First(x => x.ListOfValueId == existing.ListOfValueId).CreatedBy;
                    
                    // Update metadata fields
                    existing.ModifiedBy = loginUserId;
                    existing.ModifiedDate = DateTime.Now;
                }
            }

            await _context.SaveChangesAsync();
            return existingRecords;
        }
        #endregion

        #region Detail Definition
        public async Task<List<PopupData>> GetIncidentTypeDefinition(long LoginUserId, int moduleId, int menuId, long FacilityId)
        {
            try
            {

                var incidentType = await (from IN in _context.IncidentType
                                          where IN.IsDelete == false && IN.FacilityId == FacilityId
                                          orderby IN.OrderSequence
                                          select new PopupData
                                          {
                                              Type = IN.IncidentTypeName,
                                              Definition = IN.TypeDefinition
                                          }).ToListAsync();

                return incidentType;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetIncidentTypeDefinition", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<List<PopupData>> GetHarmLevelDefinition(long LoginUserId, int moduleId, int menuId, long FacilityId)
        {
            try
            {

                var harmLevel = await (from IN in _context.IncidentHarmLevel
                                          where IN.IsDelete == false && IN.FacilityId == FacilityId
                                       orderby IN.OrderSequence
                                       select new PopupData
                                          {
                                              Type = IN.IncidentHarmLevel,
                                              Definition = IN.HarmLevelDefinition
                                          }).ToListAsync();

                return harmLevel;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetHarmLevelDefinition", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<List<SentinelDefinition>> GetSentinelDefinition(long LoginUserId, int moduleId, int menuId, long FacilityId)
        {
            try
            {

                var sentinelDefinitions = await (from IN in _context.SentinelEvent
                                          where IN.IsDelete == false && IN.FacilityId == FacilityId
                                            select new SentinelDefinition
                                          {
                                              Definition = IN.SentinelDefinition,
                                              Exclusion = IN.Exclusion,
                                              Inclusion = IN.Inclusion
                                          }).ToListAsync();

                return sentinelDefinitions;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetSentinelDefinition", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        public async Task<List<PopupData>> GetClinicalDefinition(long LoginUserId, int moduleId, int menuId, long FacilityId)
        {
            try
            {

                var definitions = await (from IN in _context.ClinicalNonClinicalDefinition
                                          where IN.IsDelete == false && IN.FacilityId == FacilityId
                                          select new
                                          {
                                              IN.ClinicalDefinition,
                                              IN.NonClinicalDefinition
                                          }).FirstOrDefaultAsync();

                List<PopupData> clinicalDefinition = new List<PopupData>();

                clinicalDefinition.AddRange(new[]
                {
                    new PopupData { Type = "Clinical", Definition = definitions.ClinicalDefinition },
                    new PopupData { Type = "Non Clinical", Definition = definitions.NonClinicalDefinition }
                });


                return clinicalDefinition;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetClinicalDefinition", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        #endregion

        #region Sentinel
        public async Task<PaginatedResponse<SentinelEvent>> GetAllSentinelEvent(SentinelEventParams sentinelEventParams)
        {
            try
            {
                var query = _context.SentinelEvent.AsQueryable();


                var resultQuery = from SE in query
                                  join CB in _context.UserMaster on SE.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on SE.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where CB.IsDelete == false && CB.ActiveStatus == "Active" && SE.IsDelete == false
                                  select new SentinelEvent
                                  {
                                     SentinelEventId= SE.SentinelEventId,
                                     SentinelDefinition= SE.SentinelDefinition,
                                     Inclusion=SE.Inclusion,
                                     Exclusion=SE.Exclusion,
                                      IsDelete = SE.IsDelete,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = SE.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = SE.ModifiedDate

                                  };

                var totalRecords = await resultQuery.CountAsync();



                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<SentinelEvent>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<SentinelEvent>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)sentinelEventParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await resultQuery
                    .Skip((sentinelEventParams.PageIndex - 1) * sentinelEventParams.PageSize)
                    .Take(sentinelEventParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<SentinelEvent>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(sentinelEventParams.ModuleId, sentinelEventParams.MenuId, "GetAllSentinelEvent", ex.Message, ex.StackTrace, sentinelEventParams.LoginUserId);
                throw;
            }
        }
        #endregion

        #region Incident RCA Question
        public async Task<PaginatedResponse<IncidentRCAQuestions>> GetAllIncidentRCAQuestions(IncidentRCAQuestionsParams incidentRCAQuestionsParams)
        {
            try
            {
                var query = _context.IncidentRCAQuestions.AsQueryable();

                var filters = new List<Expression<Func<IncidentRCAQuestions, bool>>>
                {
                    c => c.IsDelete == false
                };
               
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }


                var resultQuery = from IN in query
                                  join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                  join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                  from MB in MBgroup.DefaultIfEmpty()
                                  where CB.IsDelete == false && CB.ActiveStatus == "Active"
                                  orderby IN.ModifiedDate descending
                                  select new IncidentRCAQuestions
                                  {
                                       RCAQuestionstId=IN.RCAQuestionstId,
                                       Questions=IN.Questions,
                                       QuestionsContent=IN.QuestionsContent,
                                      OrderSequence = IN.OrderSequence,
                                      CreatedByName = CB.UserName,
                                      CreatedDate = IN.CreatedDate,
                                      ModifiedByName = MB.UserName,
                                      ModifiedDate = IN.ModifiedDate,
                                      IsDelete = IN.IsDelete,

                                  };

                var totalRecords = await resultQuery.CountAsync();



                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<IncidentRCAQuestions>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<IncidentRCAQuestions>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentRCAQuestionsParams.PageSize);

                List<IncidentRCAQuestions> paginatedRecords;
                if (incidentRCAQuestionsParams.PageIndex == -1)
                {
                    // Fetch all records in one page
                    paginatedRecords = await resultQuery.ToListAsync();
                }
                else
                {
                    // Fetch the paginated records
                    paginatedRecords = await resultQuery
                   .Skip((incidentRCAQuestionsParams.PageIndex - 1) * incidentRCAQuestionsParams.PageSize)
                   .Take(incidentRCAQuestionsParams.PageSize)
                   .ToListAsync();
                }
                return new PaginatedResponse<IncidentRCAQuestions>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(incidentRCAQuestionsParams.ModuleId, incidentRCAQuestionsParams.MenuId, "GetAllIncidentRCAQuestions", ex.Message, ex.StackTrace, incidentRCAQuestionsParams.LoginUserId);
                throw;
            }
        }
        public async Task<object> GetIncidentRCAQuestionById(int RCAQuestionstId, long LoginUserId, int moduleId, int menuId)
        {
            try
            {

                var RCA = await (from IN in _context.IncidentRCAQuestions
                                          join CB in _context.UserMaster on IN.CreatedBy equals CB.UserId
                                          join MB in _context.UserMaster on IN.ModifiedBy equals MB.UserId into MBgroup
                                          from MB in MBgroup.DefaultIfEmpty()
                                          where IN.RCAQuestionstId == RCAQuestionstId && IN.IsDelete == false
                                          select new
                                          {
                                              IN.RCAQuestionstId,
                                              IN.Questions,
                                              IN.QuestionsContent,
                                              IN.OrderSequence,
                                              CreatedByName = CB.UserName,
                                              IN.CreatedDate,
                                              ModifiedByName = MB.UserName,
                                              IN.ModifiedDate,
                                              IN.IsDelete,

                                          }).FirstOrDefaultAsync();

                if (RCA == null)
                {
                    return null;
                }

                return RCA;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "GetIncidentRCAQuestionById", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<IncidentRCAQuestions>> CreateIncidentRCAQuestion(IncidentRCAQuestions incidentRCAQuestions)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var dataList = new List<IncidentRCAQuestions>();

                // Check for an existing record
                var existingRecord = await _context.IncidentRCAQuestions
                    .Where(x => x.IsDelete == false && x.Questions == incidentRCAQuestions.Questions)
                    .FirstOrDefaultAsync();

                if (existingRecord != null)
                {
                    throw new Exception("Exist");
                }

                // Calculate max order sequence
                var maxOrderSequence = await _context.IncidentRCAQuestions
                    .Where(x => x.IsDelete == false)
                    .MaxAsync(x => (int?)x.OrderSequence) ?? 0;

                // Create a new record
                var newdata = new IncidentRCAQuestions
                {
                    Questions = incidentRCAQuestions.Questions,
                    QuestionsContent = incidentRCAQuestions.QuestionsContent,
                    OrderSequence = maxOrderSequence + 1,
                    CreatedDate = DateTime.Now,
                    CreatedBy = incidentRCAQuestions.LoginUserId,
                    ModifiedDate = DateTime.Now,
                    ModifiedBy = incidentRCAQuestions.LoginUserId,
                    IsDelete = false
                };

                dataList.Add(newdata);

                // Add new record to the context
                _context.IncidentRCAQuestions.Add(newdata);
                await _context.SaveChangesAsync();

                // Commit the transaction
                await transaction.CommitAsync();

                return dataList;
            }
            catch (DbUpdateException ex)
            {
                // Rollback the transaction if an exception occurs
                await transaction.RollbackAsync();
                await _errorLogService.LogErrorAsync(incidentRCAQuestions.ModuleId, incidentRCAQuestions.MenuId, "CreateIncidentRCAQuestions - Repository", ex.Message, ex.StackTrace, incidentRCAQuestions.LoginUserId);
                throw;
            }
            catch (Exception ex)
            {
                // Rollback the transaction for any other exceptions
                await transaction.RollbackAsync();
                throw;
            }
        }
        public async Task<IncidentRCAQuestions> UpdateIncidentRCAQuestion(IncidentRCAQuestions incidentRCAQuestions)
        {
            var existing = await _context.IncidentRCAQuestions.FindAsync(incidentRCAQuestions.RCAQuestionstId);

            if (existing == null)
            {
                return null;
            }

            var existingRecord = await _context.IncidentRCAQuestions
                       .Where(x => x.IsDelete == false
                       && x.RCAQuestionstId != incidentRCAQuestions.RCAQuestionstId
                                   && x.Questions == incidentRCAQuestions.Questions)
                       .FirstOrDefaultAsync();

            if (existingRecord != null)
            {
                // Skip adding if record exists
                throw new Exception("Exist");
            }

            var olddata = existing.Clone();  //Cloning original for comparison

            _context.Entry(existing).CurrentValues.SetValues(incidentRCAQuestions);

            // Set metadata for tracking
            existing.OrderSequence = olddata.OrderSequence;
            existing.IsDelete = olddata.IsDelete;
            existing.CreatedDate = olddata.CreatedDate;
            existing.CreatedBy = olddata.CreatedBy;
            existing.ModifiedBy = incidentRCAQuestions.LoginUserId;
            existing.ModifiedDate = DateTime.Now;
            try
            {
                await _context.SaveChangesAsync();
                return existing;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(incidentRCAQuestions.ModuleId, incidentRCAQuestions.MenuId, "UpdateIncidentRCAQuestions - Repository", ex.Message, ex.StackTrace, incidentRCAQuestions.LoginUserId);
                throw;
            }
        }
        public async Task<IncidentRCAQuestions> DeleteIncidentRCAQuestion(int RCAQuestionstId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.IncidentRCAQuestions
                .FirstOrDefaultAsync(u => u.RCAQuestionstId == RCAQuestionstId && u.IsDelete == false);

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
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteIncidentRCAQuestion - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }
        public async Task<List<IncidentRCAQuestions>> ReorderIncidentRCAQuestion(List<IncidentRCAQuestions> incidentRCAQuestions)
        {
            try
            {
                foreach (var incidentRCAQuestion in incidentRCAQuestions)
                {
                    var existing = await _context.IncidentRCAQuestions.FindAsync(incidentRCAQuestion.RCAQuestionstId);

                    if (existing != null)
                    {

                        existing.OrderSequence = incidentRCAQuestion.OrderSequence;
                        existing.ModifiedBy = incidentRCAQuestion.LoginUserId;
                        existing.ModifiedDate = DateTime.Now;
                    }
                }

                await _context.SaveChangesAsync();
                return incidentRCAQuestions;
            }
            catch (Exception ex)
            {
                //await _errorLogService.LogErrorAsync(categoryAffected.ModuleId, categoryAffected.MenuId, "UpdateCategoryAffected - Repository", ex.Message, ex.StackTrace, categoryAffected.LoginUserId);
                throw;
            }
        }
        #endregion

        #region incident Search data access
        public async Task<List<IncidentSearchDataAccess>> SubmitIncidentSearchDataAccess(List<IncidentSearchDataAccess> updatedValues, int loginUserId, int moduleId, int menuId)
        {
            var existingRecords = await _context.IncidentSearchDataAccess
                                                .ToListAsync();

            if (!existingRecords.Any())
            {
                throw new InvalidOperationException($"No records found");
            }

            // Clone existing records for change tracking
            var oldData = existingRecords.Select(x => x.Clone()).ToList();

            foreach (var existing in existingRecords)
            {
                var updatedRecord = updatedValues.FirstOrDefault(x => x.IncidentSearchDataId == existing.IncidentSearchDataId);
                if (updatedRecord != null)
                {
                    _context.Entry(existing).CurrentValues.SetValues(updatedRecord);

                    // Preserve immutable fields
                    existing.UserAccessType = oldData.First(x => x.IncidentSearchDataId == existing.IncidentSearchDataId).UserAccessType;
                   // existing.DesignationId = oldData.First(x => x.IncidentSearchDataId == existing.IncidentSearchDataId).DesignationId;
                    //existing.UserId = oldData.First(x => x.IncidentSearchDataId == existing.IncidentSearchDataId).UserId;
                    existing.IsDelete = oldData.First(x => x.IncidentSearchDataId == existing.IncidentSearchDataId).IsDelete;
                    existing.CreatedDate = oldData.First(x => x.IncidentSearchDataId == existing.IncidentSearchDataId).CreatedDate;
                    existing.CreatedBy = oldData.First(x => x.IncidentSearchDataId == existing.IncidentSearchDataId).CreatedBy;

                    // Update metadata fields
                    existing.ModifiedBy = loginUserId;
                    existing.ModifiedDate = DateTime.Now;
                }
            }

            await _context.SaveChangesAsync();
            return existingRecords;
        }
        #endregion

        #region incident Closure TAT
        public async Task<List<IncidentClosureTAT>> SubmitIncidentClosureTAT(List<IncidentClosureTAT> updatedValues, int loginUserId, int moduleId, int menuId)
        {
            var existingRecords = await _context.IncidentClosureTAT
                                                .ToListAsync();

            if (!existingRecords.Any())
            {
                throw new InvalidOperationException($"No records found");
            }

            // Clone existing records for change tracking
            var oldData = existingRecords.Select(x => x.Clone()).ToList();

            foreach (var existing in existingRecords)
            {
                var updatedRecord = updatedValues.FirstOrDefault(x => x.IncidentClosureTATId == existing.IncidentClosureTATId);
                if (updatedRecord != null)
                {
                    _context.Entry(existing).CurrentValues.SetValues(updatedRecord);

                    // Preserve immutable fields
                    
                    // existing.DesignationId = oldData.First(x => x.IncidentSearchDataId == existing.IncidentSearchDataId).DesignationId;
                    //existing.UserId = oldData.First(x => x.IncidentSearchDataId == existing.IncidentSearchDataId).UserId;
                    existing.IsDelete = oldData.First(x => x.IncidentClosureTATId == existing.IncidentClosureTATId).IsDelete;
                    existing.CreatedDate = oldData.First(x => x.IncidentClosureTATId == existing.IncidentClosureTATId).CreatedDate;
                    existing.CreatedBy = oldData.First(x => x.IncidentClosureTATId == existing.IncidentClosureTATId).CreatedBy;

                    // Update metadata fields
                    existing.ModifiedBy = loginUserId;
                    existing.ModifiedDate = DateTime.Now;
                }
            }

            await _context.SaveChangesAsync();
            return existingRecords;
        }
        #endregion
    }
}
