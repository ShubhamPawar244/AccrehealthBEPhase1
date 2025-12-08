using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIResult = WebAPI.Models.Common.Result;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Implementation.MainMaster;
using WebAPI.Models.Common;
using Microsoft.AspNetCore.Http;
using WebAPI.Models.Incident;
namespace WebAPI.Services.Contracts.MainMaster
{
    public interface IStaffDemographyService
    {
        //Tab
        Task<APIResult> PageLoadStaffDemographyData(long MenuId, long LoginUserId, int HeaderFacilityId);
        Task<APIResult> CreateStaffDemography(List<MM_StaffDemography> staffDemographySave, List<IFormFile> attachments);

        Task<APIResult> GetAllStaffDemographyTab(StaffDemographyListParams staffdemographyListParams);

        Task<APIResult> ReorderStaffDemographyTabs(List<MM_Tabs> staffDemographyTabs);

        Task<APIResult> CreateStaffDemographyTab(MM_Tabs mm_tabs);
        Task<APIResult> UpdateStaffDemographyTab(MM_Tabs mm_tabs);
        Task<APIResult> DeleteStaffDemographyTab(int TabId, long LoginUserId, int MenuId);
        Task<APIResult> GetStaffDemographyById(int TabId, long LoginUserId);

        //License
        Task<APIResult> GetAllStaffDemographyLicense(StaffDemographyLicenseListParams staffdemographyLicenseListParams);
        Task<APIResult> CreateStaffDemographyLicense(MM_License mm_license);
        Task<APIResult> UpdateStaffDemographyLicense(MM_License mm_license);
        Task<APIResult> GetStaffDemographyLicenseById(int LicenseId, long LoginUserId);
        Task<APIResult> DeleteStaffDemographyLicense(int TabId, long LoginUserId, int MenuId);

        //AdditionalTab

        Task<APIResult> GetAllStaffDemographyAdditional(StaffDemographyAdditionalListParams staffdemographyAdditionalListParams);
        Task<APIResult> CreateStaffDemographyAdditional(MM_AdditionalTab mm_additionaltab);
        Task<APIResult> UpdateStaffDemographyAdditional(MM_AdditionalTab mm_additionaltab);
        Task<APIResult> GetStaffDemographyAdditionalById(int AdditionalTabId, long LoginUserId);
        Task<APIResult> DeleteStaffDemographyAddition(int AdditionalTabId, long LoginUserId, int MenuId);

        //Certification

        Task<APIResult> GetAllStaffDemographyCertification(StaffDemographyCertificationListParams staffdemographyCertificationListParams);
        Task<APIResult> CreateStaffDemographyCertification(MM_Certification mm_Certification);
        Task<APIResult> UpdateStaffDemographyCertification(MM_Certification mm_Certification);
        Task<APIResult> GetStaffDemographyCertificationById(int CertificateId, long LoginUserId);

        //Verification Status
        Task<APIResult> GetStaffDemographyAllVerificationStatus(StaffDemographyVerificationStatusListParams staffdemographyVerificationStatusListParams);
        Task<APIResult> CreateStaffDemographyVerificationStatus(MM_VerificationStatus mm_verificationstatus);
        Task<APIResult> UpdateStaffDemographyVerificationStatus(MM_VerificationStatus mm_verificationstatus);
        Task<APIResult> GetStaffdemographyVerificationStatusById(int VerificationId, long LoginUserId);

        //Verification By HR
        Task<APIResult> GetStaffDemographyAllVerificationByHR(StaffDemographyVerificationByHRListParams staffdemographyVerificationByHRListParams);
        Task<APIResult> CreateStaffDemographyVerificationByHR(MM_VerificationByHR mm_verificationbyhr);
        Task<APIResult> UpdateStaffDemographyVerificationByHR(MM_VerificationByHR mm_verificationbyhr);
        Task<APIResult> GetStaffdemographyVerificationByHRById(int HRVerificationId, long LoginUserId);
    }
}
