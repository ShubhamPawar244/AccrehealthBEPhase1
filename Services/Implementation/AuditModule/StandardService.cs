using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Repositories.AuditModule;
using WebAPI.Models.Common;

namespace WebAPI.Services.AuditModule
{
    public class StandardService : IStandardService
    {
        private readonly IAMStandardRepository _standardRepository;
        private readonly IAMTemplateRepository _templateRepository;
        private readonly IAMChapterRepository _chapterRepository;

        

        public StandardService(
            IAMStandardRepository standardRepository,
            IAMTemplateRepository templateRepository,
            IAMChapterRepository chapterRepository)
        {
            _standardRepository = standardRepository;
            _templateRepository = templateRepository;
            _chapterRepository = chapterRepository;
        }

        public async Task<Result> GetStandardsByChapterIdAsync(int chapterId)
        {
            if (chapterId <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid chapter ID", Data = null };

            if (!await ChapterExistsAsync(chapterId))
                return new Result { Status = Status.Failure, Message = "Chapter not found", Data = null };

            var standards = await _standardRepository.GetByChapterIdAsync(chapterId);
            standards = standards.Where(s => !s.IsDeleted).ToList();
            
            return new Result
            {
                Status = Status.Success,
                Message = standards.Any() ? Message.Fetch : Message.NoRecord,
                Data = standards
            };
        }

        public async Task<Result> GetStandardByIdAsync(int chapterId, int id)
        {
            if (chapterId <= 0 || id <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid chapter or standard ID", Data = null };

            if (!await ChapterExistsAsync(chapterId))
                return new Result { Status = Status.Failure, Message = "Chapter not found", Data = null };

            var standard = await _standardRepository.GetByIdAsync(id);
            if (standard == null || standard.ChapterId != chapterId || standard.IsDeleted)
                return new Result { Status = Status.Failure, Message = "Standard not found", Data = null };

            return new Result
            {
                Status = Status.Success,
                Message = Message.Fetch,
                Data = standard
            };
        }

        public async Task<Result> CreateStandardAsync(int chapterId, AM_Standard standard)
        {
            // Validate input parameters
            if (chapterId <= 0 || standard == null)
                return new Result { Status = Status.Failure, Message = Message.InvalidPayload, Data = null };

            // Validate chapter existence
            var chapter = await _chapterRepository.GetByIdAsync(chapterId);
            if (chapter == null || chapter.IsDeleted)
                return new Result { Status = Status.Failure, Message = "Chapter not found", Data = null };
            var template = await _templateRepository.GetByIdAsync(chapter.TemplateId);
            if (template.Type == "Non-Accreditation" && template.HasChapters == true) template.HasSections = false;
            
            
            // Validate standard fields
            if (string.IsNullOrWhiteSpace(standard.name))
                return new Result { Status = Status.Failure, Message = "Standard name is required", Data = null };

            if (string.IsNullOrWhiteSpace(standard.code))
                return new Result { Status = Status.Failure, Message = "Standard code is required", Data = null };

            // Check if standard code already exists in the same template
            var existingStandards = await _standardRepository.GetByTemplateIdAsync(chapter.TemplateId);
            if (existingStandards.Any(s => s.code == standard.code  && !s.IsDeleted))
                return new Result { Status = Status.Failure, Message = "Standard code already exists in this template", Data = null };

            if (existingStandards.Any(s =>  s.name == standard.name && !s.IsDeleted))
                return new Result { Status = Status.Failure, Message = "Standard name already exists in this template", Data = null };

            // Set properties
            standard.TemplateId = chapter.TemplateId;
            standard.ChapterId = chapterId;
            standard.CreatedAt = DateTime.UtcNow;
            standard.CreatedBy = chapter.LoginUserId;
            standard.IsDeleted = false;


            // Set default display order if not provided
            if (standard.DisplayOrder == 0)
            {
                var maxOrder = existingStandards.Where(s => !s.IsDeleted).Max(s => (int?)s.DisplayOrder) ?? 0;
                standard.DisplayOrder = maxOrder + 1;
            }

            
            // Save to repository
            var createdStandard = await _standardRepository.CreateAsync(standard);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Add,
                Data = createdStandard
            };
        }

        public async Task<Result> UpdateStandardAsync(int chapterId, int id, AM_Standard standard)
        {
            if (chapterId <= 0 || id <= 0 || standard == null)
                return new Result { Status = Status.Failure, Message = Message.InvalidPayload, Data = null };

            if (!await ChapterExistsAsync(chapterId))
                return new Result { Status = Status.Failure, Message = "Chapter not found", Data = null };

            var existingStandard = await _standardRepository.GetByIdAsync(id);
            if (existingStandard == null || existingStandard.ChapterId != chapterId || existingStandard.IsDeleted)
                return new Result { Status = Status.Failure, Message = "Standard not found", Data = null };

            if (string.IsNullOrWhiteSpace(standard.name))
                return new Result { Status = Status.Failure, Message = "Standard name is required", Data = null };

            if (string.IsNullOrWhiteSpace(standard.code))
                return new Result { Status = Status.Failure, Message = "Standard code is required", Data = null };

            // Check if standard code already exists (excluding current standard)
            var existingStandards = await _standardRepository.GetByTemplateIdAsync(existingStandard.TemplateId);
            if (existingStandards.Any(s => s.code == standard.code && s.Id != id && !s.IsDeleted))
                return new Result { Status = Status.Failure, Message = "Standard code already exists in this template", Data = null };

            // Update properties
            existingStandard.code = standard.code;
            existingStandard.name = standard.name;
            existingStandard.description = standard.description;
            existingStandard.DisplayOrder = standard.DisplayOrder;
            existingStandard.UpdatedBy = standard.LoginUserId;
            existingStandard.UpdatedAt = DateTime.UtcNow;
            existingStandard.RequirementLevel = standard.RequirementLevel;

            await _standardRepository.UpdateStandardAsync(existingStandard);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Update,
                Data = existingStandard
            };
        }

        public async Task<Result> DeleteStandardAsync(int chapterId, int id)
        {
            if (chapterId <= 0 || id <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid chapter or standard ID", Data = null };

            if (!await ChapterExistsAsync(chapterId))
                return new Result { Status = Status.Failure, Message = "Chapter not found", Data = null };

            var standard = await _standardRepository.GetByIdAsync(id);
            if (standard == null || standard.ChapterId != chapterId || standard.IsDeleted)
                return new Result { Status = Status.Failure, Message = "Standard not found", Data = null };

            var deleted = await _standardRepository.DeleteStandardByIdAsync(id);
            if (!deleted)
                return new Result { Status = Status.Failure, Message = "Failed to delete standard", Data = null };

            return new Result
            {
                Status = Status.Success,
                Message = Message.Delete,
                Data = null
            };
        }

        public async Task<Result> UpdateStandardDisplayOrderAsync(int chapterId, int id, int displayOrder)
        {
            if (chapterId <= 0 || id <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid chapter or standard ID", Data = null };

            if (displayOrder < 0)
                return new Result { Status = Status.Failure, Message = "Display order cannot be negative", Data = null };

            if (!await ChapterExistsAsync(chapterId))
                return new Result { Status = Status.Failure, Message = "Chapter not found", Data = null };

            var standard = await _standardRepository.GetByIdAsync(id);
            if (standard == null || standard.ChapterId != chapterId || standard.IsDeleted)
                return new Result { Status = Status.Failure, Message = "Standard not found", Data = null };

            await _standardRepository.UpdateStandardOrderAsync(id, displayOrder);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Update,
                Data = null
            };
        }

        public async Task<Result> ReorderStandardsAsync(int chapterId, Dictionary<int, int> standardOrders)
        {
            if (chapterId <= 0 || standardOrders == null || !standardOrders.Any())
                return new Result { Status = Status.Failure, Message = Message.InvalidPayload, Data = null };

            if (!await ChapterExistsAsync(chapterId))
                return new Result { Status = Status.Failure, Message = "Chapter not found", Data = null };

            var standards = await _standardRepository.GetByChapterIdAsync(chapterId);
            var validStandards = standards.Where(s => !s.IsDeleted).ToList();
            var invalidIds = standardOrders.Keys.Except(validStandards.Select(s => s.Id)).ToList();
            
            if (invalidIds.Any())
                return new Result { Status = Status.Failure, Message = $"Invalid standard IDs provided: {string.Join(", ", invalidIds)}", Data = null };

            if (standardOrders.Values.Any(order => order < 0))
                return new Result { Status = Status.Failure, Message = "Display order cannot be negative", Data = null };

            await _standardRepository.BulkUpdateStandardOrdersAsync(standardOrders);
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

        public async Task<bool> ChapterExistsAsync(int chapterId)
        {
            return await _chapterRepository.ChapterExistsAsync(chapterId);
        }
    }
}