using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Repositories.AuditModule;
using WebAPI.Models.Common;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Security.Claims;
using WebAPI.Helpers.Common;
using System.Collections.Generic;

namespace WebAPI.Services.AuditModule
{
    public class ComplianceService : IComplianceService
    {
        private readonly IAMComplianceRepository _mappingRepository;

        public ComplianceService(IAMComplianceRepository mappingRepository)
        {
            _mappingRepository = mappingRepository ?? throw new ArgumentNullException(nameof(mappingRepository));
        }

        /// <summary>
        /// Retrieves all compliance mappings that are not soft-deleted.
        /// </summary>
        /// <returns>A result containing the list of compliance mappings.</returns>
        public async Task<Result> GetAllComplianceMappingsAsync()
        {
            var mappings = await _mappingRepository.GetAllAsync();
            return new Result
            {
                Status = Status.Success,
                Message = Message.Fetch,
                Data = mappings
            };
        }

        /// <summary>
        /// Retrieves a compliance mapping by its ID.
        /// </summary>
        /// <param name="id">The ID of the compliance mapping.</param>
        /// <returns>A result containing the compliance mapping or an error message.</returns>
        public async Task<Result> GetComplianceMappingByIdAsync(int id)
        {
            if (id <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid compliance mapping ID", Data = null };

            var mapping = await _mappingRepository.GetByIdAsync(id);
            if (mapping == null || mapping.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            return new Result
            {
                Status = Status.Success,
                Message = Message.Fetch,
                Data = mapping
            };
        }

        /// <summary>
        /// Creates a new compliance mapping with validation.
        /// </summary>
        /// <param name="mapping">The compliance mapping to create.</param>
        /// <returns>A result indicating success or failure.</returns>
        public async Task<Result> CreateComplianceMappingAsync(AM_Compliance mapping)
        {
            if (mapping == null)
                return new Result { Status = Status.Failure, Message = Message.InvalidPayload, Data = null };

            //var validStatuses = new[] { "Compliant", "Non-Compliant", "N/A" };
            //if (string.IsNullOrEmpty(mapping.Status) || !validStatuses.Contains(mapping.Status))
            //    return new Result { Status = Status.Failure, Message = $"Invalid compliance status. Valid statuses are: {string.Join(", ", validStatuses)}", Data = null };

            if (string.IsNullOrEmpty(mapping.Color))
                return new Result { Status = Status.Failure, Message = "Color is required", Data = null };

            if (mapping.CreatedBy <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid CreatedBy ID", Data = null };

            if (mapping.UpdatedBy <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid UpdatedBy ID", Data = null };

            mapping.CreatedAt = DateTime.UtcNow;
            mapping.UpdatedAt = DateTime.UtcNow;
            mapping.IsDeleted = false;
            mapping.IsActive = true;

            var createdMapping = await _mappingRepository.CreateAsync(mapping);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Add,
                Data = createdMapping
            };
        }

        /// <summary>
        /// Updates an existing compliance mapping with validation.
        /// </summary>
        /// <param name="id">The ID of the compliance mapping to update.</param>
        /// <param name="mapping">The updated compliance mapping data.</param>
        /// <returns>A result indicating success or failure.</returns>
        public async Task<Result> UpdateComplianceMappingAsync(int id, AM_Compliance mapping)
        {
            if (id <= 0 || mapping == null)
                return new Result { Status = Status.Failure, Message = Message.InvalidPayload, Data = null };

            var existingMapping = await _mappingRepository.GetByIdAsync(id);
            if (existingMapping == null || existingMapping.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            //var validStatuses = new[] { "Compliant", "Non-Compliant", "N/A" };
            //if (string.IsNullOrEmpty(mapping.Status) || !validStatuses.Contains(mapping.Status))
            //    return new Result { Status = Status.Failure, Message = $"Invalid compliance status. Valid statuses are: {string.Join(", ", validStatuses)}", Data = null };

            if (string.IsNullOrEmpty(mapping.Color))
                return new Result { Status = Status.Failure, Message = "Color is required", Data = null };

            if (mapping.UpdatedBy <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid UpdatedBy ID", Data = null };

            existingMapping.Status = mapping.Status;
            existingMapping.Color = mapping.Color;
            existingMapping.Score = mapping.Score;
            existingMapping.DisplayOrder = mapping.DisplayOrder;
            existingMapping.IsActive = mapping.IsActive;
            existingMapping.UpdatedBy = mapping.UpdatedBy;
            existingMapping.UpdatedAt = DateTime.UtcNow;

            await _mappingRepository.UpdateMappingAsync(existingMapping);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Update,
                Data = existingMapping
            };
        }

        /// <summary>
        /// Retrieves compliance mappings by status that are not soft-deleted.
        /// </summary>
        /// <param name="status">The compliance status to filter by.</param>
        /// <returns>A result containing the list of compliance mappings.</returns>
        public async Task<Result> GetComplianceMappingsByStatusAsync(string status)
        {
            if (string.IsNullOrEmpty(status))
                return new Result { Status = Status.Failure, Message = "Compliance status is required", Data = null };

            //var validStatuses = new[] { "Compliant", "Non-Compliant", "N/A" };
            //if (!validStatuses.Contains(status))
            //    return new Result { Status = Status.Failure, Message = $"Invalid compliance status. Valid statuses are: {string.Join(", ", validStatuses)}", Data = null };

            var mappings = await _mappingRepository.GetByStatusAsync(status);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Fetch,
                Data = mappings
            };
        }

        /// <summary>
        /// Deletes a compliance mapping by setting IsDeleted to true.
        /// </summary>
        /// <param name="id">The ID of the compliance mapping to delete.</param>
        /// <returns>A result indicating success or failure.</returns>
        public async Task<Result> DeleteComplianceMappingAsync(int id)
        {
            if (id <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid compliance mapping ID", Data = null };

            var mapping = await _mappingRepository.GetByIdAsync(id);
            if (mapping == null || mapping.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            mapping.IsDeleted = true;
            mapping.UpdatedAt = DateTime.UtcNow;
            await _mappingRepository.UpdateMappingAsync(mapping);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Delete,
                Data = null
            };
        }

        /// <summary>
        /// Retrieves all active compliance mappings that are not soft-deleted.
        /// </summary>
        /// <returns>A result containing the list of active compliance mappings.</returns>
        public async Task<Result> GetActiveComplianceMappingsAsync()
        {
            var mappings = await _mappingRepository.GetActiveMappingsAsync();
            return new Result
            {
                Status = Status.Success,
                Message = Message.Fetch,
                Data = mappings
            };
        }

        /// <summary>
        /// Updates the display order of a compliance mapping.
        /// </summary>
        /// <param name="id">The ID of the compliance mapping.</param>
        /// <param name="displayOrder">The new display order.</param>
        /// <returns>A result indicating success or failure.</returns>
        public async Task<Result> UpdateComplianceMappingDisplayOrderAsync(int id, int displayOrder)
        {
            if (id <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid compliance mapping ID", Data = null };

            if (displayOrder < 0)
                return new Result { Status = Status.Failure, Message = "Display order cannot be negative", Data = null };

            var mapping = await _mappingRepository.GetByIdAsync(id);
            if (mapping == null || mapping.IsDeleted)
                return new Result { Status = Status.Success, Message = Message.NoRecord, Data = null };

            await _mappingRepository.UpdateMappingOrderAsync(id, displayOrder);
            return new Result
            {
                Status = Status.Success,
                Message = Message.Update,
                Data = null
            };
        }

        /// <summary>
        /// Reorders multiple compliance mappings.
        /// </summary>
        /// <param name="mappingOrders">A dictionary of compliance mapping IDs and their new display orders.</param>
        /// <returns>A result indicating success or failure.</returns>
       public async Task<Result> ReorderComplianceMappingsAsync(Dictionary<long, int> mappingOrders)
       {
            if (mappingOrders == null || !mappingOrders.Any())
            return new Result { Status = Status.Failure, Message = Message.InvalidPayload, Data = null };

            var mappings = await _mappingRepository.GetAllAsync();

            // Cast m.Id to long so types match with mappingOrders.Keys
            var invalidIds = mappingOrders.Keys
                .Except(mappings.Where(m => !m.IsDeleted)
                                .Select(m => (long)m.Id))
                .ToList();

            if (invalidIds.Any())
                return new Result
                {
                    Status = Status.Failure,
                    Message = $"Invalid compliance mapping IDs provided: {string.Join(", ", invalidIds)}",
                    Data = null
                };

            if (mappingOrders.Values.Any(order => order < 0))
                return new Result { Status = Status.Failure, Message = "Display order cannot be negative", Data = null };

            await _mappingRepository.BulkUpdateMappingOrdersAsync(mappingOrders);

            return new Result
            {
                Status = Status.Success,
                Message = Message.Update,
                Data = null
            };
       }

        /// <summary>
        /// Checks if a compliance mapping exists and is not soft-deleted.
        /// </summary>
        /// <param name="mappingId">The ID of the compliance mapping.</param>
        /// <returns>True if the mapping exists and is not deleted, otherwise false.</returns>
        public async Task<bool> ComplianceMappingExistsAsync(long mappingId)
        {
            return await _mappingRepository.MappingExistsAsync(mappingId);
        }

        // public async Task<Result> GetAllComplianceMappingsWithTemplateAsync(String name, int tamplateId)
        // {
        //     var mappings = await _mappingRepository.GetAllWithTemplateAsync();

        //     if (!string.IsNullOrEmpty(name))
        //     {
        //         mappings = mappings.Where(m => m.Status != null && m.Status.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
        //     }

        //     if (tamplateId > 0)
        //     {
        //         mappings = mappings.Where(m => m.TemplateId == tamplateId).ToList();
        //     }

        //     return new Result
        //     {
        //         Status = Status.Success,
        //         Message = Message.Fetch,
        //         Data = mappings
        //     };
        // }

        public async Task<Result> GetComplianceWithTemplateByIdAsync(int id)
        {
            if (id <= 0)
                return new Result { Status = Status.Failure, Message = "Invalid Compliance ID" };

            var compliance = await _mappingRepository.GetByIdWithTemplateAsync(id);

            if (compliance == null)
                return new Result { Status = Status.Success, Message = "No record found", Data = null };

            return new Result { Status = Status.Success, Message = "Fetched successfully", Data = compliance };
        }

      }
}