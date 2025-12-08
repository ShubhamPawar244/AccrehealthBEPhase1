using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.Common;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Services.Implementation.Common
{
    public class FormBuilderDataService : IFormBuilderDataService
    {
        private readonly AppDbContext _context;
        private readonly IFormBuilderDataRepo _formBuilderDataRepository;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;

        public FormBuilderDataService(AppDbContext context, IFormBuilderDataRepo formBuilderDataRepository, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
            _formBuilderDataRepository = formBuilderDataRepository;
        }

        public async Task<Result> SaveFormBuilder(FormBuilder formBuilder)
        {
            try
            {
                var menuName = await _context.Menu.Where(x => x.MenuId == formBuilder.MenuId).Select(x => x.MenuName).FirstOrDefaultAsync();
                long eventId = _eventLogService.LogEvent(formBuilder.HeaderFacilityId, "",formBuilder.ModuleId, formBuilder.MenuId, "Create/Update", $"Save Form Builder : {menuName}", formBuilder.LoginUserId);

                var saveFormBuilder = await _formBuilderDataRepository.SaveFormBuilder(formBuilder);

                return new Result
                {
                    Message = Message.Submit,
                    Status = Status.Success,
                    Data = saveFormBuilder
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(formBuilder.ModuleId, formBuilder.MenuId, "Form Builder", "Save Form Builder", ex.Message, formBuilder.LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> GetFormBuilderById(int MenuId, long LoginUserId, int ModuleId, long HeaderFacility, int? Tabs)
        {
            var existingFormBuilder = await (from um in _context.FormBuilderData
           .Where(u => u.MenuId == MenuId && u.IsDelete == false)
           .DefaultIfEmpty()
                                          select um).FirstOrDefaultAsync();

            if (existingFormBuilder == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = MenuId.ToString()

                };
            }
            
            try
            {
                string menuName = await (from um in _context.Menu
                .Where(u => u.MenuId == MenuId)
                                             select um.MenuName).FirstOrDefaultAsync();

                var formBuilderList = await _formBuilderDataRepository.GetFormBuilderDatabyID(MenuId, LoginUserId, ModuleId, Tabs);

                await _eventLogService.LogEventAsync(HeaderFacility, "",ModuleId, MenuId, "Get Form Builder By Id", $"Searched for Form Builder - {menuName} ", (int)LoginUserId);

                return new Result
                {
                    Message = Message.Fetch,
                    Status = Status.Success,
                    Data = formBuilderList
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(ModuleId, MenuId, "Form Builder", "Get Form Builder By Id - Service", ex.Message, (int)LoginUserId);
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
