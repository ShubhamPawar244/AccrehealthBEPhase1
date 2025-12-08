using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IRiskLevelCalculationRepo
    {
        #region Category Affected
        Task<PaginatedResponse<IM_CategoryAffected>> GetAllCategoryAffected(CategoryAffectedParams categoryAffectedParams);
        public Task<List<IM_CategoryAffected>> CreateCategoryAffected(IM_CategoryAffected categoryAffected);
        public Task<object> GetCategoryAffectedById(int CategoryAffectedId, long LoginUserId, int moduleId, int menuId);
        public Task<IM_CategoryAffected> UpdateCategoryAffected(IM_CategoryAffected categoryAffected);
        public Task<IM_CategoryAffected> DeleteCategoryAffected(int CategoryAffectedId, long LoginUserId, int moduleId, int MenuId);
        public Task<List<IM_CategoryAffected>> ReorderCategoryAffected(List<IM_CategoryAffected> categoryAffected);
        #endregion

        #region Consequence Level
        Task<PaginatedResponse<IM_ConsequenceLevel>> GetAllConsequenceLevel(ConsequenceLevelParams riskLevelCalculationParams);
        public Task<List<IM_ConsequenceLevel>> CreateConsequenceLevel(IM_ConsequenceLevel consequenceLevel);
        public Task<object> GetConsequenceLevelById(int ConsequenceLevelId, long LoginUserId, int moduleId, int menuId);
        public Task<IM_ConsequenceLevel> UpdateConsequenceLevel(IM_ConsequenceLevel consequenceLevel);
        public Task<IM_ConsequenceLevel> DeleteConsequenceLevel(int ConsequenceLevelId, long LoginUserId, int moduleId, int MenuId);
        public Task<List<IM_ConsequenceLevel>> ReorderConsequenceLevel(List<IM_ConsequenceLevel> consequenceLevel);
        #endregion

        #region Consequence
        Task<PaginatedResponse<IM_Consequence>> GetAllConsequence(ConsequenceParams riskLevelCalculationParams);
        public Task<List<IM_Consequence>> CreateConsequence(IM_Consequence consequence);
        public Task<object> GetConsequenceById(int ConsequenceId, long LoginUserId, int moduleId, int menuId);
        public Task<IM_Consequence> UpdateConsequence(IM_Consequence consequence);
        public Task<IM_Consequence> DeleteConsequence(int ConsequenceId, long LoginUserId, int moduleId, int MenuId);
        public Task<List<IM_Consequence>> ReorderConsequence(List<IM_Consequence> consequence);
        #endregion

        #region Likelihood
        Task<PaginatedResponse<IM_Likelihood>> GetAllLikelihood(LikelihoodParams riskLevelCalculationParams);
        public Task<List<IM_Likelihood>> CreateLikelihood(IM_Likelihood likelihood);
        public Task<object> GetLikelihoodById(int LikelihoodId, long LoginUserId, int moduleId, int menuId);
        public Task<IM_Likelihood> UpdateLikelihood(IM_Likelihood likelihood);
        public Task<IM_Likelihood> DeleteLikelihood(int LikelihoodId, long LoginUserId, int moduleId, int MenuId);
        public Task<List<IM_Likelihood>> ReorderLikelihood(List<IM_Likelihood> likelihood);
        #endregion

        #region Incident Risk Level
        Task<PaginatedResponse<IM_IncidentRiskLevel>> GetAllIncidentRiskLevel(IncidentRiskLevelParams riskLevelCalculationParams);
        public Task<List<IM_IncidentRiskLevel>> CreateIncidentRiskLevel(IM_IncidentRiskLevel incidentRiskLevel);
        public Task<object> GetIncidentRiskLevelById(int IncidentRiskLevelId, long LoginUserId, int moduleId, int menuId);
        public Task<IM_IncidentRiskLevel> UpdateIncidentRiskLevel(IM_IncidentRiskLevel incidentRiskLevel);
        public Task<IM_IncidentRiskLevel> DeleteIncidentRiskLevel(int IncidentRiskLevelId, long LoginUserId, int moduleId, int MenuId);
        public Task<List<IM_IncidentRiskLevel>> ReorderIncidentRiskLevel(List<IM_IncidentRiskLevel> incidentRiskLevel);
        #endregion

        #region Incident Risk Level Calculation
        //Task<PaginatedResponse<IM_IncidentRiskLevelCalculation>> GetAllIncidentRiskLevelCalculation(IncidentRiskLevelCalculationParams riskLevelCalculationParams);
        public Task<object> GetAllIncidentRiskLevelCalculation(IncidentRiskLevelCalculationParams riskLevelCalculationParams);
        public Task<List<IM_IncidentRiskLevelCalculation>> SaveIncidentRiskLevelCalculation(IncidentRiskLevelCalculationParams incidentRiskLevelCalculationParams);
        #endregion

    }
}
