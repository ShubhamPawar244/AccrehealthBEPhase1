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
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using Microsoft.IdentityModel.Tokens;
using WebAPI.Helpers.Common;
using Azure.Core;
namespace WebAPI.Respository.Implementation.MainMaster
{
    public class V1V2IntegrationRepo : IV1V2IntegrationRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public V1V2IntegrationRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        public async Task<PaginatedResponse<Integartion>> GetAllIntegration(IntegrationListParams integrationListParams)
        {
            try
            {

                var query = from a in _context.IntegrationHeader
                            join b in _context.IntegrationLine
                                on a.IntegrationLogId equals b.Log_H_Id into joined
                            from b in joined.DefaultIfEmpty() // Left join
                            where !integrationListParams.LogDate.HasValue
                                  || a.CreatedDate.Date == integrationListParams.LogDate.Value.Date
                            orderby a.CreatedDate descending
                            select new Integartion
                            {
                                IntegrationLogId=a.IntegrationLogId,
                                LogDate = a.CreatedDate,
                                Master = a.MasterRecord,
                                FileName = a.FileName,
                                Status=a.Status,
                                TotalRecord = a.TotalRecord,
                                SuccessRecord = a.SuccessRecord,
                                FailedRecord = a.FailedRecord
                                
                            };
                var totalRecords = await query.CountAsync();

                // If no records found, return an empty response with TotalPages set to 0
                if (totalRecords == 0)
                {
                    return new PaginatedResponse<Integartion>
                    {
                        TotalPages = 0,
                        TotalRecords = 0,
                        Records = new List<Integartion>()
                    };
                }

                // Calculate total pages
                var totalPages = (int)Math.Ceiling(totalRecords / (double)integrationListParams.PageSize);

                // Fetch the paginated records
                var paginatedRecords = await query
                    .Skip((integrationListParams.PageIndex - 1) * integrationListParams.PageSize)
                    .Take(integrationListParams.PageSize)
                    .ToListAsync();

                return new PaginatedResponse<Integartion>
                {
                    TotalPages = totalPages,
                    TotalRecords = totalRecords,
                    Records = paginatedRecords
                };
            }
            catch (Exception ex)
            {
                // Log the error details
                await _errorLogService.LogErrorAsync(integrationListParams.ModuleId, integrationListParams.MenuId, "GetAllIntegration", ex.Message, ex.StackTrace, integrationListParams.LoginUserId);
                throw;
            }
        }

        public async Task<List<object>> DownloadData(IntegrationListParams integrationListParams)
        {
            try
            {
                var query = from a in _context.IntegrationHeader
                            join b in _context.IntegrationLine
                                on a.IntegrationLogId equals b.Log_H_Id into joined
                            from b in joined.DefaultIfEmpty() // Left join
                            where a.IntegrationLogId==integrationListParams.IntegrationLogId
                            select new Integartion
                            {
                                LogDate = a.CreatedDate,
                                Master = a.MasterRecord,
                                FileName = a.FileName,
                                Status = a.Status,
                                TotalRecord = a.TotalRecord,
                                SuccessRecord = a.SuccessRecord,
                                FailedRecord = a.FailedRecord,
                                RowNo=b.RowNo,
                                RecordInfo = b.RecordInfo,
                                ErrorDescription=b.ErrorDescription
                            };

                var resultList = await query.ToListAsync();
                // Apply serial numbers on the client side
                var processedResults = resultList
                    .Select((item, index) => new
                    {
                        SNo = index + 1, // Serial number starting from 1
                        item.LogDate,
                        item.Master,
                        item.FileName,
                        item.Status,
                        item.TotalRecord,
                        item.SuccessRecord,
                        item.FailedRecord,
                        item.RowNo,
                        item.RecordInfo,
                        item.ErrorDescription
                    })
                    .ToList();

                return processedResults.Cast<object>().ToList();
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(
                    integrationListParams.ModuleId,
                    integrationListParams.MenuId,
                    "IntegrationLogDownloadData - Repository",
                    ex.Message,
                    ex.StackTrace,
                    integrationListParams.LoginUserId
                );
                throw;
            }
        }
    }
}
