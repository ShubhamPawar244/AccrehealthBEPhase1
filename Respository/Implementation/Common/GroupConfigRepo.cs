using System.Collections.Generic;
using System.Linq.Expressions;
using System.Linq;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Services.Contracts.Common;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Respository.Implementation.Common
{
    public class GroupConfigRepo : IGroupConfigRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public GroupConfigRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        public async Task<object> PageLoadData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId)
        {
            try
            {
                

                // Status Section (Hardcoded values)
                var mailtypeList = new List<object>
                    {
                        new { MailType = "Azure Graph API" },
                        new { MailType = "SMTP Mail Configuration" }
                    };

                // GroupConfig List
                var GroupConfig = await (from G in _context.GroupConfig
                                         where G.IsDelete == false
                                         select new
                                         {
                                             G.GroupId,
                                             G.GroupLogo,
                                             G.IsGroupwiseMailConfig,
                                             G.MailHost,
                                             G.MailPortNumber,
                                             G.MailType,
                                             G.EnableSSL,
                                             G.EnableTLS,
                                             G.TenantID,
                                             G.ClientID,
                                             G.ClientSecret,
                                             G.HeaderSkinColor,
                                             G.SidebarSkinColor,
                                             G.IsGroupwiseMaster,
                                             G.HostedURL,
                                             G.HostedserverPath,
                                             G.IsSameEmail,
                                             G.SessionIdleTimeInMinutes,
                                             G.IsEnableStaffDemographic,
                                             G.IsDelete,
                                             G.CreatedBy,
                                             G.CreatedDate,
                                             G.ModifiedBy,
                                             G.ModifiedDate,
                                             G.ScreenName,
                                             G.HomePagePendingTile,
                                             GroupwiseMaster = (from GM in _context.GroupwiseMasterGrouping
                                                                join CB in _context.UserMaster on GM.CreatedBy equals CB.UserId
                                                                join MB in _context.UserMaster on GM.ModifiedBy equals MB.UserId
                                                                join MN in _context.ModuleList on GM.ModuleId equals MN.ModuleId
                                                                select new
                                                                {
                                                                    GM.GroupMasterId,
                                                                    GM.GroupId,
                                                                    GM.ModuleId,
                                                                    MN.ModuleName,
                                                                    GM.DisableGroupwiseMaster,
                                                                    GM.IsDelete,
                                                                    CreatedUser  = CB.UserName,
                                                                    ModifiedUser = MB.UserName,
                                                                    GM.CreatedDate,
                                                                    GM.ModifiedDate
                                                                }).ToList()
                                         }).ToListAsync();

                //var GroupConfigMasterGrouping = await (from G in _context.GroupConfigMasterGrouping
                //                                       where G.IsDelete == false
                //                         select new
                //                         {
                //                             G.GroupMasterId,
                //                             G.GroupId,
                //                             G.ModuleId,
                //                             G.DisableGroupwiseMaster,
                //                             G.IsDelete,
                //                             G.CreatedBy,
                //                             G.CreatedDate,
                //                             G.ModifiedBy,
                //                             G.ModifiedDate
                //                         }).ToListAsync();


                // Construct the final JSON response
                var response = new
                {  
                    MailTypeList = mailtypeList,
                    GroupConfig = GroupConfig
                };

                return response;
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "PageLoadData - Repository", ex.Message, ex.StackTrace, (int)LoginUserId);
                throw;
            }
        }

        public async Task<GroupConfig> CreateUpdateGroupConfig(GroupConfig groupConfig)
        {
           // using (var transaction = await _context.Database.BeginTransactionAsync())
            //{
                var existingGroupConfig = await _context.GroupConfig.FindAsync(groupConfig.GroupId);
                //     var existingGroupConfig = await _context.GroupConfig
                //.Include(g => g.GroupwiseMaster) // Ensure related items are included
                //.FirstOrDefaultAsync(g => g.GroupId == groupConfig.GroupId);
                try
                {
                    if (existingGroupConfig == null)
                    {
                        return null; // Facility not found
                    }

                    var oldgroupconfigdata = groupConfig.Clone();

                    _context.Entry(existingGroupConfig).CurrentValues.SetValues(groupConfig);

                    // Set metadata for tracking
                    existingGroupConfig.IsDelete = oldgroupconfigdata.IsDelete;
                    existingGroupConfig.CreatedDate = oldgroupconfigdata.CreatedDate;
                    existingGroupConfig.CreatedBy = oldgroupconfigdata.CreatedBy;
                    existingGroupConfig.ModifiedBy = groupConfig.LoginUserId;
                    existingGroupConfig.ModifiedDate = DateTime.Now;
                    existingGroupConfig.IsDelete = false;
                    //existingGroupConfig.ScreenName = "Group Configuration";

                    //var groupwisemaster = await _context.GroupwiseMasterGrouping.Where(x => x.GroupId == groupConfig.GroupId).Select(x=>x.GroupMasterId).ToListAsync();

                    //var oldgroupwisemasterdata = new List<GroupConfigMasterGrouping>();
                    //foreach (var item in groupwisemaster)
                    //{
                    //    var existingItem = _context.GroupwiseMasterGrouping
                    //        .FirstOrDefault(g => g.GroupMasterId == item);

                    //    var oldData = existingItem.Clone(); // Ensure Clone returns a deep copy
                    //    oldgroupwisemasterdata.Add(oldData);

                    //    if (existingItem != null)
                    //    {
                    //        // Update existing item
                    //        _context.Entry(existingItem).CurrentValues.SetValues(item);
                    //        existingItem.CreatedDate = oldData.CreatedDate;
                    //        existingItem.CreatedBy= oldData.CreatedBy;
                    //        existingItem.ModifiedBy=groupConfig.LoginUserId;
                    //        existingItem.ModifiedDate = DateTime.Now;
                    //    }
                    //}
                    var groupwisemasterIds = await _context.GroupwiseMasterGrouping
                                      .Where(x => x.GroupId == groupConfig.GroupId)
                                      .Select(x => x.GroupMasterId)
                                      .ToListAsync();

                    var oldgroupwisemasterdata = new List<GroupConfigMasterGrouping>();

                    foreach (var groupMasterId in groupwisemasterIds)
                    {
                        var existingItem = await _context.GroupwiseMasterGrouping
                                                         .FirstOrDefaultAsync(g => g.GroupMasterId == groupMasterId);
                        if (existingItem != null)
                        {
                            var oldData = existingItem.Clone();
                            oldgroupwisemasterdata.Add(oldData);
                            _context.Entry(existingItem).CurrentValues.SetValues(groupConfig.GroupwiseMaster
                                                                                 .First(g => g.GroupMasterId == groupMasterId));

                            existingItem.CreatedBy = oldData.CreatedBy;
                            existingItem.CreatedDate=oldData.CreatedDate;
                            existingItem.ModifiedBy = groupConfig.LoginUserId;
                            existingItem.ModifiedDate = DateTime.Now;
                        }
                    }

                    await _context.SaveChangesAsync();
                    //await transaction.CommitAsync();
                    long eventId = _eventLogService.LogEvent(2, "", groupConfig.ModuleId, groupConfig.MenuId, "Update", $"Submit Group configuration Button Clicked", groupConfig.LoginUserId);
                    _context.AddAuditLogs(eventId, 2, "", groupConfig.ModuleId, groupConfig.MenuId, groupConfig.LoginUserId, oldgroupconfigdata, groupConfig);
                    //_context.AddAuditLogs(eventId, 1, "", groupConfig.ModuleId, groupConfig.MenuId, groupConfig.LoginUserId, oldgroupwisemasterdata, groupConfig.GroupwiseMaster);
                    return existingGroupConfig;
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    //await transaction.RollbackAsync();
                    await _errorLogService.LogErrorAsync(groupConfig.ModuleId, groupConfig.MenuId, "UpdateGroupConfig - Repository", ex.Message, ex.StackTrace, groupConfig.LoginUserId);
                    throw;
                }
            //}
        }


    }
}
