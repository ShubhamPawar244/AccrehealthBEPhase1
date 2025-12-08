using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Controllers.Incident;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;

namespace WebAPI.Respository.Implementation.Incident
{
    public class IncidentDashboardRepo : IIncidentDashboardRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IConfiguration _configuration;
        private readonly IEventLogService _eventLogService;
        public IncidentDashboardRepo(AppDbContext context, IErrorLogService errorLogService, IConfiguration configuration, IEventLogService eventLogService)
        {
            _context = context;
            _configuration = configuration;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<object> PageLoadActionData(int ModuleId, int MenuId, long LoginUserId, int HeaderFacilityId)
        {
            try
            {
                IncidentDashboardReportParams incidentActionListParams = new IncidentDashboardReportParams();
                incidentActionListParams.HeaderFacility = HeaderFacilityId; incidentActionListParams.ModuleId = ModuleId; incidentActionListParams.MenuId = MenuId;
                incidentActionListParams.LoginUserId = Convert.ToInt32(LoginUserId);


                var facilityList = await (from F in _context.Facility
                                          join C in _context.Company on F.CompanyId equals C.CompanyId
                                          where F.IsDelete == false && F.FacilityId != 1 && F.IsActive == true
                                          select new
                                          {
                                              F.FacilityId,
                                              FacilityName = $"{C.CompanyName}-{F.FacilityName}",
                                              F.FacilityCode
                                          }).ToListAsync();
                var departmentList = await (from D in _context.DepartmentMaster
                                            where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                            select new
                                            {
                                                D.DepartmentId,
                                                D.DepartmentName
                                            }).ToListAsync();
                var incidentDetailList = await (from IS in _context.IncidentSubCategory
                                                join ID in _context.IncidentDetail
                                                    on IS.SubCategoryId equals ID.SubCategoryId into IncidentDetailsGroup
                                                from ID in IncidentDetailsGroup.DefaultIfEmpty() // Left join for IncidentDetail
                                                where IS.IsDelete == false && IS.FacilityId == HeaderFacilityId
                                                      && (ID == null || (ID.IsDelete == false && ID.FacilityId == HeaderFacilityId))
                                                select new
                                                {
                                                    IncidentDetailId = ID != null ? ID.IncidentDetailId : IS.SubCategoryId,
                                                    IncidentDetail = ID != null
                                                        ? IS.SubCategory + "/" + ID.IncidentDetail
                                                        : IS.SubCategory
                                                }).ToListAsync();

                var incidentTypeList = await (from D in _context.IncidentType
                                              where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                              select new
                                              {
                                                  D.IncidentTypeId,
                                                  D.IncidentTypeName
                                              }).ToListAsync();

                var personInvolvedList = new List<(string Name, string Code)>
                                            {
                                                ("Staff", "StaffInvolved"),
                                                ("Patient", "PatientInvolved"),
                                                ("Companion", "CompanionInvolved"),
                                                ("Visitor", "VisitorInvolved"),
                                                ("OutsourcedStaff", "OutSourcedStaffInvolved"),
                                                ("Others", "OthersInvolved")
                                            };

                var harmLevelList = await (from D in _context.IncidentHarmLevel
                                           where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                           select new
                                           {
                                               D.IncidentHarmLevelId,
                                               D.IncidentHarmLevel
                                           }).ToListAsync();

                var incidentRiskLevelList = await (from D in _context.IncidentRiskLevel
                                                   where D.IsDelete == false && D.FacilityId == HeaderFacilityId
                                                   select new
                                                   {
                                                       D.IncidentRiskLevelId,
                                                       D.IncidentRiskLevel
                                                   }).ToListAsync();

                var yearList = await (from D in _context.ReportIncident
                                      select new
                                      {
                                          Year = D.ReportingDateTime.Year
                                      })
                                     .Distinct()
                                     .ToListAsync();


                var response = new
                {

                    DepartmentList = departmentList,
                    FacilityList = facilityList,
                    HarmLevelList = harmLevelList,
                    IncidentRiskLevelList = incidentRiskLevelList,
                    YearList = yearList,
                    PersonInvolvedList = personInvolvedList,
                    IncidentTypeList = incidentTypeList,
                    IncidentDetailList = incidentDetailList
                };

                return Task.FromResult((object)response);
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }
        public async Task<object> GenerateIncidentDashBoardFilterReportasd(IncidentDashboardReportParams IncidentDashboardReportParams)
        {
            try
            {
                bool isFacilitySelected = !string.IsNullOrEmpty(IncidentDashboardReportParams.FacilityId);
                List<long> facilityIds = isFacilitySelected
                    ? IncidentDashboardReportParams.FacilityId.Split(',').Select(long.Parse).ToList()
                    : new List<long> { IncidentDashboardReportParams.HeaderFacility };

                var query = from D in _context.ReportIncident
                            join C in _context.IncidentType on D.IncidentTypeId equals C.IncidentTypeId
                            join E in _context.DepartmentMaster on D.DepartmentId equals E.DepartmentId
                            join H in _context.IncidentHarmLevel on D.IncidentHarmLevelId equals H.IncidentHarmLevelId
                            where D.IsDelete == false && facilityIds.Contains(D.FacilityId.Value)
                            select new
                            {
                                Report = D,
                                IncidentType = C,
                                Department = E,
                                HarmLevel = H
                            };

                if (!string.IsNullOrEmpty(IncidentDashboardReportParams.Year))
                {
                    int year = int.Parse(IncidentDashboardReportParams.Year);
                    query = query.Where(x => x.Report.IncidentDateTime.Year == year);
                }
                if (!string.IsNullOrEmpty(IncidentDashboardReportParams.IncidentTypeId))
                {
                    var incidentTypeIds = IncidentDashboardReportParams.IncidentTypeId.Split(',').Select(int.Parse).ToList();
                    query = query.Where(x => x.Report.IncidentTypeId.HasValue && incidentTypeIds.Contains(x.Report.IncidentTypeId.Value));
                }

                var facilityList = await (from D in _context.Facility
                                          join C in _context.Company on D.CompanyId equals C.CompanyId
                                          where D.IsDelete == false && D.IsActive == true && C.IsActive == true
                                          select new
                                          {
                                              D.FacilityCode,
                                              D.FacilityId,
                                              FacilityName = C.CompanyName + '-' + D.FacilityName
                                          }).ToListAsync();

                var incidentTypeData = await query
                                        .GroupBy(x => new { x.IncidentType.IncidentTypeId, x.IncidentType.IncidentTypeName })
                                        .Select(g => new
                                        {
                                            IncidentType = g.Key.IncidentTypeName,
                                            IncidentTypeId = g.Key.IncidentTypeId,
                                            Count = g.Count(),
                                            Facilities = g.GroupBy(x => x.Report.FacilityId)
                                                .Select(fg => new FacilityRecord // Use FacilityRecord instead of an anonymous type
                                                {
                                                    FacilityId = fg.Key,
                                                    RecordCount = fg.Count()
                                                }).ToList()
                                        })
                                        .ToListAsync();
                incidentTypeData.ForEach(item =>
                {
                    item.Facilities.ForEach(facility =>
                    {
                        facility.FacilityName = facilityList
                            .FirstOrDefault(f => f.FacilityId == facility.FacilityId)?.FacilityName ?? "";
                    });
                });

                var harmLevelData = await query
                    .GroupBy(x => new { x.Report.IncidentHarmLevelId, x.Report.IncidentHarmLevel })
                    .Select(g => new
                    {
                        HarmLevel = g.Key.IncidentHarmLevel,
                        HarmLevelId = g.Key.IncidentHarmLevelId,
                        Count = g.Count(),
                        Facilities = g.GroupBy(x => x.Report.FacilityId)
                                                .Select(fg => new FacilityRecord
                                                {
                                                    FacilityId = fg.Key,
                                                    RecordCount = fg.Count()
                                                }).ToList()
                    })
                    .ToListAsync();
                harmLevelData.ForEach(item =>
                {
                    item.Facilities.ForEach(facility =>
                    {
                        facility.FacilityName = facilityList
                            .FirstOrDefault(f => f.FacilityId == facility.FacilityId)?.FacilityName ?? "";
                    });
                });

                //var riskLevelData = await query
                //    .GroupBy(x => new { x.Report.IncidentRiskLevelId, x.Report.IncidentRiskLevel })
                //    .Select(g => new
                //    {
                //        RiskLevel = g.Key.IncidentRiskLevel,
                //        RiskLevelId = g.Key.IncidentRiskLevelId,
                //        Count = g.Count(),
                //        Facilities = g.GroupBy(x => x.Report.FacilityId)
                //            .Select(fg => new
                //            {
                //                FacilityId = fg.Key,
                //                FacilityName = facilityList.FirstOrDefault(f => f.FacilityId == fg.Key)?.FacilityName ?? "Unknown",
                //                IncidentRecordCount = fg.Count()
                //            }).ToList()
                //    })
                //    .ToListAsync();

                return new { IncidentTypeData = incidentTypeData, HarmLevelData = harmLevelData };
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public async Task<object> GenerateIncidentDashBoardFilterReport(IncidentDashboardReportParams IncidentDashboardReportParams)
        {
            try
            {
                bool isFacilitySelected = !string.IsNullOrEmpty(IncidentDashboardReportParams.FacilityId);
                List<long> facilityIds = isFacilitySelected
                    ? IncidentDashboardReportParams.FacilityId.Split(',').Select(long.Parse).ToList()
                    : new List<long> { IncidentDashboardReportParams.HeaderFacility };

                var query = from D in _context.ReportIncident
                            join C in _context.IncidentType on D.IncidentTypeId equals C.IncidentTypeId
                            join E in _context.DepartmentMaster on D.DepartmentId equals E.DepartmentId
                            join H in _context.IncidentHarmLevel on D.IncidentHarmLevelId equals H.IncidentHarmLevelId
                            join S in _context.IncidentStatus on D.IncidentStatusId equals S.IncidentStatusId into IncidentDetails
                            from id in IncidentDetails.DefaultIfEmpty()
                            join Cl in _context.IncidentClosure on D.IncidentId equals Cl.IncidentId into closuredetails
                            from cd in closuredetails.DefaultIfEmpty()
                            join Tat in _context.IncidentClosureTAT on cd.IncidentClosureTATId equals Tat.IncidentClosureTATId into tatDetails
                            from Tat in tatDetails.DefaultIfEmpty()  // Convert to LEFT JOIN
                            where D.IsDelete == false && facilityIds.Contains(D.FacilityId.Value)
                            select new
                            {
                                Report = D,
                                IncidentType = C,
                                Department = E,
                                HarmLevel = H,
                                FacilityId = D.FacilityId,
                                IncidentDateTime = D.IncidentDateTime,
                                IncidentStatus = id,
                                StaffInvolved = D.StaffInvolved,
                                PatientInvolved = D.PatientInvolved,
                                CompanionInvolved = D.CompanionInvolved,
                                VisitorInvolved = D.VisitorInvolved,
                                OutSourcedStaffInvolved = D.OutSourcedStaffInvolved,
                                OthersInvolved = D.OthersInvolved,
                                IncidentClosure = cd,
                                IncidentTat = Tat,
                                TimeDifference = (D.ReportingDateTime - D.IncidentDateTime).TotalHours
                            };


                if (!string.IsNullOrEmpty(IncidentDashboardReportParams.Year))
                {
                    var selectedYears = IncidentDashboardReportParams.Year.Split(',')
                              .Select(y => int.Parse(y.Trim())) // Convert to integers
                              .ToList();
                    query = query.Where(x => selectedYears.Contains(x.Report.IncidentDateTime.Year));
                }
                if (!string.IsNullOrEmpty(IncidentDashboardReportParams.IncidentTypeId))
                {
                    var incidentTypeIds = IncidentDashboardReportParams.IncidentTypeId.Split(',').Select(int.Parse).ToList();
                    query = query.Where(x => x.Report.IncidentTypeId.HasValue && incidentTypeIds.Contains(x.Report.IncidentTypeId.Value));
                }


                if (!string.IsNullOrEmpty(IncidentDashboardReportParams.IncidentDepartment))
                {
                    var departmentIds = IncidentDashboardReportParams.IncidentDepartment.Split(',')
                        .Select(int.Parse).ToList();
                    query = query.Where(x => departmentIds.Contains(x.Report.DepartmentId));
                }

                if (!string.IsNullOrEmpty(IncidentDashboardReportParams.HarmLevel))
                {
                    var harmLevelIds = IncidentDashboardReportParams.HarmLevel.Split(',')
                        .Select(int.Parse).ToList();
                    query = query.Where(x => x.Report.IncidentHarmLevelId.HasValue &&
                                             harmLevelIds.Contains(x.Report.IncidentHarmLevelId.Value));
                }

                if (!string.IsNullOrEmpty(IncidentDashboardReportParams.IncidentDetail))
                {
                    var incidentDetailids = IncidentDashboardReportParams.IncidentDetail.Split(',')
                        .Select(int.Parse).ToList();
                    query = query.Where(x => x.Report.IncidentDetailId.HasValue &&
                                             incidentDetailids.Contains(x.Report.IncidentDetailId.Value));
                }

                if (!string.IsNullOrEmpty(IncidentDashboardReportParams.IncidentRiskLevel))
                {
                    var riskLevelIds = IncidentDashboardReportParams.IncidentRiskLevel.Split(',')
                        .Select(int.Parse).ToList();
                    query = query.Where(x => x.IncidentClosure.IncidentRiskLevelId.HasValue &&
                                             riskLevelIds.Contains(x.IncidentClosure.IncidentRiskLevelId.Value));
                }

                if (!string.IsNullOrEmpty(IncidentDashboardReportParams.PersonInvoled))
                {
                    var personTypes = IncidentDashboardReportParams.PersonInvoled.Split(',').ToList();

                    query = query.Where(x =>
                        (personTypes.Contains("Staff") && x.StaffInvolved) ||
                        (personTypes.Contains("Patient") && x.PatientInvolved) ||
                        (personTypes.Contains("Visitor") && x.VisitorInvolved) ||
                        (personTypes.Contains("Companion") && x.CompanionInvolved) ||
                        (personTypes.Contains("Outsourced Staff") && x.OutSourcedStaffInvolved) ||
                        (personTypes.Contains("Others") && x.OthersInvolved)
                    );
                }
                if (IncidentDashboardReportParams.IncidentDateFrom.HasValue &&
                    IncidentDashboardReportParams.IncidentDateTo.HasValue)
                {
                    DateTime fromDate = IncidentDashboardReportParams.IncidentDateFrom.Value;
                    DateTime toDate = IncidentDashboardReportParams.IncidentDateTo.Value.AddDays(1).AddTicks(-1); // Set to end of day

                    query = query.Where(x => x.Report.IncidentDateTime >= fromDate &&
                                             x.Report.IncidentDateTime <= toDate);
                }
                var facilityList = await (from D in _context.Facility
                                          join C in _context.Company on D.CompanyId equals C.CompanyId
                                          where D.IsDelete == false && D.IsActive == true && C.IsActive == true
                                          select new
                                          {
                                              D.FacilityCode,
                                              D.FacilityId,
                                              FacilityName = C.CompanyName + " - " + D.FacilityName
                                          }).ToListAsync();


                var incidentTypeData = await query
                    .GroupBy(x => new { x.IncidentType.IncidentTypeId, x.IncidentType.IncidentTypeName })
                    .Select(g => new
                    {
                        IncidentType = g.Key.IncidentTypeName,
                        IncidentTypeId = g.Key.IncidentTypeId,
                        Count = g.Count(),
                        Facilities = g.GroupBy(x => x.FacilityId)
                            .Select(fg => new FacilityRecord
                            {
                                FacilityId = fg.Key,
                                RecordCount = fg.Count()
                            }).ToList()
                    }).ToListAsync();


                var harmLevelData = await query
                    .GroupBy(x => new { x.Report.IncidentHarmLevelId, x.Report.IncidentHarmLevel })
                    .Select(g => new
                    {
                        HarmLevel = g.Key.IncidentHarmLevel,
                        HarmLevelId = g.Key.IncidentHarmLevelId,
                        Count = g.Count(),
                        Facilities = g.GroupBy(x => x.FacilityId)
                            .Select(fg => new FacilityRecord
                            {
                                FacilityId = fg.Key,
                                RecordCount = fg.Count()
                            }).ToList()
                    }).ToListAsync();

                var riskleveldetails = from qa in query
                                       join ia in _context.IncidentRiskLevel on qa.IncidentClosure.IncidentRiskLevelId equals ia.IncidentRiskLevelId
                                       where ia.IsDelete == false
                                       select new
                                       {
                                           ia.IncidentRiskLevelId,
                                           ia.IncidentRiskLevel,
                                           qa.Report.IncidentId,
                                           qa.Report.FacilityId
                                       };

                var incidentrisklevel = await riskleveldetails
                                        .GroupBy(x => new { x.IncidentRiskLevelId, x.IncidentRiskLevel })
                                        .Select(g => new
                                        {
                                            risklevel = g.Key.IncidentRiskLevel,
                                            risklevelid = g.Key.IncidentRiskLevelId,
                                            Count = g.Count(),
                                            Facilities = g.GroupBy(x => x.FacilityId)
                                                .Select(fg => new FacilityRecord
                                                {
                                                    FacilityId = fg.Key,
                                                    RecordCount = fg.Count()
                                                }).ToList()
                                        }).ToListAsync();



                var IncidentOccuringDepartment = await query
                                        .GroupBy(x => new { x.Report.DepartmentId, x.Department.DepartmentName })
                                        .Select(g => new
                                        {
                                            DepartmentId = g.Key.DepartmentId,
                                            DepartmentName = g.Key.DepartmentName,
                                            Count = g.Count(),
                                            Facilities = g.GroupBy(x => x.FacilityId)
                                                        .Select(fg => new FacilityRecord
                                                        {
                                                            FacilityId = fg.Key,
                                                            RecordCount = fg.Count()
                                                        }).ToList()

                                        }).ToListAsync();

                var mainfactorquery = await (from inc in query
                                             join cf in _context.IncidentClosure_ContributingFactor on inc.IncidentClosure.IncidentClosureId equals cf.IncidentClosureId into cfDetails
                                             from cfData in cfDetails.DefaultIfEmpty()
                                             join f in _context.ContributingFactor on cfData.MainFactorId equals f.MainFactorId
                                             select new
                                             {
                                                 inc.Report,
                                                 inc.IncidentType,
                                                 inc.Department,
                                                 inc.FacilityId,
                                                 inc.IncidentDateTime,
                                                 inc.IncidentClosure,
                                                 MainFactorId = cfData != null ? cfData.MainFactorId : (int?)null,
                                                 MainFactor = f.MainFactor,
                                             }).ToListAsync();


                var Subfactorquery = await (from inc in query
                                            join cf in _context.IncidentClosure_ContributingFactor on inc.IncidentClosure.IncidentClosureId equals cf.IncidentClosureId into cfDetails
                                            from cfData in cfDetails.DefaultIfEmpty()
                                            join f in _context.ContributingSubFactor on cfData.SubFactorId equals f.SubFactorId
                                            select new
                                            {
                                                inc.Report,
                                                inc.IncidentType,
                                                inc.Department,
                                                inc.FacilityId,
                                                inc.IncidentDateTime,
                                                inc.IncidentClosure,
                                                SubFactorId = cfData != null ? cfData.SubFactorId : (int?)null,
                                                Subfactor = f.ContributingSubFactor,
                                            }).ToListAsync();

                var mainFactorGraphData = mainfactorquery
                                            .Where(x => x.MainFactorId.HasValue)
                                            .GroupBy(x => new { x.MainFactorId, x.MainFactor })
                                            .Select(g => new
                                            {
                                                MainFactorId = g.Key.MainFactorId,
                                                MainFactorName = g.Key.MainFactor,
                                                Count = g.Count(),
                                                Facilities = g.GroupBy(x => x.FacilityId)
                                                    .Select(fg => new FacilityRecord
                                                    {
                                                        FacilityId = fg.Key,
                                                        RecordCount = fg.Count()
                                                    }).ToList()
                                            }).ToList();
                var subFactorGraphData = Subfactorquery
                                           .Where(x => x.SubFactorId.HasValue)
                                           .GroupBy(x => new { x.SubFactorId, x.Subfactor })
                                           .Select(g => new
                                           {
                                               SubFactorId = g.Key.SubFactorId,
                                               SubFactorName = g.Key.Subfactor,
                                               Count = g.Count(),
                                               Facilities = g.GroupBy(x => x.FacilityId)
                                                   .Select(fg => new FacilityRecord
                                                   {
                                                       FacilityId = fg.Key,
                                                       RecordCount = fg.Count()
                                                   }).ToList()
                                           }).ToList();

                var IncidentContributingFactor = await _context.ContributingFactor
                                       .GroupBy(x => new { x.ContributingFactorCode, x.ContributingFactor })
                                       .Select(g => new
                                       {
                                           ContributingFactorCode = g.Key.ContributingFactorCode,
                                           ContributingFactor = g.Key.ContributingFactor,
                                           Count = g.Count(),
                                           Facilities = g.GroupBy(x => x.FacilityId)
                                                       .Select(fg => new FacilityRecord
                                                       {
                                                           FacilityId = fg.Key,
                                                           RecordCount = fg.Count()
                                                       }).ToList()

                                       }).ToListAsync();

                var incidentByStatus = await query
                    .GroupBy(x => new { x.IncidentStatus.IncidentStatusId, x.IncidentStatus.IncidentStatus })
                    .Select(g => new
                    {
                        StatusId = g.Key.IncidentStatusId,
                        IncidentStatus = g.Key.IncidentStatus,
                        Count = g.Count(),
                        Facilities = g.GroupBy(x => x.FacilityId)
                            .Select(fg => new FacilityRecord
                            {
                                FacilityId = fg.Key,
                                RecordCount = fg.Count()
                            }).ToList()
                    }).ToListAsync();

                var incidentData = await query
                    .Select(x => new
                    {
                        IncidentDateTime = x.Report.IncidentDateTime,
                        FacilityId = x.Report.FacilityId,
                        PatientInvolved = x.Report.PatientInvolved,
                        OutSourcedStaffInvolved = x.Report.OutSourcedStaffInvolved,
                        OthersInvolved = x.Report.OthersInvolved,
                        StaffInvolved = x.Report.StaffInvolved,
                        VisitorInvolved = x.Report.VisitorInvolved,
                        CompanionInvolved = x.Report.CompanionInvolved
                    })
                    .ToListAsync();

                var facilityGroup = query
                                .GroupBy(x => new { x.FacilityId, ClosureTATCategory = x.IncidentClosure.ClosureTATDays <= 60 ? "<=60 Closure TAT Days" : ">60 Closure TAT Days" })
                                .Select(g => new
                                {
                                    g.Key.FacilityId,
                                    g.Key.ClosureTATCategory,
                                    RecordCount = g.Count()
                                })
                                .ToList();

                var incidentClosureTATReport = facilityGroup
                    .GroupBy(x => x.ClosureTATCategory)
                    .Select(g => new
                    {
                        TATCategory = g.Key,
                        Count = g.Sum(x => x.RecordCount),
                        Facilities = g.Select(f => new FacilityRecord
                        {
                            FacilityId = f.FacilityId,
                            RecordCount = f.RecordCount
                        }).ToList()
                    })
                    .OrderBy(x => x.TATCategory)
                    .ToList();

                var facilityLookup = facilityList.ToDictionary(f => f.FacilityId, f => f.FacilityName);

                var personInvolvedData = incidentData
                                             .GroupBy(x => x.FacilityId)
                                             .Select(g => new
                                             {
                                                 FacilityId = g.Key,
                                                 Facilities = new List<FacilityRecord>
                                                 {
                                                    new FacilityRecord
                                                    {
                                                        FacilityId = g.Key,
                                                      FacilityName = facilityLookup.ContainsKey(g.Key ?? 0) ? facilityLookup[g.Key ?? 0] : "Unknown Facility",
                                                        RecordCount = g.Count(), // Total incidents for this facility
                                                        PersonTypes = g.SelectMany(x => new List<PersonTypeRecord>
                                                        {
                                                            x.StaffInvolved ? new PersonTypeRecord { PersonType = "Staff", Count = 1 } : null,
                                                            x.PatientInvolved ? new PersonTypeRecord { PersonType = "Patient", Count = 1 } : null,
                                                            x.CompanionInvolved ? new PersonTypeRecord { PersonType = "Companion(S)", Count = 1 } : null,
                                                            x.VisitorInvolved ? new PersonTypeRecord { PersonType = "Visitor", Count = 1 } : null,
                                                            x.OutSourcedStaffInvolved ? new PersonTypeRecord { PersonType = "Outsourced Staff", Count = 1 } : null,
                                                            (!x.StaffInvolved && !x.PatientInvolved && !x.CompanionInvolved &&
                                                             !x.VisitorInvolved && !x.OutSourcedStaffInvolved) ?
                                                                new PersonTypeRecord { PersonType = "Others", Count = 1 } : null
                                                        })
                                                        .Where(x => x != null) // Remove null entries
                                                        .GroupBy(x => x.PersonType)
                                                        .Select(grp => new PersonTypeRecord
                                                        {
                                                            PersonType = grp.Key,
                                                            Count = grp.Sum(x => x.Count)
                                                        })
                                                        .ToList()
                                                    }
                                                 }
                                             })
                                             .OrderBy(x => x.FacilityId)
                                             .ToList();


                var incidentOccurrenceTime = incidentData
                                                 .GroupBy(x =>
                                                     x.IncidentDateTime.Hour >= 7 && x.IncidentDateTime.Hour < 15 ? "07:00 - 14:59" :
                                                     x.IncidentDateTime.Hour >= 15 && x.IncidentDateTime.Hour < 19 ? "15:00 - 18:59" :
                                                     "19:00 - 06:59"
                                                 )
                                                 .Select(g => new
                                                 {
                                                     TimeInterval = g.Key,
                                                     Count = g.Count(),
                                                     Facilities = g.GroupBy(x => x.FacilityId)
                                                         .Select(fg => new FacilityRecord
                                                         {
                                                             FacilityId = fg.Key,
                                                             RecordCount = fg.Count()
                                                         }).ToList()
                                                 })
                                                 .ToList();

                var Top20IncidentDetails = await query
                    .GroupBy(x => new { x.Report.IncidentDetailId, x.Report.IncidentDetail })
                    .Select(g => new
                    {
                        IncidentDetailId = g.Key.IncidentDetailId,
                        IncidentDetail = g.Key.IncidentDetail,
                        Count = g.Count(),
                        Facilities = g.GroupBy(x => x.FacilityId)
                            .Select(fg => new FacilityRecord
                            {
                                FacilityId = fg.Key,
                                RecordCount = fg.Count()
                            }).ToList()
                    })
                    .OrderByDescending(x => x.Count)
                    .Take(20)
                    .ToListAsync();

                var dayWiseIncident = incidentData
                    .GroupBy(x => x.IncidentDateTime.DayOfWeek)
                    .Select(g => new
                    {
                        Day = g.Key.ToString(),
                        Count = g.Count(),
                        Facilities = g.GroupBy(x => x.FacilityId)
                            .Select(fg => new FacilityRecord
                            {
                                FacilityId = fg.Key,
                                RecordCount = fg.Count()
                            }).ToList()
                    })
                    .OrderBy(x => (int)Enum.Parse(typeof(DayOfWeek), x.Day))
                    .ToList();

                var actionDetails = from ca in _context.IncidentClosure_Actions
                                    join ia in _context.IncidentAction
                                        on ca.IncidentClosureId equals ia.IncidentClosureId into iaGroup
                                    from ia in iaGroup.DefaultIfEmpty()
                                    join ic in _context.IncidentClosure
                                        on ca.IncidentClosureId equals ic.IncidentClosureId
                                    join ri in query
                                        on ic.IncidentId equals ri.Report.IncidentId into riGroup
                                    from ra in riGroup.DefaultIfEmpty()
                                    where ra.Report.IsDelete == false && facilityIds.Contains(ra.Report.FacilityId.Value)
                                    select new
                                    {
                                        ca.ClosureActionId,
                                        ca.IncidentClosureId,
                                        ca.TargetDate,
                                        ia.ActionStatus,
                                        ia.ApprovalStatus,
                                        ia.ApprovedDate,
                                        ra.Report.FacilityId
                                    };

                var ActionClosure = actionDetails
                    .GroupBy(ad => new { ad.IncidentClosureId, ad.FacilityId })
                    .Select(g => new
                    {
                        Facilities = g.GroupBy(x => x.FacilityId)
                            .Select(fg => new FacilityRecord
                            {
                                FacilityId = fg.Key,
                                RecordCount = fg.Count()
                            }).ToList(),

                        TotalCount = g.Count(),

                        // NotClosedCount: Includes both NULL ActionStatus and "Pending" ActionStatus
                        NotClosedCount = g.Count(ad => ad.ActionStatus == null || ad.ActionStatus == "Pending"),

                        // Approval Pending Count
                        ApprovalPendingCount = g.Count(ad => ad.ApprovalStatus == "Pending"),

                        // Closed On Time Count
                        ClosedOnTimeCount = g.Count(ad => ad.ApprovalStatus == "Completed" && ad.ApprovedDate <= ad.TargetDate),

                        // Not Closed On Time Count
                        NotClosedOnTimeCount = g.Count(ad => ad.ApprovalStatus == "Completed" && ad.ApprovedDate > ad.TargetDate)
                    })
                    .ToList();


                var queryResult = await query.ToListAsync(); // Fetch data from the database first

                var reportingTimeData = queryResult
                    .GroupBy(x => x.TimeDifference <= 24)
                    .Select(g => new
                    {
                        Category = g.Key ? "<=24 Hours" : ">24 Hours",
                        Count = g.Count(),
                        Facilities = g.GroupBy(x => x.FacilityId)
                                      .Select(fg => new FacilityRecord
                                      {
                                          FacilityId = fg.Key,
                                          RecordCount = fg.Count()
                                      }).ToList()
                    })
                    .ToList();

                void AssignFacilityNames(dynamic data)
                {
                    foreach (var item in data)
                    {
                        foreach (var facility in item.Facilities)
                        {
                            facility.FacilityName = facilityList
                                .FirstOrDefault(f => f.FacilityId == facility.FacilityId)?.FacilityName ?? "";
                        }
                    }
                }

                AssignFacilityNames(incidentTypeData);
                AssignFacilityNames(harmLevelData);
                AssignFacilityNames(personInvolvedData);
                AssignFacilityNames(incidentByStatus);
                AssignFacilityNames(incidentOccurrenceTime);
                AssignFacilityNames(dayWiseIncident);
                AssignFacilityNames(Top20IncidentDetails);
                AssignFacilityNames(IncidentOccuringDepartment);
                AssignFacilityNames(mainFactorGraphData);
                AssignFacilityNames(subFactorGraphData);
                AssignFacilityNames(ActionClosure);
                AssignFacilityNames(reportingTimeData);
                AssignFacilityNames(incidentrisklevel);
                AssignFacilityNames(incidentClosureTATReport);

                return new
                {
                    IncidentTypeData = incidentTypeData,
                    HarmLevelData = harmLevelData,
                    PersonInvolved = personInvolvedData,
                    IncidentByStatus = incidentByStatus,
                    IncidentOccurrenceTime = incidentOccurrenceTime,
                    DayWiseIncident = dayWiseIncident,
                    Top20IncidentDetails = Top20IncidentDetails,
                    IncidentOccuringDepartments = IncidentOccuringDepartment,
                    IncidentContributingMainFactor = mainFactorGraphData,
                    IncidentContributingSubFactor = subFactorGraphData,
                    IncidentActionClosure = ActionClosure,
                    IncidentReportingTAT = reportingTimeData,
                    Incidentrisklevel = incidentrisklevel,
                    IncidentClosureTATReport = incidentClosureTATReport
                };
            }
            catch (Exception ex)
            {
                throw ex; // Consider logging instead
            }
        }



        public async Task<PaginatedResponse<Dictionary<string, object>>> GetIncidentDetailssss(IncidentDashboardReportParams incidentDashboardReportParams)
        {
            try
            {
                var query = from D in _context.ReportIncident
                            join C in _context.IncidentType on D.IncidentTypeId equals C.IncidentTypeId
                            join E in _context.DepartmentMaster on D.DepartmentId equals E.DepartmentId into DeptJoin
                            from E in DeptJoin.DefaultIfEmpty()
                            join H in _context.IncidentHarmLevel on D.IncidentHarmLevelId equals H.IncidentHarmLevelId into HarmJoin
                            from H in HarmJoin.DefaultIfEmpty()
                            join Cl in _context.IncidentClosure on D.IncidentId equals Cl.IncidentId into ClosureJoin
                            from Cl in ClosureJoin.DefaultIfEmpty()
                            join S in _context.IncidentStatus on D.IncidentStatusId equals S.IncidentStatusId
                            where D.IsDelete == false && E.IsDelete == false
                            select new
                            {
                                Report = D,
                                IncidentType = C,
                                Department = E,
                                HarmLevel = H,
                                IncidentClosure = Cl,
                                IncidentStatus = S


                            };

                bool isFacilitySelected = !string.IsNullOrEmpty(incidentDashboardReportParams.FacilityId);
                List<long> facilityIds = isFacilitySelected
                    ? incidentDashboardReportParams.FacilityId.Split(',').Select(long.Parse).ToList()
                    : new List<long> { incidentDashboardReportParams.HeaderFacility };

                if (isFacilitySelected)
                {
                    query = query.Where(x => facilityIds.Contains(x.Report.FacilityId.Value));
                }

                var facilityList = await (from D in _context.Facility
                                          join C in _context.Company on D.CompanyId equals C.CompanyId
                                          where D.IsDelete == false && D.IsActive == true && C.IsActive == true
                                          select new
                                          {
                                              D.FacilityCode,
                                              D.FacilityId,
                                              FacilityName = C.CompanyName + " - " + D.FacilityName
                                          }).ToListAsync();

                if (!string.IsNullOrEmpty(incidentDashboardReportParams.Year))
                {
                    var selectedYears = incidentDashboardReportParams.Year.Split(',')
                                .Select(y => int.Parse(y.Trim())) // Convert to integers
                                .ToList();
                    query = query.Where(x => selectedYears.Contains(x.Report.IncidentDateTime.Year));
                }

                if (!string.IsNullOrEmpty(incidentDashboardReportParams.IncidentTypeId))
                {
                    query = query.Where(x => Convert.ToUInt32(incidentDashboardReportParams.IncidentTypeId) == x.IncidentType.IncidentTypeId);
                }
                if (!string.IsNullOrEmpty(incidentDashboardReportParams.HarmLevel))
                {
                    query = query.Where(x => x.Report.IncidentHarmLevel == incidentDashboardReportParams.HarmLevel);
                }
                if (!string.IsNullOrEmpty(incidentDashboardReportParams.IncidentDetail))
                {
                    query = query.Where(x => x.Report.IncidentDetailId == Convert.ToInt32(incidentDashboardReportParams.IncidentDetail));
                }
                if (!string.IsNullOrEmpty(incidentDashboardReportParams.IncidentRiskLevel))
                {
                    query = query.Join(
                                _context.IncidentRiskLevel.Where(ia => !ia.IsDelete),
                                qa => qa.IncidentClosure.IncidentRiskLevelId,
                                ia => ia.IncidentRiskLevelId,
                                (qa, ia) => new { qa, ia })
                           .Where(x => x.ia.IncidentRiskLevelId == Convert.ToInt32(incidentDashboardReportParams.IncidentRiskLevel))
                           .Select(x => x.qa);
                }
                if (incidentDashboardReportParams.IncidentDateFrom.HasValue &&
                                        incidentDashboardReportParams.IncidentDateTo.HasValue)
                {
                    DateTime fromDate = incidentDashboardReportParams.IncidentDateFrom.Value;
                    DateTime toDate = incidentDashboardReportParams.IncidentDateTo.Value.AddDays(1).AddTicks(-1); // Set to end of day

                    query = query.Where(x => x.Report.IncidentDateTime >= fromDate &&
                                             x.Report.IncidentDateTime <= toDate);
                }


                if (!string.IsNullOrEmpty(incidentDashboardReportParams.CustomProperty) && !string.IsNullOrEmpty(incidentDashboardReportParams.SelectedGraphType))
                {
                    switch (incidentDashboardReportParams.SelectedGraphType)
                    {
                        case "IncidentType":
                            query = query.Where(x => x.IncidentType.IncidentTypeId == Convert.ToInt32(incidentDashboardReportParams.CustomProperty));
                            break;

                        case "HarmLevel":
                            query = query.Where(x => x.Report.IncidentHarmLevelId == Convert.ToInt32(incidentDashboardReportParams.CustomProperty));
                            break;

                        case "IncidentDetail":
                            query = query.Where(x => x.Report.IncidentDetailId == Convert.ToInt32(incidentDashboardReportParams.CustomProperty));
                            break;

                        case "Department":
                            query = query.Where(x => x.Department.DepartmentId == Convert.ToInt32(incidentDashboardReportParams.CustomProperty));
                            break;

                        case "RiskLevel":
                            query = query.Join(
                                        _context.IncidentRiskLevel.Where(ia => !ia.IsDelete),
                                        qa => qa.IncidentClosure.IncidentRiskLevelId,
                                        ia => ia.IncidentRiskLevelId,
                                        (qa, ia) => new { qa, ia })
                                    .Where(x => x.ia.IncidentRiskLevelId == Convert.ToInt32(incidentDashboardReportParams.CustomProperty))
                                    .Select(x => x.qa);
                            break;
                        case "DayWise":
                            if (Enum.TryParse<DayOfWeek>(incidentDashboardReportParams.CustomProperty, true, out var dayOfWeek))
                            {
                                int dayNumber = (int)dayOfWeek;
                                query = query.Where(x => (int)x.Report.IncidentDateTime.DayOfWeek == dayNumber);
                            }
                            break;
                        case "OccurrenceTime":
                            if (!string.IsNullOrEmpty(incidentDashboardReportParams.CustomProperty))
                            {
                                var timeRange = incidentDashboardReportParams.CustomProperty.Split('-');
                                if (timeRange.Length == 2 && TimeSpan.TryParse(timeRange[0], out TimeSpan startTime) && TimeSpan.TryParse(timeRange[1], out TimeSpan endTime))
                                {
                                    if (startTime < endTime)
                                    {
                                        // Normal case: Time range within the same day (e.g., 07:00 - 14:59)
                                        query = query.Where(x => x.Report.IncidentDateTime.TimeOfDay >= startTime && x.Report.IncidentDateTime.TimeOfDay <= endTime);
                                    }
                                    else
                                    {
                                        // Overnight case: Time range spans midnight (e.g., 19:00 - 6:59)
                                        query = query.Where(x => x.Report.IncidentDateTime.TimeOfDay >= startTime || x.Report.IncidentDateTime.TimeOfDay <= endTime);
                                    }
                                }
                            }
                            break;
                        case "IncidentByStatus":
                            query = query.Where(x => x.Report.IncidentStatusId == Convert.ToInt32(incidentDashboardReportParams.CustomProperty));
                            break;

                        case "PersonInvolved":
                            query = query.Join(
                                        _context.IncidentRiskLevel.Where(ia => !ia.IsDelete),
                                        qa => qa.IncidentClosure.IncidentRiskLevelId,
                                        ia => ia.IncidentRiskLevelId,
                                        (qa, ia) => new { qa, ia })
                                    .Where(x => x.ia.IncidentRiskLevelId == Convert.ToInt32(incidentDashboardReportParams.CustomProperty))
                                    .Select(x => x.qa);
                            break;

                        case "ReportingTAT":
                            if (!string.IsNullOrEmpty(incidentDashboardReportParams.CustomProperty))
                            {
                                if (incidentDashboardReportParams.CustomProperty == "<=24hrs")
                                {
                                    query = query.Where(x => EF.Functions.DateDiffHour(x.Report.IncidentDateTime, x.Report.ReportingDateTime) <= 24);
                                }
                                else if (incidentDashboardReportParams.CustomProperty == ">24hrs")
                                {
                                    query = query.Where(x => EF.Functions.DateDiffHour(x.Report.IncidentDateTime, x.Report.ReportingDateTime) > 24);
                                }
                            }
                            break;
                        case "MainFactor":
                            query = query.Join(
                                        _context.IncidentRiskLevel.Where(ia => !ia.IsDelete),
                                        qa => qa.IncidentClosure.IncidentRiskLevelId,
                                        ia => ia.IncidentRiskLevelId,
                                        (qa, ia) => new { qa, ia })
                                    .Where(x => x.ia.IncidentRiskLevelId == Convert.ToInt32(incidentDashboardReportParams.CustomProperty))
                                    .Select(x => x.qa);
                            break;
                        case "SubFactor":
                            query = query.Join(
                                        _context.IncidentRiskLevel.Where(ia => !ia.IsDelete),
                                        qa => qa.IncidentClosure.IncidentRiskLevelId,
                                        ia => ia.IncidentRiskLevelId,
                                        (qa, ia) => new { qa, ia })
                                    .Where(x => x.ia.IncidentRiskLevelId == Convert.ToInt32(incidentDashboardReportParams.CustomProperty))
                                    .Select(x => x.qa);
                            break;
                        case "ClosureTAT":

                            if (!string.IsNullOrEmpty(incidentDashboardReportParams.CustomProperty))
                            {
                                query = query.Where(x => x.IncidentClosure != null && x.IncidentClosure.ClosureStatus == "Completed");

                                if (incidentDashboardReportParams.CustomProperty == "<=60days")
                                {
                                    query = query.Where(x => EF.Functions.DateDiffDay(x.Report.ReportingDateTime, x.IncidentClosure.ModifiedDate) <= 60);
                                }
                                else if (incidentDashboardReportParams.CustomProperty == ">60days")
                                {
                                    query = query.Where(x => EF.Functions.DateDiffDay(x.Report.ReportingDateTime, x.IncidentClosure.ModifiedDate) > 60);
                                }
                            }
                            break;
                        case "Actionclosure":
                            query = query.Join(
                                        _context.IncidentRiskLevel.Where(ia => !ia.IsDelete),
                                        qa => qa.IncidentClosure.IncidentRiskLevelId,
                                        ia => ia.IncidentRiskLevelId,
                                        (qa, ia) => new { qa, ia })
                                    .Where(x => x.ia.IncidentRiskLevelId == Convert.ToInt32(incidentDashboardReportParams.CustomProperty))
                                    .Select(x => x.qa);
                            break;
                        default:
                            break;
                    }
                }

                var facilityDict = facilityList.ToDictionary(x => x.FacilityId, x => x.FacilityName);
                var queryResult = await query.ToListAsync();


                var resultList = queryResult.Select(IA => new IncidentDashboardDetails
                {
                    IncidentId = IA.Report.IncidentId,
                    IncidentNo = IA.Report.IncidentNo,
                    IncidentDateTime = IA.Report.IncidentDateTime,
                    IncidentDetail = IA.Report.IncidentDetail,
                    IncidentDetailId = IA.Report.IncidentDetailId,
                    IncidentHarmLevel = IA.Report.IncidentHarmLevel,
                    IncidentType = IA.IncidentType.IncidentTypeName,
                    IncidentTypeId = IA.IncidentType.IncidentTypeId,
                    IncidentHarmLevelId = IA.Report.IncidentHarmLevelId,
                    IncidentDepartmentId = IA.Department?.DepartmentId,
                    IncidentDepartment = IA.Department?.DepartmentName ?? "N/A",
                    IncidentRiskLevel = IA.IncidentClosure?.IncidentRiskLevel ?? "N/A",
                    IncidentDay = IA.Report.IncidentDateTime.DayOfWeek.ToString(),
                    IncidentReportingDateTime = IA.Report.ReportingDateTime,
                    ReportingTime = IA.Report.ReportingDateTime.ToString("HH:mm"),
                    ReportingTAT = (int)(IA.Report.ReportingDateTime - IA.Report.IncidentDateTime).TotalHours,
                    FacilityName = facilityDict.TryGetValue(IA.Report.FacilityId ?? 0, out var name) ? name : "",
                    IncidentStatus = IA.IncidentStatus.IncidentStatus,
                    IncidentStatusId = IA.IncidentStatus.IncidentStatusId
                }).ToList();

                var dynamicResponse = resultList.AsEnumerable().Select(IA =>
                {
                    var response = new Dictionary<string, object>
                                    {
                                        { "IncidentId", IA.IncidentId },
                                        { "IncidentNo", IA.IncidentNo },
                                        { "IncidentDate", IA.IncidentDateTime.ToString("dd-MM-yyyy") },
                                        {"IncidentDetails", IA.IncidentDetail }
                                    };

                    if (incidentDashboardReportParams.SelectedGraphType != "OccurrenceTime" ||
                        incidentDashboardReportParams.SelectedGraphType != "DayWise" ||
                        incidentDashboardReportParams.SelectedGraphType != "IncidentByStatus" ||
                        incidentDashboardReportParams.SelectedGraphType != "Actionclosure" ||
                        incidentDashboardReportParams.SelectedGraphType != "ReportingTAT" ||
                        incidentDashboardReportParams.SelectedGraphType != "ClosureTAT")
                    {
                        response.Add("IncidentType", IA.IncidentType);
                        response.Add("IncidentHarmLevel", IA.IncidentHarmLevel);
                        response.Add("IncidentRiskLevel", IA.IncidentRiskLevel);

                    }

                    if (incidentDashboardReportParams.SelectedGraphType == "ClosureTAT")
                    {
                        response.Add("Reporting Date", IA.IncidentReportingDateTime.ToString("dd-MM-yyyy") ?? "N/A");
                        response.Add("Reporting Time", IA.IncidentReportingDateTime.ToString("HH:mm") ?? "N/A");
                        response.Add("ClosureCompletionDate", IA.IncidentHarmLevel ?? "N/A");
                        response.Add("ClosureCompletionTime", IA.IncidentHarmLevel ?? "N/A");
                        response.Add("IncidentClosureTAT", IA.IncidentClosureTAT ?? "N/A");
                    }

                    if (incidentDashboardReportParams.SelectedGraphType == "Department")
                    {
                        response.Add("IncidentDepartment", IA.IncidentDepartment ?? "N/A");
                    }

                    if (incidentDashboardReportParams.SelectedGraphType == "DayWise")
                    {
                        response.Add("ReportingDate", IA.IncidentReportingDateTime.ToString("dd-MM-yyyy") ?? "N/A");
                        response.Add("IncidentDay", IA.IncidentDay ?? "N/A");
                    }
                    if (incidentDashboardReportParams.SelectedGraphType == "OccurrenceTime")
                    {
                        response.Add("ReportingTime", IA.ReportingTime ?? "N/A");
                    }
                    if (incidentDashboardReportParams.SelectedGraphType == "IncidentByStatus")
                    {
                        response.Add("IncidentStatus", IA.IncidentStatus ?? "N/A");
                    }
                    if (incidentDashboardReportParams.SelectedGraphType == "PersonInvolved")
                    {
                        response.Add("PersonInvolved", IA.Personinvolved ?? "N/A");
                    }
                    if (incidentDashboardReportParams.SelectedGraphType == "ReportingTAT")
                    {
                        response.Add("IncidentReportingTAT", IA.ReportingTAT.ToString() ?? "N/A");
                    }

                    return response;
                }).ToList();


                var totalRecords = dynamicResponse.Count;

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<Dictionary<string, object>>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<Dictionary<string, object>>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentDashboardReportParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = dynamicResponse
                                        .OrderByDescending(x => x["IncidentId"])
                                        .Skip((incidentDashboardReportParams.PageIndex - 1) * incidentDashboardReportParams.PageSize)
                                        .Take(incidentDashboardReportParams.PageSize)
                                        .ToList();

                return new PaginatedResponse<Dictionary<string, object>>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<PaginatedResponse<Dictionary<string, object>>> GetIncidentDetails(IncidentDashboardReportParams incidentDashboardReportParams)
        {
            try
            {
                var query = BuildBaseIncidentQuery(incidentDashboardReportParams);
                query = ApplyCommonFilters(query, incidentDashboardReportParams);
                query = ApplyGraphTypeSpecificFilter(query, incidentDashboardReportParams);

                List<IncidentQueryResult> queryResult = await query.ToListAsync();

                var facilityList = await GetFacilityList();
                var facilityDict = facilityList.ToDictionary(x => x.FacilityId, x => x.FacilityName);
                var resultList = MapQueryResultToIncidentDetails(queryResult, facilityDict);

                // Create dynamic response based on graph type
                var dynamicResponse = CreateDynamicResponse(resultList, incidentDashboardReportParams);

                // Paginate results
                return CreatePaginatedResponse(dynamicResponse, incidentDashboardReportParams);
            }
            catch (Exception ex)
            {
                // Consider logging the exception
                throw; // Or handle more gracefully
            }
        }

        private IQueryable<IncidentQueryResult> BuildBaseIncidentQuery(IncidentDashboardReportParams incidentDashboardReportParams)
        {
            var query = from D in _context.ReportIncident
                        join C in _context.IncidentType on D.IncidentTypeId equals C.IncidentTypeId
                        join E in _context.DepartmentMaster on D.DepartmentId equals E.DepartmentId into DeptJoin
                        from E in DeptJoin.DefaultIfEmpty()
                        join H in _context.IncidentHarmLevel on D.IncidentHarmLevelId equals H.IncidentHarmLevelId into HarmJoin
                        from H in HarmJoin.DefaultIfEmpty()
                        join Cl in _context.IncidentClosure on D.IncidentId equals Cl.IncidentId into ClosureJoin
                        from Cl in ClosureJoin.DefaultIfEmpty()
                        join S in _context.IncidentStatus on D.IncidentStatusId equals S.IncidentStatusId
                        where D.IsDelete == false && E.IsDelete == false
                        select new IncidentQueryResult
                        {
                            Report = D,
                            IncidentType = C,
                            Department = E,
                            HarmLevel = H,
                            IncidentClosure = Cl,
                            IncidentStatus = S,
                            IncidentDateTime = D.IncidentDateTime
                        };

            return query;
        }

        private IQueryable<IncidentQueryResult> ApplyCommonFilters(
            IQueryable<IncidentQueryResult> query,
            IncidentDashboardReportParams incidentDashboardReportParams)
        {
            // Facility Filter
            if (!string.IsNullOrEmpty(incidentDashboardReportParams.FacilityId))
            {
                var facilityIds = incidentDashboardReportParams.FacilityId
                    .Split(',')
                    .Select(long.Parse)
                    .ToList();
                query = query.Where(x => facilityIds.Contains(x.Report.FacilityId ?? 0));
            }

            // Year Filter
            if (!string.IsNullOrEmpty(incidentDashboardReportParams.Year))
            {
                var selectedYears = incidentDashboardReportParams.Year
                    .Split(',')
                    .Select(y => int.Parse(y.Trim()))
                    .ToList();
                query = query.Where(x => selectedYears.Contains(x.Report.IncidentDateTime.Year));
            }

            // Incident Type Filter
            if (!string.IsNullOrEmpty(incidentDashboardReportParams.IncidentTypeId))
            {
                var incidenttypeids = incidentDashboardReportParams.IncidentTypeId.Split(',')
                   .Select(int.Parse).ToList();
                query = query.Where(x => incidenttypeids.Contains(Convert.ToInt32(x.Report.IncidentTypeId)));
            }

            if (!string.IsNullOrEmpty(incidentDashboardReportParams.IncidentDepartment))
            {
                var departmentIds = incidentDashboardReportParams.IncidentDepartment.Split(',')
                    .Select(int.Parse).ToList();
                query = query.Where(x => departmentIds.Contains(x.Report.DepartmentId));
            }

            if (!string.IsNullOrEmpty(incidentDashboardReportParams.HarmLevel))
            {
                var harmLevelIds = incidentDashboardReportParams.HarmLevel.Split(',')
                    .Select(int.Parse).ToList();
                query = query.Where(x => x.Report.IncidentHarmLevelId.HasValue &&
                                         harmLevelIds.Contains(x.Report.IncidentHarmLevelId.Value));
            }

            if (!string.IsNullOrEmpty(incidentDashboardReportParams.IncidentDetail))
            {
                var incidentDetailids = incidentDashboardReportParams.IncidentDetail.Split(',')
                    .Select(int.Parse).ToList();
                query = query.Where(x => x.Report.IncidentDetailId.HasValue &&
                                         incidentDetailids.Contains(x.Report.IncidentDetailId.Value));
            }

            // Date Range Filter
            if (incidentDashboardReportParams.IncidentDateFrom.HasValue &&
                incidentDashboardReportParams.IncidentDateTo.HasValue)
            {
                DateTime fromDate = incidentDashboardReportParams.IncidentDateFrom.Value;
                DateTime toDate = incidentDashboardReportParams.IncidentDateTo.Value.AddDays(1).AddTicks(-1);

                query = query.Where(x => x.Report.IncidentDateTime >= fromDate &&
                                         x.Report.IncidentDateTime <= toDate);
            }

            if (!string.IsNullOrEmpty(incidentDashboardReportParams.PersonInvoled))
            {
                var personTypes = incidentDashboardReportParams.PersonInvoled.Split(',').ToList();

                query = query.Where(x =>
                    (personTypes.Contains("Staff") && x.Report.StaffInvolved) ||
                    (personTypes.Contains("Patient") && x.Report.PatientInvolved) ||
                    (personTypes.Contains("Visitor") && x.Report.VisitorInvolved) ||
                    (personTypes.Contains("Companion") && x.Report.CompanionInvolved) ||
                    (personTypes.Contains("Outsourced Staff") && x.Report.OutSourcedStaffInvolved) ||
                    (personTypes.Contains("Others") && x.Report.OthersInvolved)
                );
            }

            return query;
        }

        private IQueryable<IncidentQueryResult> ApplyGraphTypeSpecificFilter(
      IQueryable<IncidentQueryResult> query,
      IncidentDashboardReportParams incidentDashboardReportParams)
        {
            if (string.IsNullOrEmpty(incidentDashboardReportParams.CustomProperty) ||
                string.IsNullOrEmpty(incidentDashboardReportParams.SelectedGraphType))
            {
                return query;
            }

            return incidentDashboardReportParams.SelectedGraphType switch
            {
                "IncidentType" => query.Where(x => x.IncidentType.IncidentTypeId == Convert.ToInt32(incidentDashboardReportParams.CustomProperty)),
                "HarmLevel" => query.Where(x => x.Report.IncidentHarmLevelId == Convert.ToInt32(incidentDashboardReportParams.CustomProperty)),
                "Department" => query.Where(x => x.Department.DepartmentId == Convert.ToInt32(incidentDashboardReportParams.CustomProperty)),
                "IncidentDetail" => query.Where(x => x.Report.IncidentDetailId == Convert.ToInt32(incidentDashboardReportParams.CustomProperty)),
                "IncidentByStatus" => query.Where(x => x.Report.IncidentStatusId == Convert.ToInt32(incidentDashboardReportParams.CustomProperty)),
                "DayWise" => HandleDayWiseFilter(query, incidentDashboardReportParams.CustomProperty),
                "OccurrenceTime" => HandleOccurrenceTimeFilter(query, incidentDashboardReportParams.CustomProperty),
                "ReportingTAT" => HandleReportingTATFilter(query, incidentDashboardReportParams.CustomProperty),
                "ClosureTAT" => HandleClosureTATFilter(query, incidentDashboardReportParams.CustomProperty),
                "PersonInvolved" => HandlePersonInvolvedFilter(query, incidentDashboardReportParams.CustomProperty),
                _ => query
            };
        }

        private IQueryable<IncidentQueryResult> HandleDayWiseFilter(
            IQueryable<IncidentQueryResult> query,
            string customProperty)
        {
            if (Enum.TryParse<DayOfWeek>(customProperty, true, out var dayOfWeek))
            {
                return query.Where(x => x.Report.IncidentDateTime.DayOfWeek == dayOfWeek);
            }
            return query;
        }

        private IQueryable<IncidentQueryResult> HandleOccurrenceTimeFilter(
            IQueryable<IncidentQueryResult> query,
            string customProperty)
        {
            if (!string.IsNullOrEmpty(customProperty))
            {
                var timeRange = customProperty.Split('-');
                if (timeRange.Length == 2 &&
                    TimeSpan.TryParse(timeRange[0], out TimeSpan startTime) &&
                    TimeSpan.TryParse(timeRange[1], out TimeSpan endTime))
                {
                    if (startTime < endTime)
                    {
                        // Normal case: Time range within the same day (e.g., 07:00 - 14:59)
                        return query.Where(x =>
                            x.Report.ReportingDateTime.TimeOfDay >= startTime &&
                            x.Report.ReportingDateTime.TimeOfDay <= endTime);
                    }
                    else
                    {
                        // Overnight case: Time range spans midnight (e.g., 19:00 - 6:59)
                        return query.Where(x =>
                            x.Report.ReportingDateTime.TimeOfDay >= startTime ||
                            x.Report.ReportingDateTime.TimeOfDay <= endTime);
                    }
                }
            }
            return query;
        }

        // Additional filter handlers
        private IQueryable<IncidentQueryResult> HandleReportingTATFilter(
            IQueryable<IncidentQueryResult> query,
            string customProperty)
        {
            if (!string.IsNullOrEmpty(customProperty))
            {
                if (customProperty == "<=24hrs")
                {
                    return query.Where(x =>
                        EF.Functions.DateDiffHour(x.Report.IncidentDateTime, x.Report.ReportingDateTime) <= 24);
                }
                else if (customProperty == ">24hrs")
                {
                    return query.Where(x =>
                        EF.Functions.DateDiffHour(x.Report.IncidentDateTime, x.Report.ReportingDateTime) > 24);
                }
            }
            return query;
        }

        private IQueryable<IncidentQueryResult> HandleClosureTATFilter(
            IQueryable<IncidentQueryResult> query,
            string customProperty)
        {
            if (!string.IsNullOrEmpty(customProperty))
            {
                // Ensure we only consider completed closures
                query = query.Where(x => x.IncidentClosure != null &&
                                         x.IncidentClosure.ClosureStatus == "Completed");

                if (customProperty == "<=60days")
                {
                    return query.Where(x =>
                        EF.Functions.DateDiffDay(x.Report.ReportingDateTime, x.IncidentClosure.ModifiedDate) <= 60);
                }
                else if (customProperty == ">60days")
                {
                    return query.Where(x =>
                        EF.Functions.DateDiffDay(x.Report.ReportingDateTime, x.IncidentClosure.ModifiedDate) > 60);
                }
            }
            return query;
        }

        private IQueryable<IncidentQueryResult> HandlePersonInvolvedFilter(
     IQueryable<IncidentQueryResult> query,
     string customProperty)
        {
            if (!string.IsNullOrEmpty(customProperty))
            {
                if (customProperty.Equals("Staff", StringComparison.OrdinalIgnoreCase))
                {
                    return query.Where(x => x.Report.StaffInvolved == true);
                }
                else if (customProperty.Equals("Patient", StringComparison.OrdinalIgnoreCase))
                {
                    return query.Where(x => x.Report.PatientInvolved == true);
                }
                else if (customProperty.Equals("Companion", StringComparison.OrdinalIgnoreCase))
                {
                    return query.Where(x => x.Report.CompanionInvolved == true);
                }
                else if (customProperty.Equals("Visitor", StringComparison.OrdinalIgnoreCase))
                {
                    return query.Where(x => x.Report.VisitorInvolved == true);
                }
                else if (customProperty.Equals("OutsourcedStaff", StringComparison.OrdinalIgnoreCase))
                {
                    return query.Where(x => x.Report.OutSourcedStaffInvolved == true);
                }
                else if (customProperty.Equals("Others", StringComparison.OrdinalIgnoreCase))
                {
                    return query.Where(x => x.Report.OthersInvolved == true);
                }
            }
            return query;
        }

        private List<IncidentDashboardDetails> MapQueryResultToIncidentDetails(
            List<IncidentQueryResult> queryResult,
            Dictionary<long, string> facilityDict)
        {
            return queryResult.Select(IA => new IncidentDashboardDetails
            {
                IncidentId = IA.Report.IncidentId,
                IncidentNo = IA.Report.IncidentNo,
                IncidentDateTime = IA.Report.IncidentDateTime,
                IncidentDetail = IA.Report.IncidentDetail,
                IncidentDetailId = IA.Report.IncidentDetailId,
                IncidentHarmLevel = IA.Report.IncidentHarmLevel,
                IncidentType = IA.IncidentType.IncidentTypeName,
                IncidentTypeId = IA.IncidentType.IncidentTypeId,
                IncidentHarmLevelId = IA.Report.IncidentHarmLevelId,
                IncidentDepartmentId = IA.Department?.DepartmentId,
                IncidentDepartment = IA.Department?.DepartmentName ?? "N/A",
                IncidentRiskLevel = IA.IncidentClosure?.IncidentRiskLevel ?? "N/A",
                IncidentDay = IA.Report.IncidentDateTime.DayOfWeek.ToString(),
                IncidentReportingDateTime = IA.Report.ReportingDateTime,
                ReportingTime = IA.Report.ReportingDateTime.ToString("HH:mm"),
                ReportingTAT = (int)(IA.Report.ReportingDateTime - IA.Report.IncidentDateTime).TotalDays,
                FacilityName = facilityDict.TryGetValue(IA.Report.FacilityId ?? 0, out var name) ? name : "",
                IncidentStatus = IA.IncidentStatus.IncidentStatus,
                IncidentStatusId = IA.IncidentStatus.IncidentStatusId,
                PersonInvolved = IA.Report.StaffInvolved == true ? "Staff" :
                         IA.Report.PatientInvolved == true ? "Patient" : IA.Report.OutSourcedStaffInvolved == true ? "OutsourcedStaff" :
                         IA.Report.VisitorInvolved == true ? "Visitor" : IA.Report.OthersInvolved == true ? "Others" :
                         IA.Report.CompanionInvolved == true ? "Companion" : "N/A",
            }).ToList();
        }

        private List<Dictionary<string, object>> CreateDynamicResponse(
            List<IncidentDashboardDetails> resultList,
            IncidentDashboardReportParams incidentDashboardReportParams)
        {
            return resultList.Select(IA =>
            {
                var response = new Dictionary<string, object>
        {
            { "IncidentId", IA.IncidentId },
            { "IncidentNo", IA.IncidentNo },
            { "IncidentDate", IA.IncidentDateTime.ToString("dd-MM-yyyy") },
            { "IncidentDetails", IA.IncidentDetail }
        };

                // Dynamically add properties based on selected graph type
                AddGraphTypeSpecificProperties(response, IA, incidentDashboardReportParams);

                return response;
            }).ToList();
        }

        private void AddGraphTypeSpecificProperties(
            Dictionary<string, object> response,
            IncidentDashboardDetails incident,
            IncidentDashboardReportParams incidentDashboardReportParams)
        {
            var graphType = incidentDashboardReportParams.SelectedGraphType;

            // Common graph type properties
            if (graphType != "OccurrenceTime" &&
                graphType != "DayWise" &&
                graphType != "IncidentByStatus" &&
                graphType != "ReportingTAT" &&
                graphType != "ClosureTAT")
            {
                if (graphType == "IncidentType")
                {
                    response["IncidentType"] = incident.IncidentType;
                }
                else
                {
                    response["IncidentType"] = incident.IncidentType;
                    response["IncidentHarmLevel"] = incident.IncidentHarmLevel;
                    response["IncidentRiskLevel"] = incident.IncidentRiskLevel;
                }

            }

            // Graph type specific properties
            switch (graphType)
            {
                case "ClosureTAT":
                    AddClosureTATProperties(response, incident);
                    break;
                case "Department":
                    response["IncidentDepartment"] = incident.IncidentDepartment ?? "N/A";
                    break;
                case "DayWise":
                    AddDayWiseProperties(response, incident);
                    break;
                case "OccurrenceTime":
                    response["ReportingDate"] = incident.IncidentReportingDateTime.ToString("dd-MM-yyyy") ?? "N/A";
                    response["ReportingTime"] = incident.ReportingTime ?? "N/A";
                    break;
                case "IncidentByStatus":
                    response["IncidentStatus"] = incident.IncidentStatus ?? "N/A";
                    break;
                case "ReportingTAT":
                    response["IncidentReportingTAT"] = incident.ReportingTAT.ToString();
                    break;
                case "PersonInvolved":
                    response["PersonInvolvedintheIncident"] = incidentDashboardReportParams.CustomProperty;
                    break;
            }
        }

        private void AddClosureTATProperties(Dictionary<string, object> response, IncidentDashboardDetails incident)
        {
            response["Reporting Date"] = incident.IncidentReportingDateTime.ToString("dd-MM-yyyy");
            response["Reporting Time"] = incident.IncidentReportingDateTime.ToString("HH:mm");
            // Add other closure-related properties as needed
        }

        private void AddDayWiseProperties(Dictionary<string, object> response, IncidentDashboardDetails incident)
        {
            response["ReportingDate"] = incident.IncidentReportingDateTime.ToString("dd-MM-yyyy");
            response["IncidentDay"] = incident.IncidentDay ?? "N/A";
        }

        private PaginatedResponse<Dictionary<string, object>> CreatePaginatedResponse(
            List<Dictionary<string, object>> dynamicResponse,
            IncidentDashboardReportParams incidentDashboardReportParams)
        {
            var totalRecords = dynamicResponse.Count;

            if (totalRecords == 0)
            {
                return new PaginatedResponse<Dictionary<string, object>>
                {
                    TotalPages = 0,
                    TotalRecords = 0,
                    Records = new List<Dictionary<string, object>>()
                };
            }

            var totalPages = (int)Math.Ceiling(totalRecords / (double)incidentDashboardReportParams.PageSize);

            var paginatedRecords = dynamicResponse
                .OrderByDescending(x => x["IncidentId"])
                .Skip((incidentDashboardReportParams.PageIndex - 1) * incidentDashboardReportParams.PageSize)
                .Take(incidentDashboardReportParams.PageSize)
                .ToList();

            return new PaginatedResponse<Dictionary<string, object>>
            {
                TotalPages = totalPages,
                TotalRecords = totalRecords,
                Records = paginatedRecords
            };
        }

        // Helper method to get facility list
        private async Task<List<FacilityInfo>> GetFacilityList()
        {
            return await (from D in _context.Facility
                          join C in _context.Company on D.CompanyId equals C.CompanyId
                          where D.IsDelete == false && D.IsActive == true && C.IsActive == true
                          select new FacilityInfo
                          {
                              FacilityCode = D.FacilityCode,
                              FacilityId = D.FacilityId,
                              FacilityName = C.CompanyName + " - " + D.FacilityName
                          }).ToListAsync();
        }


        // Supporting classes
        public class IncidentQueryResult
        {
            public ReportIncident Report { get; set; }
            public IncidentType IncidentType { get; set; }
            public DepartmentMaster Department { get; set; }
            public IM_IncidentHarmLevel HarmLevel { get; set; }
            public IncidentClosure IncidentClosure { get; set; }
            public IM_IncidentStatus IncidentStatus { get; set; }
            public DateTime IncidentDateTime { get; set; }
        }

        public class FacilityInfo
        {
            public string FacilityCode { get; set; }
            public long FacilityId { get; set; }
            public string FacilityName { get; set; }
        }
    }
}
