using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using APIResult = WebAPI.Models.Common.Result;
namespace WebAPI.Services.Contracts.Incident
{
    public interface IRiskLevelCalculationService
    {
        #region Category Affected
        Task<APIResult> GetAllCategoryAffected(CategoryAffectedParams categoryAffectedParams);
        Task<APIResult> CreateCategoryAffected(IM_CategoryAffected categoryAffected);
        Task<APIResult> GetCategoryAffectedById(int CategoryAffectedId,long LoginUserId,int MenuId);
        Task<APIResult> UpdateCategoryAffected(IM_CategoryAffected categoryAffected);
        Task<APIResult> DeleteCategoryAffected(int CategoryAffectedId, long LoginUserId, int MenuId);
        Task<APIResult> ReorderCategoryAffected(List<IM_CategoryAffected> categoryAffected);
        #endregion

        #region Consequence Level
        Task<APIResult> GetAllConsequenceLevel(ConsequenceLevelParams riskLevelCalculationParams);
        Task<APIResult> CreateConsequenceLevel(IM_ConsequenceLevel consequenceLevel);
        Task<APIResult> GetConsequenceLevelById(int ConsequenceLevelId, long LoginUserId, int MenuId);
        Task<APIResult> UpdateConsequenceLevel(IM_ConsequenceLevel consequenceLevel);
        Task<APIResult> DeleteConsequenceLevel(int ConsequenceLevelId, long LoginUserId, int MenuId);
        Task<APIResult> ReorderConsequenceLevel(List<IM_ConsequenceLevel> consequenceLevel);
        #endregion

        #region Consequence
        Task<APIResult> GetAllConsequence(ConsequenceParams riskLevelCalculationParams);
        Task<APIResult> CreateConsequence(IM_Consequence consequence);
        Task<APIResult> GetConsequenceById(int ConsequenceId, long LoginUserId, int MenuId);
        Task<APIResult> UpdateConsequence(IM_Consequence consequence);
        Task<APIResult> DeleteConsequence(int ConsequenceId, long LoginUserId, int MenuId);
        Task<APIResult> ReorderConsequence(List<IM_Consequence> consequence);
        #endregion

        #region Likelihood
        Task<APIResult> GetAllLikelihood(LikelihoodParams riskLevelCalculationParams);
        Task<APIResult> CreateLikelihood(IM_Likelihood likelihood);
        Task<APIResult> GetLikelihoodById(int LikelihoodId, long LoginUserId, int MenuId);
        Task<APIResult> UpdateLikelihood(IM_Likelihood likelihood);
        Task<APIResult> DeleteLikelihood(int LikelihoodId, long LoginUserId, int MenuId);
        Task<APIResult> ReorderLikelihood(List<IM_Likelihood> likelihood);
        #endregion

        #region Incident Risk Level
        Task<APIResult> GetAllIncidentRiskLevel(IncidentRiskLevelParams riskLevelCalculationParams);
        Task<APIResult> CreateIncidentRiskLevel(IM_IncidentRiskLevel incidentRiskLevel);
        Task<APIResult> GetIncidentRiskLevelById(int IncidentRiskLevelId, long LoginUserId, int MenuId);
        Task<APIResult> UpdateIncidentRiskLevel(IM_IncidentRiskLevel incidentRiskLevel);
        Task<APIResult> DeleteIncidentRiskLevel(int IncidentRiskLevelId, long LoginUserId, int MenuId);
        Task<APIResult> ReorderIncidentRiskLevel(List<IM_IncidentRiskLevel> incidentRiskLevel);
        #endregion

        #region Incident Risk Level Calculation
        Task<APIResult> GetAllIncidentRiskLevelCalculation(IncidentRiskLevelCalculationParams riskLevelCalculationParams);
        Task<APIResult> SaveIncidentRiskLevelCalculation(IncidentRiskLevelCalculationParams incidentRiskLevelCalculationParams);

        #endregion

    }
}
