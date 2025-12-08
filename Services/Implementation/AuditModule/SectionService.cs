
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Repositories.AuditModule;
using WebAPI.Models.Common;
using QRCoder;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using WebAPI.Models.Common;

using WebAPI.Services.Contracts.AuditModule;


namespace WebAPI.Services.AuditModule
{ 
    public class SectionService : ISectionService
    {
        private readonly IAMSectionRepository _sectionRepository; private readonly IAMTemplateRepository _templateRepository;
        public SectionService(
            IAMSectionRepository sectionRepository,
            IAMTemplateRepository templateRepository)
        {
            _sectionRepository = sectionRepository;
            _templateRepository = templateRepository;
        }

        public async Task<Result> GetSectionsByTemplateIdAsync(int templateId)
        {
            if (templateId <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid template ID", Data = null };

            if (!await TemplateExistsAsync(templateId))
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            var template = await _templateRepository.GetByIdAsync(templateId);
            if (template == null || template.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            var sections = await _sectionRepository.GetByTemplateIdAsync(templateId);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Fetch,
                Data = sections
            };
        }

        public async Task<Result> GetSectionByIdAsync(int templateId, int id)
        {
            if (templateId <= 0 || id <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid template or section ID", Data = null };

            if (!await TemplateExistsAsync(templateId))
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            var template = await _templateRepository.GetByIdAsync(templateId);
            if (template == null || template.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            var section = await _sectionRepository.GetByIdAsync(id);
            if (section == null || section.TemplateId != templateId || section.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            return new Result
            {
                Status = Status.Success,
                Message = Message.Fetch,
                Data = section
            };
        }

        public async Task<Result> CreateSectionAsync(int templateId, AM_Section section)
        {
            if (templateId <= 0 || section == null)
                return new Result { Status = Status.Failure, Message = Message.InvalidPayload, Data = null };

            if (!await TemplateExistsAsync(templateId))
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            var template = await _templateRepository.GetByIdAsync(templateId);
            if (template == null || template.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            if (template.Type == "Accreditation")
                return new Result
                {
                    Status = Status.Failure,
                    Message = "Sections are not allowed for Accreditation",
                    Data = null
                };

            if (template.HasChapters)
                return new Result
                {
                    Status = Status.Failure,
                    Message = "Failed to add section.",
                    Data = null
                };
           
            
            if (string.IsNullOrEmpty(section.Name))
                return new Result { Status = Status.Failure, Message = "Section name is required", Data = null };

            if (await _sectionRepository.SectionNameExistsInScopeAsync(templateId, section.Name))
                return new Result { Status = Status.Failure, Message = Message.Exist, Data = null };

            section.TemplateId = templateId;
            section.CreatedAt = DateTime.UtcNow;
            section.CreatedBy = section.LoginUserId;
            section.IsDeleted = false;

            var createdSection = await _sectionRepository.CreateAsync(section);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Add,
                Data = createdSection
            };
        }

        public async Task<Result> UpdateSectionAsync(int templateId, int id, AM_Section section)
        {
            if (templateId <= 0 || id <= 0 || section == null)
                return new Result { Status = Status.Failure, Message = Message.InvalidPayload, Data = null };

            if (!await TemplateExistsAsync(templateId))
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            var template = await _templateRepository.GetByIdAsync(templateId);
            if (template == null || template.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            var existingSection = await _sectionRepository.GetByIdAsync(id);
            if (existingSection == null || existingSection.TemplateId != templateId || existingSection.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            if (string.IsNullOrEmpty(section.Name))
                return new Result { Status = Status.Failure, Message = "Section name is required", Data = null };

            if (section.Name != existingSection.Name &&
                await _sectionRepository.SectionNameExistsInScopeAsync(templateId, section.Name))
                return new Result { Status = Status.Failure, Message = Message.Exist, Data = null };

            existingSection.Name = section.Name;
            existingSection.Description = section.Description;
            existingSection.DisplayOrder = section.DisplayOrder;
            existingSection.UpdatedAt = DateTime.UtcNow;
            existingSection.UpdatedBy = existingSection.LoginUserId;

            await _sectionRepository.UpdateSectionAsync(existingSection);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Update,
                Data = existingSection
            };
        }

        public async Task<Result> DeleteSectionAsync(int templateId, int id)
        {
            if (templateId <= 0 || id <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid template or section ID", Data = null };

            if (!await TemplateExistsAsync(templateId))
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            var template = await _templateRepository.GetByIdAsync(templateId);
            if (template == null || template.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            var section = await _sectionRepository.GetByIdAsync(id);
            if (section == null || section.TemplateId != templateId || section.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            await _sectionRepository.DeleteSectionByIdAsync(id);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Delete,
                Data = null
            };
        }

        public async Task<Result> UpdateSectionDisplayOrderAsync(int templateId, int id, int displayOrder)
        {
            if (templateId <= 0 || id <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid template or section ID", Data = null };

            if (displayOrder < 0)
                return new Result { Status = Status.Failure, Message = "Display order cannot be negative", Data = null };

            if (!await TemplateExistsAsync(templateId))
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            var template = await _templateRepository.GetByIdAsync(templateId);
            if (template == null || template.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            var section = await _sectionRepository.GetByIdAsync(id);
            if (section == null || section.TemplateId != templateId || section.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            await _sectionRepository.UpdateSectionOrderAsync(id, displayOrder);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Update,
                Data = null
            };
        }

        public async Task<bool> TemplateExistsAsync(int templateId)
        {
            return await _templateRepository.TemplateExistsAsync(templateId);
        }
    }
}