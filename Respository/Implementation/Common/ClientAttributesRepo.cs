using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Services.Contracts.Common;
using System.Linq;

namespace WebAPI.Respository.Implementation.Common
{
    public class ClientAttributesRepo : IClientAttributesRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public ClientAttributesRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _errorLogService = errorLogService;
            _eventLogService = eventLogService;
        }

        public async Task<List<ClientAttributes>> GetAllClientAttributes()
        {
            try
            {
                var clientAttributes = await _context.ClientAttributes.ToListAsync();

                return clientAttributes;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<ClientAttributes>> UpdateClientAttributes(List<ClientAttributes> clientAttributes, long LoginUserId, ADConfiguration adConfiguration, long eventId)
        {
            try
            {
                var existData = GetAllClientAttributes().Result;

                foreach (var attribute in existData)
                {
                    attribute.IsRequiredByClient = clientAttributes.Where(x => x.ClientAttributesId == attribute.ClientAttributesId).Select(x => x.IsRequiredByClient).FirstOrDefault();
                    attribute.ModifiedDate = DateTime.Now; attribute.ModifiedBy = LoginUserId;
                    _context.ClientAttributes.Update(attribute);
                    if (eventId > 0)
                        _context.AddAuditLogs(eventId, adConfiguration.HeaderFacilityId, "", adConfiguration.ModuleId, adConfiguration.MenuId, adConfiguration.LoginUserId, clientAttributes.Where(x => x.ClientAttributesId == attribute.ClientAttributesId).FirstOrDefault(), attribute);
                    await _context.SaveChangesAsync();
                }

                return clientAttributes;
            }
            catch (DbUpdateException ex)
            {
                return null;
            }

        }

        public async Task<List<ClientAttributes>> GetRequiredClientAttributes(string adIdentityProvider)
        {
            try
            {
                var clientAttributes = await _context.ClientAttributes.Where(x => x.ADIdentityProvider == adIdentityProvider && x.IsRequiredByClient == true).ToListAsync();

                return clientAttributes;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
