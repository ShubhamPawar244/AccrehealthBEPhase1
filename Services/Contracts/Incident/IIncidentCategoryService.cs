using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using APIResult = WebAPI.Models.Common.Result;

namespace WebAPI.Services.Contracts.Incident
{
    public interface IIncidentCategoryService
    {
        #region Page Load
        Task<APIResult> GetPageLoadFacility(int ModuleId, int MenuId, long LoginUserId);
        Task<APIResult> GetPageLoadAffectedCategory(int ModuleId, int MenuId, long LoginUserId, long HeaderFacilityId);
        Task<APIResult> GetPageLoadMainCategory(int ModuleId, int MenuId, long LoginUserId, int AffectedCategoryId, long HeaderFacilityId);
        Task<APIResult> GetPageLoadSubCategory(int ModuleId, int MenuId, long LoginUserId, long MainCategoryId);
        Task<APIResult> GetPageLoadIncidentDetail(int ModuleId, int MenuId, long LoginUserId, long SubCategoryId);
        Task<APIResult> GetPageLoadPageName(int ModuleId, int MenuId, long LoginUserId);
        #endregion

        #region Affected Category
        Task<APIResult> GetAllAffectedCategory(AffectedCategoryParams affectedCategoryParams);
        Task<APIResult> CreateAffectedCategory(IM_AffectedCategory affectedCategory);
        Task<APIResult> GetAffectedCategoryById(int AffectedCategoryId, long LoginUserId, int MenuId);
        Task<APIResult> UpdateAffectedCategory(IM_AffectedCategory affectedCategory);
        Task<APIResult> DeleteAffectedCategory(int AffectedCategoryId, long LoginUserId, int MenuId);
        Task<APIResult> DownloadData(AffectedCategoryParams affectedCategoryParams, string downloadType = "Excel");
        #endregion

        #region Main Category
        Task<APIResult> GetAllMainCategory(MainCategoryParams mainCategoryParams);
        Task<APIResult> CreateMainCategory(IM_MainCategory mainCategory);
        Task<APIResult> GetMainCategoryById(int MainCategoryId, long LoginUserId, int MenuId);
        Task<APIResult> UpdateMainCategory(IM_MainCategory mainCategory);
        Task<APIResult> DeleteMainCategory(int MainCategoryId, long LoginUserId, int MenuId);
        Task<APIResult> DownloadData(MainCategoryParams mainCategoryParams, string downloadType = "Excel");
        #endregion

        #region Main Category Questions
        Task<APIResult> GetMainCategoryFormBuilderById(MainCategoryQuestionsParams mainCategoryQuestionsParams);
        Task<APIResult> SaveMainCategoryFormBuilder(MainCategoryFormBuilder formBuilder);
        #endregion

        #region Sub Category
        Task<APIResult> GetAllSubCategory(SubCategoryParams subCategoryParams);
        Task<APIResult> CreateSubCategory(IM_IncidentSubCategory subCategory);
        Task<APIResult> GetSubCategoryById(int SubCategoryId, long LoginUserId, int MenuId);
        Task<APIResult> UpdateSubCategory(IM_IncidentSubCategory subCategory);
        Task<APIResult> DeleteSubCategory(int SubCategoryId, long LoginUserId, int MenuId);
        Task<APIResult> DownloadData(SubCategoryParams subCategoryParams, string downloadType = "Excel");
        #endregion

        #region Sub Category Questions
        Task<APIResult> GetSubCategoryFormBuilderById(SubCategoryQuestionsParams subCategoryQuestionsParams);
        Task<APIResult> SaveSubCategoryFormBuilder(SubCategoryFormBuilder formBuilder);
        #endregion

        #region Incident Detail
        Task<APIResult> GetAllIncidentDetail(IncidentDetailParams incidentDetailParams);
        Task<APIResult> CreateIncidentDetail(IM_IncidentDetail incidentDetail);
        Task<APIResult> GetIncidentDetailById(int IncidentDetailId, long LoginUserId, int MenuId);
        Task<APIResult> UpdateIncidentDetail(IM_IncidentDetail incidentDetail);
        Task<APIResult> DeleteIncidentDetail(int IncidentDetailId, long LoginUserId, int MenuId);
        Task<APIResult> DownloadData(IncidentDetailParams incidentDetailParams, string downloadType = "Excel");
        #endregion

        #region Incident Detail Questions
        Task<APIResult> GetIncidentDetailFormBuilderById(IncidentDetailQuestionsParams incidentDetailQuestionsParams);
        Task<APIResult> SaveIncidentDetailFormBuilder(IncidentDetailFormBuilder formBuilder);
        #endregion
    }
}
