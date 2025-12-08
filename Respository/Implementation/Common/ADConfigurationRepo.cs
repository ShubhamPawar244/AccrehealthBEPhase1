using DocumentFormat.OpenXml.Presentation;
using Microsoft.EntityFrameworkCore;
using System;
using System.Reflection;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Services.Contracts.Common;
using System.Linq;
using WebAPI.Respository.Contracts.MainMaster;
using Microsoft.Extensions.Logging;

namespace WebAPI.Respository.Implementation.Common
{
    public class ADConfigurationRepo : IADConfigurationRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;
        private readonly IDataSyncNotifiedStaffsRepo _dataSyncNotifiedStaffsRepository;
        private readonly IClientAttributesRepo _clientAttributesRepository;
        private readonly IAzureADConfigurationRepo _azureADConfigurationRepository;
        private readonly ICompanyRepo _companyRepository;
        private readonly IFacilityRepo _facilityRepository;

        public ADConfigurationRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService,IDataSyncNotifiedStaffsRepo dataSyncNotifiedStaffsRepository, IClientAttributesRepo clientAttributesRepository, IAzureADConfigurationRepo azureADConfigurationRepository, ICompanyRepo companyRepository, IFacilityRepo facilityRepository)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
            _dataSyncNotifiedStaffsRepository = dataSyncNotifiedStaffsRepository;
            _clientAttributesRepository = clientAttributesRepository;
            _azureADConfigurationRepository = azureADConfigurationRepository;
            _companyRepository = companyRepository;
            _facilityRepository = facilityRepository;
        }

        public async Task<ADConfiguration> GetADConfiguration()
        {
            try
            {
                var adConfig = await _context.ADConfiguration.FirstOrDefaultAsync();

                if (adConfig != null)
                {
                    adConfig.DataSyncNotifiedStaffs = await _dataSyncNotifiedStaffsRepository.GetDataSyncNotifiedStaffs();
                    adConfig.AzureADConfiguration = await _azureADConfigurationRepository.GetAzureADConfiguration();
                }
                else { adConfig = new ADConfiguration(); }

                adConfig.ClientAttributes = await _clientAttributesRepository.GetAllClientAttributes();
                adConfig.CompanyList = await _companyRepository.GetAllCompanyList();
                adConfig.FacilityList = await _facilityRepository.GetAllFacilityList();

                return adConfig;
            }
            catch (Exception ex)
            {
               return null;
            }
        }

        public async Task<ADConfiguration> CreateADConfiguration(ADConfiguration adConfiguration)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                adConfiguration.CreatedDate = DateTime.Now;
                adConfiguration.CreatedBy = adConfiguration.LoginUserId;
                adConfiguration.ModifiedBy = null; adConfiguration.ModifiedDate = null;
                _context.ADConfiguration.Add(adConfiguration);
                await _context.SaveChangesAsync();

                if (adConfiguration.ADIdentityProvider == "Azure")
                {
                    var saveAzureConfig = _azureADConfigurationRepository.SaveAzureAD(adConfiguration.ADConfigurationId, adConfiguration.AzureADConfiguration).Result;

                    if (saveAzureConfig == null)
                    {
                        await transaction.RollbackAsync();
                        return null;
                    }
                }

                var saveNotifyStaffs = _dataSyncNotifiedStaffsRepository.SaveNotifyStaffs(adConfiguration.ADConfigurationId, adConfiguration.DataSyncNotifiedStaffs).Result;
                var saveClientAttributes = _clientAttributesRepository.UpdateClientAttributes(adConfiguration.ClientAttributes, adConfiguration.LoginUserId, adConfiguration, 0).Result;

                if (saveNotifyStaffs == null || saveClientAttributes == null)
                {
                    await transaction.RollbackAsync();
                    return null;
                }
                
                await transaction.CommitAsync();
                return adConfiguration;
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();
                await _errorLogService.LogErrorAsync(adConfiguration.ModuleId, adConfiguration.MenuId, "CreateADConfiguration - Repository", ex.Message, ex.StackTrace, adConfiguration.LoginUserId);
                return null;
            }

        }

        public async Task<ADConfiguration> UpdateADConfiguration(ADConfiguration adConfiguration)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var existingADConfiguration = await _context.ADConfiguration.FindAsync(adConfiguration.ADConfigurationId);
            var existingNotifyStaff = await _context.DataSyncNotifiedStaffs.FindAsync(adConfiguration.ADConfigurationId);

            long eventId = _eventLogService.LogEvent(adConfiguration.HeaderFacilityId, "",adConfiguration.ModuleId, adConfiguration.MenuId, "Update", $"Update Button Clicked for AD Configuration", adConfiguration.LoginUserId);

            if (existingADConfiguration == null)
            {
                return null; // AD Configuration not found
            }
            
            var originalADConfiguration = existingADConfiguration.Clone(); // Cloning original for comparison           

            // Set metadata for tracking
            adConfiguration.ModifiedBy = adConfiguration.LoginUserId;
            adConfiguration.ModifiedDate = DateTime.Now;
            adConfiguration.CreatedBy = existingADConfiguration.CreatedBy;
            adConfiguration.CreatedDate = existingADConfiguration.CreatedDate;

            // Update the values from the provided Department Group object
            _context.Entry(existingADConfiguration).CurrentValues.SetValues(adConfiguration);
            try
            {

                await _context.SaveChangesAsync();

                await _context.SaveChangesAsync();

                if (adConfiguration.ADIdentityProvider == "Azure")
                {
                    var saveAzureConfig = _azureADConfigurationRepository.SaveAzureAD(adConfiguration.ADConfigurationId, adConfiguration.AzureADConfiguration).Result;

                    if (saveAzureConfig == null)
                    {
                        await transaction.RollbackAsync();
                        return null;
                    }
                }

                var saveNotifyStaffs = _dataSyncNotifiedStaffsRepository.SaveNotifyStaffs(adConfiguration.ADConfigurationId, adConfiguration.DataSyncNotifiedStaffs).Result;
                var saveClientAttributes = _clientAttributesRepository.UpdateClientAttributes(adConfiguration.ClientAttributes, adConfiguration.LoginUserId, adConfiguration, eventId).Result;

                if (saveNotifyStaffs == null || saveClientAttributes == null)
                {
                    await transaction.RollbackAsync();
                    return null;
                }

                _context.AddAuditLogs(eventId, adConfiguration.HeaderFacilityId, "", adConfiguration.ModuleId, adConfiguration.MenuId, adConfiguration.LoginUserId, originalADConfiguration, adConfiguration);
                await transaction.CommitAsync();

                return adConfiguration;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await _errorLogService.LogErrorAsync(adConfiguration.ModuleId, adConfiguration.MenuId, "UpdateADConfiguration - Repository", ex.Message, ex.StackTrace, adConfiguration.LoginUserId);

                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
