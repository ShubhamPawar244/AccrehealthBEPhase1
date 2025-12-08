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

namespace WebAPI.Services.AuditModule
{
    public class QuestionService : IQuestionService
    {
        private readonly IAMQuestionRepository _questionRepository;
        private readonly AppDbContext _context;

        public QuestionService(IAMQuestionRepository questionRepository, AppDbContext context)
        {
            _questionRepository = questionRepository;
            _context = context;
        }

        private async Task<Result> ValidateNonAccreditationTemplate(int templateId)
        {
            var template = await _context.Templates
                .FirstOrDefaultAsync(t => t.Id == templateId && !t.IsDeleted && t.Type == "Non-Accreditation");

            return template == null
                ? new Result { Status = Status.Failure, Message = "Template not found or not Non-Accreditation" }
                : new Result { Status = Status.Success, Data = template };
        }

        // Unified Smart Create – Replaces all old Create methods
        public async Task<Result> CreateQuestionAsync(AM_Question question, long loginUserId)
        {

            if (question.SectionId == 0) question.SectionId = null;
    if (question.ChapterId == 0) question.ChapterId = null;
    if (question.StandardId == 0) question.StandardId = null;

            var parentCount = (question.SectionId.HasValue ? 1 : 0) +
                              (question.ChapterId.HasValue ? 1 : 0) +
                              (question.StandardId.HasValue ? 1 : 0);

            if (parentCount == 0)
                return new Result { Status = Status.Failure, Message = "Exactly one of SectionId, ChapterId, or StandardId is required" };

            if (parentCount > 1)
                return new Result { Status = Status.Failure, Message = "Only one parent (Section/Chapter/Standard) can be specified" };

            int templateId = 0;

            // Resolve TemplateId from parent
            if (question.SectionId.HasValue)
            {
                var section = await _context.Sections.FirstOrDefaultAsync(s => s.Id == question.SectionId && !s.IsDeleted);
                if (section == null) return new Result { Status = Status.Failure, Message = "Invalid SectionId" };
                templateId = section.TemplateId;
            }
            else if (question.ChapterId.HasValue)
            {
                var chapter = await _context.Chapters.FirstOrDefaultAsync(c => c.Id == question.ChapterId && !c.IsDeleted);
                if (chapter == null) return new Result { Status = Status.Failure, Message = "Invalid ChapterId" };
                templateId = chapter.TemplateId;
            }
            else if (question.StandardId.HasValue)
            {
                var standard = await _context.Standards.FirstOrDefaultAsync(s => s.Id == question.StandardId && !s.IsDeleted);
                if (standard == null) return new Result { Status = Status.Failure, Message = "Invalid StandardId" };
                templateId = standard.TemplateId != 0 ? standard.TemplateId : (standard.Chapter?.TemplateId ?? 0);
                if (templateId == 0) return new Result { Status = Status.Failure, Message = "Standard not linked to any template" };
            }

            var templateResult = await ValidateNonAccreditationTemplate(templateId);
            if (templateResult.Status != Status.Success) return templateResult;

            question.TemplateId = templateId;
            question.CreatedBy = loginUserId;
            question.CreatedAt = DateTime.UtcNow;
            question.IsDeleted = false;

            await _questionRepository.CreateAsync(question);

            return new Result
            {
                Status = Status.Success,
                Message = "Question created successfully",
                Data = question
            };
        }

        public async Task<Result> GetQuestionByIdAsync(int id)
        {
            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null || question.IsDeleted)
                return new Result { Status = Status.Failure, Message = "Question not found" };

            return new Result { Status = Status.Success, Data = question };
        }

        public async Task<Result> UpdateQuestionAsync(int id, AM_Question updatedQuestion, long loginUserId)
        {
            var existing = await _questionRepository.GetByIdAsync(id);
            if (existing == null || existing.IsDeleted)
                return new Result { Status = Status.Failure, Message = "Question not found" };

            var templateResult = await ValidateNonAccreditationTemplate(existing.TemplateId);
            if (templateResult.Status != Status.Success) return templateResult;

            existing.Code = updatedQuestion.Code;
            existing.QuestionText = updatedQuestion.QuestionText;
            existing.QuestionType = updatedQuestion.QuestionType;
            existing.Description = updatedQuestion.Description;
            existing.MaxScore = updatedQuestion.MaxScore;
            existing.DisplayOrder = updatedQuestion.DisplayOrder;
            existing.UpdatedBy = updatedQuestion.loginUserId;
            existing.UpdatedAt = DateTime.UtcNow;

            await _questionRepository.UpdateAsync(existing);

            return new Result { Status = Status.Success, Data = existing };
        }

        public async Task<Result> DeleteQuestionAsync(int id)
        {
            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null || question.IsDeleted)
                return new Result { Status = Status.Failure, Message = "Question not found" };

            await _questionRepository.DeleteAsync(id);
            return new Result { Status = Status.Success, Message = "Question deleted successfully" };
        }

        // Parent-based Getters
        public async Task<Result> GetQuestionsBySectionAsync(int sectionId)
            => new() { Status = Status.Success, Data = await _questionRepository.GetBySectionIdAsync(sectionId) };

        public async Task<Result> GetQuestionsByChapterAsync(int chapterId)
            => new() { Status = Status.Success, Data = await _questionRepository.GetByChapterIdAsync(chapterId) };

        public async Task<Result> GetQuestionsByStandardAsync(int standardId)
            => new() { Status = Status.Success, Data = await _questionRepository.GetByStandardIdAsync(standardId) };

        // Kept 100% Untouched as requested
        public async Task<Result> GetQuestionComplianceMetricDataAsync(int templateId)
        {
            if (templateId <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid Template ID", Data = null };

            var questions = await _questionRepository.GetByTemplateIdAsync(templateId);

            var compliances = await _context.AM_ComplianceMappings
                .Where(c => c.TemplateId == templateId && !c.IsDeleted)
                .Select(c => new { c.Id, c.ComplianceName, c.Status, c.Color, c.Score, c.DisplayOrder })
                .ToListAsync();

            // var metrics = await _context.Metrics
            //     .Where(m => m.TemplateId == templateId && !m.IsDeleted)
            //     .Select(m => new { m.Id, m.Name, m.Description, m.DisplayOrder })
            //     .ToListAsync();

            // if ((questions == null || !questions.Any()) &&
            //     (compliances == null || !compliances.Any()) &&
            //     (metrics == null || !metrics.Any()))
            // {
            //     return new Result { Status = Status.Success, Message = "No records found for this TemplateId", Data = null };
            // }

            var combinedData = new
            {
                TemplateId = templateId,
                Questions = questions.Select(q => new
                {
                    q.Id,
                    q.Code,
                    q.QuestionText,
                    q.QuestionType,
                    q.MaxScore,
                    q.DisplayOrder,
                    q.SectionId,
                    q.ChapterId,
                    q.StandardId
                }),
                Compliances = compliances,
             //   Metrics = metrics
            };

            return new Result
            {
                Status = Status.Success,
                Message = "Fetched Questions, Compliances, and Metrics successfully",
                Data = combinedData
            };
        }

        public async Task<Result> GetQuestionWithCompliance(int questionId)
        {
            var question = await _questionRepository.GetQuestionByIdAsync(questionId);

            if (question == null)
                return new Result { Status = Status.Failure, Message = "Question not found" };

            var compliances = await _questionRepository.GetComplianceById(question.TemplateId);

            return new Result
            {
                Status = Status.Success,
                Message = "Question with compliance fetched",
                Data = new
                {
                    question = new
                    {
                        question.Id,
                        question.TemplateId,
                        question.ChapterId,
                        question.StandardId,
                        question.SectionId,
                        question.Code,
                        question.QuestionText,
                        question.QuestionType,
                        question.MaxScore
                    },
                    compliances = compliances.Select(c => new
                    {
                        c.Id,
                        c.ComplianceName,
                        c.Color,
                        c.Score
                    })
                }
            };
        }

        public async Task<Result> ReorderQuestionsBySectionAsync(int sectionId, List<int> questionIds)
{
    if (!questionIds.Any())
        return new Result { Status = Status.Failure, Message = "Question IDs cannot be empty" };

    await _questionRepository.ReorderBySectionAsync(sectionId, questionIds);
    return new Result { Status = Status.Success, Message = "Questions reordered successfully in section" };
}

public async Task<Result> ReorderQuestionsByChapterAsync(int chapterId, List<int> questionIds)
{
    if (!questionIds.Any())
        return new Result { Status = Status.Failure, Message = "Question IDs cannot be empty" };

    await _questionRepository.ReorderByChapterAsync(chapterId, questionIds);
    return new Result { Status = Status.Success, Message = "Questions reordered successfully in chapter" };
}

public async Task<Result> ReorderQuestionsByStandardAsync(int standardId, List<int> questionIds)
{
    if (!questionIds.Any())
        return new Result { Status = Status.Failure, Message = "Question IDs cannot be empty" };

    await _questionRepository.ReorderByStandardAsync(standardId, questionIds);
    return new Result { Status = Status.Success, Message = "Questions reordered successfully in standard" };
}
    }
}


        
