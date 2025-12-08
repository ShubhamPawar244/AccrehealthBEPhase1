using DocumentFormat.OpenXml.ExtendedProperties;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.MainMaster;

using WebAPI.Respository.Contracts.MainMaster;
using WebAPI.Services.Contracts.AuditModule;
using WebAPI.Services.Contracts.Common;
using WebAPI.Services.Contracts.MainMaster;
using WebAPI.Services.Implementation.Common;
using static WebAPI.Models.AuditModule.Category;

namespace WebAPI.Services.Implementation.AuditModule
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepo _categoryRepository;
        private readonly AppDbContext _context;
        private readonly IEventLogService _eventLogService;
        private readonly IErrorLogService _errorLogService;
        private object _repo;

        public AppDbContext Object1 { get; }
        public AppDbContext Object2 { get; }
        public AppDbContext Object3 { get; }
        public AppDbContext Object4 { get; }

        public CategoryService(AppDbContext context, ICategoryRepo categoryRepository, IErrorLogService errorLogService, IEventLogService eventLogService)
        {
            _context = context;
            _categoryRepository = categoryRepository;
            _eventLogService = eventLogService;
            _errorLogService = errorLogService;

        }

        public CategoryService(AppDbContext object1, AppDbContext object2, AppDbContext object3, AppDbContext object4)
        {
            Object1 = object1;
            Object2 = object2;
            Object3 = object3;
            Object4 = object4;
        }

        public async Task<IList<MainCategory>> GetAllCategory()
        {
            try
            {
                var categoryList = await _categoryRepository.GetAllCategory();
                return categoryList;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<MainCategory> GetCategoryById(int id)
        {
            try
            {
                var GetCategoryList = await _categoryRepository.GetCategoryById(id);
                return GetCategoryList;
            }
            catch (Exception ex)
            {
                throw;
            }

        }
        public async Task<Result> CreateMainCategory(MainCategory category)
        {
            try
            {
                // Check if Type or CategoryName already exists
                // bool isCategoryTypeExists = await _context.AM_MainCategory
                //     .AnyAsync(x => x.IsActive == true && x.TypeFlag == category.TypeFlag);

                bool isCategoryNameExists = await _context.AM_MainCategory
                    .AnyAsync(x => x.IsActive == true && x.Name == category.Name);

                // if (isCategoryTypeExists )
                // {
                //     return new Result
                //     {
                //         Message = "Category Type and Category Name already exist.",
                //         Status = Status.Success,
                //         Data = null
                //     };
                // }
                // else 
                if (isCategoryNameExists)
                {
                    return new Result
                    {
                        Message = "Category Name already exists.",
                        Status = Status.Success,
                        Data = null
                    };
                }
                // else if (isCategoryNameExists)
                // {
                //     return new Result
                //     {
                //         Message = "Category Name already exists.",
                //         Status = Status.Success,
                //         Data = null
                //     };
                // }

                // Create Category
                var createdCategory = await _categoryRepository.CreateMainCategory(category);

                long DefaultFacility = await _context.UserMaster
                    .Where(u => u.UserId == category.LoginUserId)
                    .Select(u => (long)u.DefaultFacilityId)
                    .FirstOrDefaultAsync();

                long eventId = _eventLogService.LogEvent(
                    DefaultFacility, "", category.ModuleId, category.MenuId, "Create",
                    $"Created category: {category.Name}", category.LoginUserId
                );

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = category
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(category.ModuleId, category.MenuId, "category",
                    "Create category", ex.Message, category.LoginUserId);

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<Result> UpdateMainCategory(MainCategory category)
        {

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existingCategory = _context.AM_MainCategory.Find(category.MainCategoryID);
                if (existingCategory == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                // Call the repository to update the Category details and capture the modified entity
                var updatedCategory = await _categoryRepository.UpdateMainCategory(category);
                if (updatedCategory == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                var olduserdata = existingCategory.Clone();

                long DefaultFacility = await (from um in _context.UserMaster
                .Where(u => u.UserId == category.LoginUserId)
                                              select (long)um.DefaultFacilityId).FirstOrDefaultAsync();

                long eventId = _eventLogService.LogEvent(DefaultFacility, "", category.ModuleId, category.MenuId, "Update", $"Updated Category {category.Name}", category.LoginUserId);
                //_context.AddAuditLogs(eventId, DefaultFacility, "", category.ModuleId, category.MenuId, category.LoginUserId, olduserdata, category);


                await transaction.CommitAsync();
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = category
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(category.ModuleId, category.MenuId, "UpdateCompany - Service",
                    ex.Message, ex.StackTrace, category.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }


        public async Task<Result> DeleteMainCatgory(long categoryId, long LoginUserId, int MenuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == MenuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existingCategory = await (from um in _context.AM_MainCategory
                   .Where(u => u.MainCategoryID == categoryId)
                   .DefaultIfEmpty()
                                          select um).FirstOrDefaultAsync();


            long DefaultFacility = await (from um in _context.UserMaster
                .Where(u => u.UserId == LoginUserId)
                                          select (long)um.DefaultFacilityId).FirstOrDefaultAsync();
            if (existingCategory == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = categoryId.ToString()

                };
            }

            try
            {
                existingCategory.IsDeleted = true;
                await _categoryRepository.DeleteMainCatgory(categoryId, LoginUserId, moduleId, MenuId);
                long eventId = _eventLogService.LogEvent(DefaultFacility, "", moduleId, MenuId, "Delete", $"Deleted Category {existingCategory.Name}", LoginUserId);


                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = categoryId.ToString()

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, MenuId, "Category", "Delete", ex.Message, LoginUserId);
                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }

        public async Task<IList<SubCategory>> GetAllSubCategory()
        {
            try
            {
                var subCategoryList = await _categoryRepository.GetAllSubCategory();
                return subCategoryList;
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        // create sub_category
        public async Task<SubCategory> GetSubCategoryById(int id)
        {
            try
            {
                var SubCategory = await _categoryRepository.GetSubCategoryById(id);
                return SubCategory;
            }
            catch (Exception ex)
            {
                throw;
            }

        }
        public async Task<Result> CreateSubCategory(SubCategory SubCategory)
        {
            try
            {
                // Check if Type or CategoryName already exists
                bool isSubCategoryTypeExists = await _context.am_SubCategory
                    .AnyAsync(x => x.IsActive && x.TypeFlag == SubCategory.TypeFlag);

                bool isSubCategoryNameExists = await _context.am_SubCategory
                    .AnyAsync(x => x.IsActive && x.Name == SubCategory.Name);

                if (isSubCategoryTypeExists && isSubCategoryNameExists)
                {
                    return new Result
                    {
                        Message = "SubCategory Type and SubCategory Name already exist.",
                        Status = Status.Success,
                        Data = null
                    };
                }
                else if (isSubCategoryTypeExists)
                {
                    return new Result
                    {
                        Message = "SubCategory Type already exists.",
                        Status = Status.Success,
                        Data = null
                    };
                }


                // Create SubCategory
                var CreateSubCategory = await _categoryRepository.CreateSubCategory(SubCategory);

                long DefaultFacility = await _context.UserMaster
                    .Where(u => u.UserId == SubCategory.LoginUserId)
                    .Select(u => (long)u.DefaultFacilityId)
                    .FirstOrDefaultAsync();

                long eventId = _eventLogService.LogEvent(
                    DefaultFacility, "", SubCategory.ModuleId, SubCategory.MenuId, "Create",
                    $"Created SubCategory: {SubCategory.Name}", SubCategory.LoginUserId
                );

                return new Result
                {
                    Message = Message.Add,
                    Status = Status.Success,
                    Data = CreateSubCategory
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(SubCategory.ModuleId, SubCategory.MenuId, "category",
                    "Create SubCategory", ex.Message, SubCategory.LoginUserId);

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }


        public async Task<Result> UpdateSubCategory(SubCategory subCategory)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existingSubCategory = _context.am_SubCategory.Find(subCategory.SubCategoryID);
                if (existingSubCategory == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                // Call the repository to update the Category details and capture the modified entity
                var updatedSubCategory = await _categoryRepository.UpdateSubCategory(subCategory);
                if (updatedSubCategory == null)
                {
                    return new Result
                    {
                        Message = Message.NoRecord,
                        Status = Status.Success,
                        Data = null
                    };
                }
                var olduserdata = existingSubCategory.Clone();

                long DefaultFacility = await (from um in _context.UserMaster
                                              .Where(u => u.UserId == subCategory.LoginUserId)
                                              select (long)um.DefaultFacilityId).FirstOrDefaultAsync();

                long eventId = _eventLogService.LogEvent(DefaultFacility, "", subCategory.ModuleId, subCategory.MenuId, "Update", $"Updated SubCategory {subCategory.Name}", subCategory.LoginUserId);
                //_context.AddAuditLogs(eventId, DefaultFacility, "", category.ModuleId, category.MenuId, category.LoginUserId, olduserdata, category);

                await transaction.CommitAsync();
                return new Result
                {
                    Message = Message.Update,
                    Status = Status.Success,
                    Data = updatedSubCategory
                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(subCategory.ModuleId, subCategory.MenuId, "UpdateSubCategory - Service",
                    ex.Message, ex.StackTrace, subCategory.LoginUserId);

                await transaction.RollbackAsync();

                return new Result
                {
                    Message = Message.Failure,
                    Status = Status.Failure,
                    Data = null
                };
            }
        }


        public async Task<Result> DeleteSubCategory(long subCategoryId, long loginUserId, int menuId)
        {
            int moduleId = await (from um in _context.Menu
            .Where(u => u.MenuId == menuId)
                                  select um.ModuleId).FirstOrDefaultAsync() ?? 0;


            var existingSubCategory = await (from um in _context.am_SubCategory
                   .Where(u => u.SubCategoryID == subCategoryId)
                   .DefaultIfEmpty()
                                             select um).FirstOrDefaultAsync();


            long DefaultFacility = await (from um in _context.UserMaster
                .Where(u => u.UserId == loginUserId)
                                          select (long)um.DefaultFacilityId).FirstOrDefaultAsync();
            if (existingSubCategory == null)
            {
                return new Result
                {
                    Message = Message.NoRecord,
                    Status = Status.Success,
                    Data = subCategoryId.ToString()

                };
            }

            try
            {
                existingSubCategory.IsDeleted = true;
                await _categoryRepository.DeleteSubCatgory(subCategoryId, loginUserId, moduleId, menuId);
                long eventId = _eventLogService.LogEvent(DefaultFacility, "", moduleId, menuId, "Delete", $"Deleted SubCategory  {existingSubCategory.Name}", loginUserId);

                return new Result
                {
                    Message = Message.Delete,
                    Status = Status.Success,
                    Data = subCategoryId.ToString()

                };
            }
            catch (Exception ex)
            {
                await _errorLogService.LogErrorAsync(moduleId, menuId, "SubCategory", "Delete", ex.Message, loginUserId);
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
