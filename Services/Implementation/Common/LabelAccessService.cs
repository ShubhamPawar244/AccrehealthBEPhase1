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
using WebAPI.Services.Contracts.Common;

namespace WebAPI.Services.Implementation.Common
{
    public class LabelAccessService : ILabelAccessService
    {
        private readonly ILabelAccessRepo _moduleRepository;

        //Constructor Dependency Injection 
        public LabelAccessService(ILabelAccessRepo moduleRepository)
        {
            _moduleRepository = moduleRepository;
        }

        public async Task<object> getLabelDetail(int MenuId, int ModuleId)
        {
            return await _moduleRepository.getLabelDetail(MenuId, ModuleId);
        }

        public async Task<object> getFieldAccess(int MenuId, int ModuleId)
        {
            return await _moduleRepository.getFieldAccess(MenuId, ModuleId);
        }
    }
}
