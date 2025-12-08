using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using WebAPI.Helpers.Common;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Implementation.Common;
using static WebAPI.Models.AuditModule.Category;

namespace WebAPI.Respository.Implementation.AuditModule

{
    public class CategoryRepo : ICategoryRepo
    {
        protected AppDbContext _context;
        protected IErrorLogService _errorLogService;
        private readonly IEventLogService _eventLogService;

        public CategoryRepo(AppDbContext context, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;
        }

        //get main category
        public async Task<IList<MainCategory>> GetAllCategory()
        {
            try
            {
                var categoryList = await _context.AM_MainCategory.ToListAsync();
                return categoryList;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<MainCategory> GetCategoryById(int categoryId)
        {
            try
            {
                var data = await _context.AM_MainCategory.Where(u => u.MainCategoryID == categoryId).FirstOrDefaultAsync();

                return data;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<MainCategory> CreateMainCategory(MainCategory category)
        {
            try
            {
                category.IsActive = true;
                category.CreatedDate = DateTime.Now;
                category.CreatedBy = (int)category.LoginUserId;
                category.UpdatedDate = DateTime.Now;
                category.UpdatedBy = (int)category.LoginUserId;
                _context.AM_MainCategory.Add(category);
                await _context.SaveChangesAsync();
                return category;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(category.ModuleId, category.MenuId, "CreateCategory - Repository", ex.Message, ex.StackTrace, category.LoginUserId);
                throw;
            }

        }

        public async Task<MainCategory> UpdateMainCategory(MainCategory category)
        {
            var existingCategory = await _context.AM_MainCategory.FindAsync(category.MainCategoryID);
            if (existingCategory == null)
            {
                return null;
            }

            var originalCategory = existingCategory.Clone();


            _context.Entry(existingCategory).CurrentValues.SetValues(category);

            // Set metadata for tracking
            existingCategory.IsActive = category.IsActive;
            existingCategory.Description = category.Description;
            existingCategory.CreatedDate = originalCategory.CreatedDate;
            existingCategory.CreatedBy = originalCategory.CreatedBy;
            existingCategory.Name = category.Name;
            existingCategory.TypeFlag = category.TypeFlag;
            existingCategory.UpdatedDate = DateTime.Now;
            existingCategory.UpdatedBy = category.UpdatedBy;
            try
            {

                await _context.SaveChangesAsync();

                return category;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(category.ModuleId, category.MenuId, "UpdateMainCategory - Repository", ex.Message, ex.StackTrace, category.LoginUserId);
                throw;
            }
        }

        public async Task<MainCategory> DeleteMainCatgory(long CategoryId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.AM_MainCategory
                .FirstOrDefaultAsync(u => u.MainCategoryID == Convert.ToInt64(CategoryId) && u.IsActive == true);

            if (entity == null)
            {
                return null;
            }

            entity.IsDeleted = true;
            entity.UpdatedBy = (int)LoginUserId;
            entity.UpdatedDate = DateTime.Now;


            try
            {
                await _context.SaveChangesAsync();

                return entity;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // Log error
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteCategory - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

        //Sub category 

        public async Task<IList<SubCategory>> GetAllSubCategory()
        {
            try
            {
                var categoryList = await _context.am_SubCategory.ToListAsync();
                return categoryList;
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        public async Task<SubCategory> GetSubCategoryById(int SubCategoryId)
        {
            try
            {
                var data = await _context.am_SubCategory.Where(u => u.SubCategoryID == SubCategoryId).FirstOrDefaultAsync();

                return data;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<SubCategory> CreateSubCategory(SubCategory subCategory)
        {
            try
            {
                subCategory.IsActive = true;
                subCategory.CreatedDate = DateTime.Now;
                subCategory.CreatedBy = (int)subCategory.LoginUserId;
                subCategory.UpdatedDate = DateTime.Now;
                subCategory.UpdatedBy = (int)subCategory.LoginUserId;
                _context.am_SubCategory.Add(subCategory);
                await _context.SaveChangesAsync();
                return subCategory;
            }
            catch (DbUpdateException ex)
            {
                await _errorLogService.LogErrorAsync(subCategory.ModuleId, subCategory.MenuId, "CreateSubCategory - Repository", ex.Message, ex.StackTrace, subCategory.LoginUserId);
                throw;
            }

        }

        public async Task<SubCategory> UpdateSubCategory(SubCategory subCategory)
        {
            var existingSubCategory = await _context.am_SubCategory.FindAsync(subCategory.SubCategoryID);
            if (existingSubCategory == null)
            {
                return null;
            }

            var originalCompany = existingSubCategory.Clone();


            _context.Entry(existingSubCategory).CurrentValues.SetValues(subCategory);

            // Set metadata for tracking
            existingSubCategory.IsActive = subCategory.IsActive;
            existingSubCategory.Description = originalCompany.Description;
            existingSubCategory.CreatedDate = originalCompany.CreatedDate;
            existingSubCategory.Name = subCategory.Name;
            existingSubCategory.TypeFlag = subCategory.TypeFlag;
            existingSubCategory.UpdatedDate = DateTime.Now;
            existingSubCategory.UpdatedBy = subCategory.UpdatedBy;
            try
            {

                await _context.SaveChangesAsync();

                return subCategory;
            }
            catch (DbUpdateConcurrencyException ex)
            {

                await _errorLogService.LogErrorAsync(subCategory.ModuleId, subCategory.MenuId, "UpdateSubCategory - Repository", ex.Message, ex.StackTrace, subCategory.LoginUserId);
                throw;
            }
        }

        public async Task<SubCategory> DeleteSubCatgory(long SubCategoryId, long LoginUserId, int moduleId, int MenuId)
        {
            var entity = await _context.am_SubCategory
                .FirstOrDefaultAsync(u => u.SubCategoryID == Convert.ToInt64(SubCategoryId) && u.IsActive == true);

            if (entity == null)
            {
                return null;
            }

            entity.IsDeleted = true;
            entity.UpdatedBy = (int)LoginUserId;
            entity.UpdatedDate = DateTime.Now;


            try
            {
                await _context.SaveChangesAsync();

                return entity;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // Log error
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "DeleteSubCategory - Repository", ex.Message, ex.StackTrace, LoginUserId);
                throw;
            }
        }

    }


}
