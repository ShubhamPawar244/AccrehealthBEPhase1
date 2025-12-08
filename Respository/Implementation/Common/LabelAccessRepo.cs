using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.Common;
using System.Text;
using WebAPI.Models.MainMaster;
using System.Reflection;
using WebAPI.Services.Contracts.Common;


namespace WebAPI.Respository.Implementation.Common
{
    public class LabelAccessRepo : ILabelAccessRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public LabelAccessRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }
        public async Task<object> getLabelDetail(int MenuId, int ModuleId)
        {
            try
            {
                if (ModuleId == 1)
                {
                    var labelDetails = await (from lr in _context.LabelResource
                                              where lr.MenuId == MenuId && lr.ModuleId == ModuleId && lr.IsDelete == false
                                              select new
                                              {
                                                  TranslationId = lr.TranslationId,
                                                  FieldDefaultLabel = lr.FieldDefaultLabel,
                                                  FieldEnglishLabel = lr.FieldEnglishLabel,
                                                  FieldArabicLabel = lr.FieldArabicLabel
                                              }).ToListAsync();

                    if (labelDetails == null || !labelDetails.Any())
                    {
                        return null; // Return null if no records found
                    }

                    return labelDetails; // Return the list of LabelResource objects
                }
                else if (ModuleId == 2)
                {
                    List<int> splitDependentMenuIds = new List<int>();
                    var dependentMenuIds = _context.Menu.Where(x => x.MenuId == MenuId && x.DependentMenuIds != null).Select(x => x.DependentMenuIds).FirstOrDefault();

                    if (dependentMenuIds != "" && dependentMenuIds != null)
                        splitDependentMenuIds = dependentMenuIds.Split(",").Select(x => int.Parse(x)).ToList();

                    var labelDetails = await (from lr in _context.LabelResource
                                              where (lr.MenuId == MenuId || splitDependentMenuIds.Contains((int)lr.MenuId)) && lr.ModuleId == ModuleId && lr.IsDelete == false
                                              group lr by lr.MenuId into menuGroup
                                              select new
                                              {
                                                  MenuId = menuGroup.Key,
                                                  Regions = menuGroup.GroupBy(x => x.RegionCode).Select(regionGroup => new
                                                  {
                                                      RegionCode = regionGroup.Key, // Use RegionCode as RegionCode
                                                      Labels = regionGroup.Select(lr => new
                                                      {
                                                          lr.TranslationId,
                                                          lr.FieldDefaultLabel,
                                                          lr.FieldEnglishLabel,
                                                          lr.FieldArabicLabel
                                                      }).ToList()
                                                  })
                                              }).ToListAsync();

                    if (labelDetails == null || !labelDetails.Any())
                    {
                        return null; // Return null if no records found
                    }

                    return labelDetails; // Return the list of LabelResource objects
                }

                return "";

            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while fetching label details: {ex.Message}");
            }
        }

        public async Task<object> getFieldAccess(int MenuId, int ModuleId)
        {
            try
            {
                // Group data by ScreenSection (SectionName in the response)
                if (ModuleId == 1)
                {
                    var fieldAccessDetails = await (from pu in _context.PageUtility
                                                    where pu.MenuId == MenuId && pu.ModuleId == ModuleId && pu.IsDelete == false
                                                    group pu by pu.ScreenSection into sectionGroup
                                                    select new
                                                    {
                                                        SectionName = sectionGroup.Key, // Use ScreenSection as SectionName
                                                        Fields = sectionGroup.Select(pu => new
                                                        {
                                                            FieldId = pu.FieldId,
                                                            IsShow = pu.IsShow,          // Use boolean as is
                                                            IsMandatory = pu.IsMandatory // Use boolean as is
                                                        }).ToList()
                                                    }).ToListAsync();

                    // Return null if no data is found
                    if (fieldAccessDetails == null || !fieldAccessDetails.Any())
                    {
                        return null;
                    }

                    return new
                    {
                        Sections = fieldAccessDetails
                    };
                }
                else if (ModuleId == 2)
                {
                    List<int> splitDependentMenuIds = new List<int>();
                    var dependentMenuIds = _context.Menu.Where(x => x.MenuId == MenuId && x.DependentMenuIds != null).Select(x => x.DependentMenuIds).FirstOrDefault();

                    if (dependentMenuIds != "" && dependentMenuIds != null)
                        splitDependentMenuIds = dependentMenuIds.Split(",").Select(x => int.Parse(x)).ToList();

                    var fieldAccessDetails = await (from pu in _context.PageUtility
                                                    where (pu.MenuId == MenuId || (splitDependentMenuIds.Contains((int)pu.MenuId) && pu.SubPage == "Accordion")) && pu.ModuleId == ModuleId && pu.IsDelete == false
                                                    group pu by pu.MenuId into menuGroup
                                                    select new
                                                    {
                                                        MenuId = menuGroup.Key,
                                                        Sections = menuGroup
                                                                  .GroupBy(pu => new { pu.SubPage, pu.ScreenSection }) // Group by RegionCode
                                                                  .Select(sectionGroup => new
                                                                  {
                                                                      SectionName = sectionGroup.Key.SubPage == null ? sectionGroup.Key.ScreenSection : sectionGroup.Key.SubPage + "-" + sectionGroup.Key.ScreenSection,
                                                                      Regions = sectionGroup
                                                                                .GroupBy(pu => pu.RegionCode) // Group by RegionCode
                                                                                  .Select(regionGroup => new
                                                                                  {
                                                                                      RegionCode = regionGroup.Key,
                                                                                      Fields = regionGroup.Select(pu => new
                                                                                      {
                                                                                          pu.FieldId,
                                                                                          pu.IsShow,
                                                                                          pu.IsMandatory
                                                                                      }).ToList()
                                                                                  }).ToList()
                                                                  }).ToList()
                                                    }).ToListAsync();

                    // Return null if no data is found
                    if (fieldAccessDetails == null || !fieldAccessDetails.Any())
                    {
                        return null;
                    }

                    return new
                    {
                        Menus = fieldAccessDetails
                    };
                }

                return new
                {
                    Sections = ""
                };

            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while fetching field access details: {ex.Message}");
            }
        }

        public async Task<object> GetFieldLabelData(LabelResourceListParams labelResourceListParams)
        {
            try
            {
                var resultList = await _context.LabelResource.Where(x => x.IsDelete == false
                && x.FieldLabelId == labelResourceListParams.FieldLabelId
                ).Select(x => new { x.FieldLabelId, x.FieldEnglishLabel, x.FieldArabicLabel }).FirstOrDefaultAsync();

                return resultList;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<object> GetFieldLabelList(LabelResourceListParams labelResourceListParams)
        {
            try
            {
                var resultList = await _context.LabelResource.Where(x => x.IsDelete == false
                && x.ModuleId == labelResourceListParams.ModuleId
                && x.MenuId == labelResourceListParams.MenuId && x.RegionCode == labelResourceListParams.RegionCode
                ).Select(x => new { x.FieldLabelId, x.FieldDefaultLabel }).ToListAsync();

                return resultList;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<LabelResource> UpdateLabelResource(LabelResource labelResource)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var existingLabelResourceList = await _context.LabelResource.Where(x=> x.FieldDefaultLabel == labelResource.FieldDefaultLabel).ToListAsync();
            
            if (existingLabelResourceList == null || existingLabelResourceList.Count == 0)
            {
                return null; // Label not found
            }

            foreach (var existingLabelResource in existingLabelResourceList)
            {
                var originalLabelResource = existingLabelResource.Clone(); // Cloning original for comparison           

                // Set metadata for tracking
                existingLabelResource.ModifiedBy = labelResource.LoginUserId;
                existingLabelResource.ModifiedDate = DateTime.Now;
                existingLabelResource.IsDelete = false;
                existingLabelResource.FieldEnglishLabel = labelResource.FieldEnglishLabel;
                existingLabelResource.FieldArabicLabel= labelResource.FieldArabicLabel;

                // Update the values from the provided Employment object
                _context.Entry(originalLabelResource).CurrentValues.SetValues(existingLabelResource);
                long eventId = _eventLogService.LogEvent(labelResource.HeaderFacilityId, "", (int)labelResource.PageModuleId, (int)labelResource.PageMenuId, "Update", $"Updated Label Resource {labelResource.FieldEnglishLabel}", labelResource.LoginUserId);
                _context.AddAuditLogs(eventId, labelResource.HeaderFacilityId, "", (int)labelResource.ModuleId, (int)labelResource.MenuId, labelResource.LoginUserId, originalLabelResource, existingLabelResource);
                await _context.SaveChangesAsync();

                
            }
            try
            {
                await transaction.CommitAsync();

                return labelResource;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await _errorLogService.LogErrorAsync((int)labelResource.PageModuleId, (int)labelResource.PageMenuId, "UpdateLabelResource - Repository", ex.Message, ex.StackTrace, labelResource.LoginUserId);

                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
