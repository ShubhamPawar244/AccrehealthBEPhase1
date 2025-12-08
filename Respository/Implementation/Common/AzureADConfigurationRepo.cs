using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Services.Contracts.Common;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Respository.Implementation.Common
{
    public class AzureADConfigurationRepo : IAzureADConfigurationRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public AzureADConfigurationRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<AzureADConfiguration>> GetAzureADConfiguration()
        {
            try
            {
                var azureADConfig = await _context.AzureADConfiguration.ToListAsync();

                return azureADConfig;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<AzureADConfiguration>> SaveAzureAD(int ADConfigurationId, List<AzureADConfiguration> azureADConfigurations)
        {
            try
            {
                var existData = GetAzureADConfiguration().Result;

                foreach (var staff in existData)
                {
                    _context.AzureADConfiguration.Remove(staff);
                    await _context.SaveChangesAsync();
                }

                foreach (var azureAD in azureADConfigurations)
                {
                    AzureADConfiguration azureADConfig = new AzureADConfiguration(); azureADConfig.ADConfigurationId = ADConfigurationId;
                    azureADConfig.ClientId = azureAD.ClientId; azureADConfig.TenantId = azureAD.TenantId; azureADConfig.ClientSecret = azureAD.ClientSecret;
                    azureADConfig.CompanyId = azureAD.CompanyId;

                    _context.AzureADConfiguration.Add(azureADConfig);
                    await _context.SaveChangesAsync();
                }

                return azureADConfigurations;
            }
            catch (DbUpdateException ex)
            {
                return null;
            }

        }
    }
}
