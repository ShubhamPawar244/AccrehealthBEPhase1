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

    public class TemplateService : ITemplateService
    {
        private readonly IAMTemplateRepository _templateRepository;
        private readonly IChapterService _chapterService;
        private readonly IStandardService _standardService;
        private readonly IMeasurableElementService _measurableElement;
        private readonly AppDbContext _context;

        public TemplateService(
    IAMTemplateRepository templateRepository,
    IChapterService chapterService,
    IStandardService standardService,
    IMeasurableElementService measurableElement,
    AppDbContext context)
        {
            _templateRepository = templateRepository;
            _chapterService = chapterService;
            _standardService = standardService;
            _measurableElement = measurableElement;
            _context = context;
        }

        public async Task<Result> GetAllTemplatesAsync()
        {
            var templates = await _templateRepository.GetAllAsync();
            templates = templates.Where(t => !t.IsDeleted).ToList();

            
            return new Result
            {
                Status = Status.Success,
                Message = Message.Fetch,
                Data = templates
            };
        }

        public async Task<Result> GetTemplateByIdAsync(int id)
        {
            if (id <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid template ID", Data = null };

            var template = await _templateRepository.GetByIdAsync(id);
            if (template == null || template.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            return new Result
            {
                Status = Status.Success,
                Message = Message.Fetch,
                Data = template
            };
        }

        public async Task<Result> CreateTemplateAsync(AM_Template template)
        {
            if (template == null)
                return new Result { Status = Status.Failure, Message = Message.InvalidPayload, Data = null };

            if (string.IsNullOrEmpty(template.Name))
                return new Result { Status = Status.Failure, Message = "Template name is required", Data = null };

            if (string.IsNullOrEmpty(template.Type))
                return new Result { Status = Status.Failure, Message = "Template type is required", Data = null };

            // var validTypes = new[] { "Accreditation", "Non-Accreditation", "Regulatory" };
            // if (!validTypes.Contains(template.Type))
            //     return new Result { Status = Status.Failure, Message = "Invalid template type", Data = null };

           if (template.Type == "Accreditation")
    {
        template.SubCategoryId = null;
        template.HasSections = false;

        if (template.MainCategoryId <= 0)
            return new Result
            {
                Status = Status.Failure,
                Message = "MainCategoryId is required for Accreditation.",
                Data = null
            };

        bool mainExists = await _context.AM_MainCategory
            .AnyAsync(mc => mc.MainCategoryID == template.MainCategoryId);

        if (!mainExists)
            return new Result
            {
                Status = Status.Failure,
                Message = "Invalid MainCategoryId (Category does not exist).",
                Data = null
            };
    }

            else if (template.Type == "Non-Accreditation")
            {
                template.HasChapters = template.HasChapters; // Use provided value
                template.HasStandards = template.HasStandards; // Use provided value

                if (template.MainCategoryId == null || template.SubCategoryId == null)
                    return new Result { Status = Status.Failure, Message = "Category and SubCategory are required for Non-Accreditation", Data = null };

                bool mainExists = await _context.AM_MainCategory.AnyAsync(mc => mc.MainCategoryID == template.MainCategoryId);
                bool subExists = await _context.am_SubCategory.AnyAsync(sc => sc.SubCategoryID == template.SubCategoryId);

                if (!mainExists || !subExists)
                    return new Result { Status = Status.Failure, Message = "Invalid Category/SubCategory", Data = null };
            }

            
            if (string.IsNullOrEmpty(template.Status))
                template.Status = "Draft";
           

            if (!await _templateRepository.IsTemplateNameUniqueAsync(template.Name))
                return new Result { Status = Status.Failure, Message = Message.Exist, Data = null };
            
            template.CreatedBy = template.LoginUserId;
            template.CreatedAt = DateTime.UtcNow;
          
            template.IsDeleted = false;
            template.IsActive = true;

            var createdTemplate = await _templateRepository.CreateAsync(template);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Add,
                Data = createdTemplate
            };
        }

        public async Task<Result> UpdateTemplateAsync(int id, AM_Template template)
        {
            if (id <= 0 || template == null)
                return new Result { Status = Status.Failure, Message = Message.InvalidPayload, Data = null };

            var existingTemplate = await _templateRepository.GetByIdAsync(id);
            if (existingTemplate == null || existingTemplate.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            if (string.IsNullOrEmpty(template.Name))
                return new Result { Status = Status.Failure, Message = "Template name is required", Data = null };

            if (string.IsNullOrEmpty(template.Type))
                return new Result { Status = Status.Failure, Message = "Template type is required", Data = null };

            // var validTypes = new[] { "Accreditation", "Non-Accreditation", "Regulatory" };
            // if (!validTypes.Contains(template.Type))
            //     return new Result { Status = Status.Failure, Message = "Invalid template type", Data = null };

            // var validStatuses = new[] { "Draft", "Active", "Inactive" };
            // if (!validStatuses.Contains(template.Status))
            //     return new Result { Status = Status.Failure, Message = "Invalid template status", Data = null };

            // if (template.Name != existingTemplate.Name && !await _templateRepository.IsTemplateNameUniqueAsync(template.Name))
            //     return new Result { Status = Status.Failure, Message = Message.Exist, Data = null };

            var oldTemplate = existingTemplate.Clone();
            existingTemplate.Name = template.Name;
            existingTemplate.Edition = template.Edition;
            existingTemplate.Type = template.Type;
            existingTemplate.MainCategoryId = template.MainCategoryId;
            existingTemplate.SubCategoryId = template.SubCategoryId;
            existingTemplate.AccreditationBody = template.AccreditationBody;
            existingTemplate.Version = template.Version;
            existingTemplate.Status = template.Status;
            existingTemplate.HasChapters = template.HasChapters;
            existingTemplate.HasStandards = template.HasStandards;
            existingTemplate.HasSections = template.HasSections;
            existingTemplate.RequiresMetrics = template.RequiresMetrics;
            existingTemplate.UpdatedAt = DateTime.UtcNow;
            existingTemplate.IsActive = template.IsActive;
            existingTemplate.UpdatedBy = template.LoginUserId;
           existingTemplate.RequirementType = template.RequirementType;

            await _templateRepository.UpdateTemplateAsync(existingTemplate);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Update,
                Data = existingTemplate
            };
        }

        public async Task<Result> DeleteTemplateAsync(int id)
        {
            if (id <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid template ID", Data = null };

            var template = await _templateRepository.GetByIdAsync(id);
            if (template == null || template.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            await _templateRepository.DeleteTemplateByIdAsync(id);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Delete,
                Data = null
            };
        }

        public async Task<Result> GenerateQrCodeAsync(int id)
        {
            if (id <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid template ID", Data = null };

            var template = await _templateRepository.GetByIdAsync(id);
            if (template == null || template.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            var deepLinkUrl = GenerateTemplateDeepLink(template);
            if (string.IsNullOrEmpty(deepLinkUrl))
                return new Result { Status = Status.Failure, Message = "Failed to generate deep link URL", Data = null };

            var qrCodeBytes = GenerateQrCodeBytes(deepLinkUrl);
            var qrCodeBase64 = Convert.ToBase64String(qrCodeBytes);

            var data = new
            {
                TemplateId = template.Id.ToString(),
                TemplateName = template.Name,
                DeeplinkUrl = deepLinkUrl,
                QRCodeBase64 = qrCodeBase64,
                MimeType = "image/png",
                Size = qrCodeBytes.Length,
                GeneratedAt = DateTime.UtcNow
            };

            return new Result
            {
                Status = Status.Success,
                Message = Message.FileSuccess,
                Data = data
            };
        }

        public async Task<Result> GetTemplateDetailsAsync(int id)
        {
            if (id <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid template ID", Data = null };

            var template = await _templateRepository.GetByIdAsync(id);
            if (template == null || template.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            return new Result
            {
                Status = Status.Success,
                Message = Message.Fetch,
                Data = template
            };
        }

        private byte[] GenerateQrCodeBytes(string data)
        {
            if (string.IsNullOrEmpty(data))
                return Array.Empty<byte>();

            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
            var pngQrCode = new PngByteQRCode(qrCodeData);
            return pngQrCode.GetGraphic(20, new byte[] { 0, 0, 0 }, new byte[] { 255, 255, 255 });
        }

        private string GenerateTemplateDeepLink(AM_Template template)
        {
            var queryParams = new Dictionary<string, string>
            {
                ["id"] = template.Id.ToString(),
                ["name"] = Uri.EscapeDataString(template.Name ?? ""),
                ["type"] = Uri.EscapeDataString(template.Type ?? ""),
                ["edition"] = Uri.EscapeDataString(template.Edition ?? ""),
                ["version"] = Uri.EscapeDataString(template.Version ?? ""),
                ["accreditationBody"] = Uri.EscapeDataString(template.AccreditationBody ?? ""),
                ["status"] = Uri.EscapeDataString(template.Status ?? "")
            };

            var queryString = string.Join("&",
                queryParams.Where(kv => !string.IsNullOrEmpty(kv.Value))
                           .Select(kv => $"{kv.Key}={kv.Value}"));

            return $"myapp://template/view?{queryString}";
        }
    }

    public static class Extensions
    {
        public static T Clone<T>(this T source) where T : class
        {
            if (source == null) return null;
            var serialized = JsonSerializer.Serialize(source);
            return JsonSerializer.Deserialize<T>(serialized);
        }
    }
}