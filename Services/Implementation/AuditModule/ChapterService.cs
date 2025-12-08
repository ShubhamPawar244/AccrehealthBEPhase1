using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Repositories.AuditModule;
using WebAPI.Models.Common;
using Microsoft.EntityFrameworkCore;
using WebAPI.Services.AuditModule;
using DocumentFormat.OpenXml.ExtendedProperties;

namespace WebAPI.Services.AuditModule
{
    public class ChapterService : IChapterService
    {
        private readonly IAMChapterRepository _chapterRepository;
        private readonly IAMTemplateRepository _templateRepository;

        public ChapterService(
    IAMChapterRepository chapterRepository,
    IAMTemplateRepository templateRepository)
        {
            _chapterRepository = chapterRepository;
            _templateRepository = templateRepository;
        }

        public async Task<Result> GetChaptersByTemplateIdAsync(int templateId)
        {
            if (templateId <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid template ID", Data = null };

            if (!await TemplateExistsAsync(templateId))
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            var chapters = await _chapterRepository.GetByTemplateIdAsync(templateId);
            chapters = chapters.Where(c => !c.IsDeleted).ToList();
            return new Result
            {
                Status = Status.Success,
                Message = Message.Fetch,
                Data = chapters
            };
        }

        public async Task<Result> GetChapterByIdAsync(int templateId, int id)
        {
            if (templateId <= 0 || id <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid template or chapter ID", Data = null };

            if (!await TemplateExistsAsync(templateId))
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            var chapter = await _chapterRepository.GetByIdAsync(id);
            if (chapter == null || chapter.TemplateId != templateId || chapter.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            return new Result
            {
                Status = Status.Success,
                Message = Message.Fetch,
                Data = chapter
            };
        }

        public async Task<Result> CreateChapterAsync(int templateId, AM_Chapter chapter)
        {
            if (templateId <= 0 || chapter == null)
                return new Result { Status = Status.Failure, Message = "ChapterId can't be 0", Data = null };

            if (!await TemplateExistsAsync(templateId))
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            if (string.IsNullOrEmpty(chapter.Name))
                return new Result { Status = Status.Failure, Message = "Chapter name is required", Data = null };

            if (string.IsNullOrEmpty(chapter.Code))
                return new Result { Status = Status.Failure, Message = "Chapter code is required", Data = null };

            if (await _chapterRepository.ChapterCodeExistsInTemplateAsync(templateId, chapter.Code,chapter.Name))
                return new Result { Status = Status.Failure, Message = Message.Exist, Data = null };
            
            
            chapter.TemplateId = templateId;
            chapter.CreatedBy =chapter.LoginUserId;
            chapter.CreatedAt = DateTime.UtcNow;
            chapter.IsDeleted = false;

            var createdChapter = await _chapterRepository.CreateAsync(chapter);

            if (createdChapter != null)
            {
                var template = await _templateRepository.GetByIdAsync(templateId);
                template.HasSections = false;
                await _templateRepository.UpdateTemplateAsync(template);
            }
            
            return new Result
            {
                Status = Status.Success,
                Message = Message.Add,
                Data = createdChapter
            };
        }

        public async Task<Result> UpdateChapterAsync(int templateId, int id, AM_Chapter chapter)
        {
            if (templateId <= 0 || id <= 0 || chapter == null)
                return new Result { Status = Status.Failure, Message = Message.InvalidPayload, Data = null };

            if (!await TemplateExistsAsync(templateId))
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            var existingChapter = await _chapterRepository.GetByIdAsync(id);
            if (existingChapter == null || existingChapter.TemplateId != templateId || existingChapter.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            if (string.IsNullOrEmpty(chapter.Name))
                return new Result { Status = Status.Failure, Message = "Chapter name is required", Data = null };

            if (string.IsNullOrEmpty(chapter.Code))
                return new Result { Status = Status.Failure, Message = "Chapter code is required", Data = null };

            if (chapter.Code != existingChapter.Code && await _chapterRepository.ChapterCodeExistsInTemplateAsync(templateId, chapter.Code,chapter.Name))
                return new Result { Status = Status.Failure, Message = Message.Exist, Data = null };

            existingChapter.Code = chapter.Code;
            existingChapter.Name = chapter.Name;
            existingChapter.Description = chapter.Description;
            existingChapter.DisplayOrder = chapter.DisplayOrder;
            existingChapter.UpdatedAt = DateTime.UtcNow;
            existingChapter.UpdatedBy = chapter.LoginUserId;

            await _chapterRepository.UpdateChapterAsync(existingChapter);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Update,
                Data = existingChapter
            };
        }

        public async Task<Result> DeleteChapterAsync(int templateId, int id)
        {
            if (templateId <= 0 || id <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid template or chapter ID", Data = null };

            if (!await TemplateExistsAsync(templateId))
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            if (!await ChapterExistsAsync(id))
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            var chapter = await _chapterRepository.GetByIdAsync(id);
            if (chapter == null || chapter.TemplateId != templateId || chapter.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            await _chapterRepository.DeleteChapterByIdAsync(id);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Delete,
                Data = null
            };
        }

        public async Task<Result> UpdateChapterDisplayOrderAsync(int templateId, int id, int displayOrder)
        {
            if (templateId <= 0 || id <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid template or chapter ID", Data = null };

            if (displayOrder < 0)
                return new Result { Status = Status.Failure, Message = "Display order cannot be negative", Data = null };

            if (!await TemplateExistsAsync(templateId))
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            if (!await ChapterExistsAsync(id))
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            var chapter = await _chapterRepository.GetByIdAsync(id);
            if (chapter == null || chapter.TemplateId != templateId || chapter.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            await _chapterRepository.UpdateChapterOrderAsync(id, displayOrder);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Update,
                Data = null
            };
        }

        public async Task<Result> ReorderChaptersAsync(int templateId, Dictionary<int, int> chapterOrders)
        {
            if (templateId <= 0 || chapterOrders == null || !chapterOrders.Any())
                return new Result { Status = Status.Failure, Message = Message.InvalidPayload, Data = null };

            if (!await TemplateExistsAsync(templateId))
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            var chapters = await _chapterRepository.GetByTemplateIdAsync(templateId);
            var invalidIds = chapterOrders.Keys.Except(chapters.Where(c => !c.IsDeleted).Select(c => c.Id)).ToList();
            if (invalidIds.Any())
                return new Result { Status = Status.Failure, Message = $"Invalid chapter IDs provided: {string.Join(", ", invalidIds)}", Data = null };

            if (chapterOrders.Values.Any(order => order < 0))
                return new Result { Status = Status.Failure, Message = "Display order cannot be negative", Data = null };

            await _chapterRepository.BulkUpdateChapterOrdersAsync(chapterOrders);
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

        public async Task<bool> ChapterExistsAsync(int chapterId)
        {
            if (chapterId <= 0)
                return false;

            return await _chapterRepository.ChapterExistsAsync(chapterId);
        }

        public async Task<Result> GetAllChapterAsync()
        {
            var chapters = await _chapterRepository.GetAllChapterAsync();
            if (chapters == null || !chapters.Any())
            {
                return new Result
                {
                    Status = Status.Success,
                    Message = Message.NoRecord,
                    Data = null
                };
            }

            return new Result
            {
                Status = Status.Success,
                Message = Message.Fetch,
                Data = chapters
            };
        }

        public async Task<Result> GetChapterWithQustions(int chapterId)
        {
           var chapter = await _chapterRepository.GetChapterWithQustionAsync(chapterId);

    if (chapter == null)
    {
        return new Result
        {
            Status = Status.Failure,
            Message = "Chapter not found"
        };
    }

    return new Result
    {
        Status = Status.Success,
        Message = "Chapter and questions fetched successfully",
        Data = new
        {
            chapterId = chapter.Id,
            chapterCode = chapter.Code,
            chapterName = chapter.Name,
            description = chapter.Description,
            displayOrder = chapter.DisplayOrder,
            questions = chapter.Questions   // 🔥 Now it exists
        }
    };
        }

    }
}