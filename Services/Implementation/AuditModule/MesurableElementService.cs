using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Repositories.AuditModule;
using WebAPI.Models.Common;
using WebAPI.Services.Contracts.AuditModule;

namespace WebAPI.Services.AuditModule
{
    public class MeasurableElementService : IMeasurableElementService
    {
        private readonly IMeasurableElementRepository _meRepository;
        private readonly IAMTemplateRepository _templateRepository;
        private readonly IAMStandardRepository _standardRepository;

        public MeasurableElementService(
            IMeasurableElementRepository meRepository,
            IAMTemplateRepository templateRepository,
            IAMStandardRepository standardRepository)
        {
            _meRepository = meRepository;
            _templateRepository = templateRepository;
            _standardRepository = standardRepository;
        }

        public async Task<Result> GetMEsByTemplateIdAsync(int templateId)
{
    if (templateId <= 0)
        return new Result { Status = Status.Failure, Message = "Invalid template ID", Data = null };

    if (!await TemplateExistsAsync(templateId))
        return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

    var mes = await _meRepository.GetByTemplateIdAsync(templateId);
    mes = mes.Where(me => !me.IsDeleted).OrderBy(x => x.DisplayOrder).ToList();

    // This line loads real Metrics
    await _meRepository.LoadMetricsForMeasurableElementsAsync(mes);

    return new Result
    {
        Status = Status.Success,
        Message = Message.Fetch,
        Data = mes
    };
}

        public async Task<Result> GetMEsByStandardIdAsync(int standardId)
        {
            

              if (standardId <= 0)
        return new Result { Status = Status.Failure, Message = "Invalid standard ID", Data = null };

    if (!await StandardExistsAsync(standardId))
        return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

    var mes = await _meRepository.GetByStandardIdAsync(standardId);
    mes = mes.Where(me => !me.IsDeleted).ToList();

    await _meRepository.LoadMetricsForMeasurableElementsAsync(mes);

    // Find templateId dynamically from standardId
    var templateId = await _meRepository.GetTemplateIdByStandardIdAsync(standardId);
    if (templateId <= 0)
        return new Result { Status = Status.Success, Message = "No template found for standard", Data = null };

    // Fetch Compliance & Metrics for this template
    var compliances = await _meRepository.GetCompliancesByTemplateIdAsync(templateId);
    var metrics = await _meRepository.GetMetricsByTemplateIdAsync(templateId);

    //Build combined result
    var resultData = new
    {
        TemplateId = templateId,
        StandardId = standardId,
        MeasurableElements = mes,
        Compliances = compliances,
        Metrics = metrics
    };

    return new Result
    {
        Status = Status.Success,
        Message = Message.Fetch,
        Data = resultData
    };
        }

        public async Task<Result> GetMEByIdAsync(int standardId, int id)
{
    if (standardId <= 0 || id <= 0)
        return new Result { Status = Status.Failure, Message = "Invalid standard ID or measurable element ID", Data = null };

    if (!await StandardExistsAsync(standardId))
        return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

    var me = await _meRepository.GetByIdAsync(standardId, id);
    if (me == null || me.IsDeleted)
        return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

    // Add this line to load metrics for single item
    await _meRepository.LoadMetricsForMeasurableElementsAsync(new[] { me });

    return new Result
    {
        Status = Status.Success,
        Message = Message.Fetch,
        Data = me  // Now includes full Metrics list
    };
}

        public async Task<Result> CreateMEAsync(int standardId, am_MeasurableElement measurableElement)
        {
            if (standardId <= 0 || measurableElement == null)
                return new Result { Status = Status.Failure, Message = Message.InvalidPayload, Data = null };

            if (!await StandardExistsAsync(standardId))
                return new Result { Status = Status.Failure, Message = Message.NoRecord, Data = null };

            var templateId = await _meRepository.GetTemplateIdByStandardIdAsync(standardId);
            if (templateId <= 0 )
                return new Result { Status = Status.Success, Message = "No template found for the standard", Data = null };

            if (string.IsNullOrEmpty(measurableElement.name))
                return new Result { Status = Status.Failure, Message = "Measurable element name is required", Data = null };

            if (string.IsNullOrEmpty(measurableElement.code))
                return new Result { Status = Status.Failure, Message = "Measurable element code is required", Data = null };

            if (await _meRepository.MECodeExistsInTemplateAsync(templateId, measurableElement.code))
                return new Result { Status = Status.Failure, Message = Message.Exist, Data = null };

            measurableElement.TemplateId = templateId;
            measurableElement.Standard_Id = standardId;
            measurableElement.Created_DateTime = DateTime.UtcNow;
            measurableElement.CreatedBy = measurableElement.LoginUserId;
            measurableElement.IsDeleted = false;

            if (string.IsNullOrEmpty(measurableElement.MetricIds))
        measurableElement.MetricIds = string.Empty;

            var createdME = await _meRepository.CreateAsync(measurableElement);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Add,
                Data = createdME
            };
        }

        public async Task<Result> UpdateMEAsync(int standardId, int id, am_MeasurableElement measurableElement)
        {
            if (standardId <= 0 || id <= 0 || measurableElement == null)
                return new Result { Status = Status.Failure, Message = Message.InvalidPayload, Data = null };

            var existingME = await _meRepository.GetByIdAsync(standardId, id);
            if (existingME == null || existingME.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            if (string.IsNullOrEmpty(measurableElement.name))
                return new Result { Status = Status.Failure, Message = "Measurable element name is required", Data = null };

            if (string.IsNullOrEmpty(measurableElement.code))
                return new Result { Status = Status.Failure, Message = "Measurable element code is required", Data = null };

            if (measurableElement.code != existingME.code  && await _meRepository.MECodeExistsInTemplateAsync(existingME.TemplateId, measurableElement.code))
                return new Result { Status = Status.Failure, Message = Message.Exist, Data = null };

            existingME.code = measurableElement.code;
            existingME.name = measurableElement.name;
            existingME.description = measurableElement.description;
            existingME.UpdatedBy = measurableElement.LoginUserId;
            existingME.DisplayOrder = measurableElement.DisplayOrder;
            existingME.Updated_DateTime = DateTime.UtcNow;
            existingME.RequirementLevel = measurableElement.RequirementLevel;
existingME.MetricIds = string.IsNullOrWhiteSpace(measurableElement.MetricIds) ? string.Empty : measurableElement.MetricIds;
            await _meRepository.UpdateMEAsync(existingME);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Update,
                Data = existingME
            };
        }

        public async Task<Result> DeleteMEAsync(int standardId, int id)
        {
            if (standardId <= 0 || id <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid standard ID or measurable element ID", Data = null };

            var me = await _meRepository.GetByIdAsync(standardId, id);
            if (me == null || me.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            await _meRepository.DeleteMEByIdAsync(id);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Delete,
                Data = null
            };
        }

        public async Task<Result> UpdateMEDisplayOrderAsync(int standardId, int id, int displayOrder)
        {
            if (standardId <= 0 || id <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid standard ID or measurable element ID", Data = null };

            if (displayOrder < 0)
                return new Result { Status = Status.Failure, Message = "Display order cannot be negative", Data = null };

            var me = await _meRepository.GetByIdAsync(standardId, id);
            if (me == null || me.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            await _meRepository.UpdateMEOrderAsync(id, displayOrder);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Update,
                Data = null
            };
        }

        public async Task<Result> ReorderMEsAsync(int standardId, Dictionary<int, int> meOrders)
        {
            if (standardId <= 0 || meOrders == null || !meOrders.Any())
                return new Result { Status = Status.Failure, Message = Message.InvalidPayload, Data = null };

            if (!await StandardExistsAsync(standardId))
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            var templateId = await _meRepository.GetTemplateIdByStandardIdAsync(standardId);
            if (templateId <= 0)
                return new Result { Status = Status.Success, Message = "No template found for the standard", Data = null };

            var mes = await _meRepository.GetByStandardIdAsync(standardId);
            var invalidIds = meOrders.Keys.Except(mes.Where(me => !me.IsDeleted).Select(me => me.Id)).ToList();
            if (invalidIds.Any())
                return new Result { Status = Status.Failure, Message = $"Invalid measurable element IDs provided: {string.Join(", ", invalidIds)}", Data = null };

            if (meOrders.Values.Any(order => order < 0))
                return new Result { Status = Status.Failure, Message = "Display order cannot be negative", Data = null };

            await _meRepository.BulkUpdateMEOrdersAsync(meOrders);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Update,
                Data = null
            };
        }

        public async Task<bool> TemplateExistsAsync(int templateId)
        {
            if (templateId <= 0)
                return false;

            return await _templateRepository.TemplateExistsAsync(templateId);
        }

        public async Task<bool> StandardExistsAsync(int standardId)
        {
            if (standardId <= 0)
                return false;

            return await _standardRepository.StandardExistsAsync(standardId);
        }
    }
}