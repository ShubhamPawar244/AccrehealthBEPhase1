using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Models.MainMaster;
using WebAPI.Services.Implementation.MainMaster;
namespace WebAPI.Respository.Contracts.MainMaster
{
    public interface IStaffDemographyRepo
    {
        public Task<List<MM_Tabs>> ReorderStaffDemographyTabs(List<MM_Tabs> staffDemographyTabs);

        public Task<object> PageLoadStaffDemographyData(long LoginUserId, int ModuleId, int MenuId, int HeaderFacilityId);

        public Task<List<MM_StaffDemography>> CreateStaffDemography(List<MM_StaffDemography> mm_staffdemography, List<MM_StaffDemography> staffDemographyAttachments);

        //Tab
        Task<PaginatedResponse<object>> GetAllStaffDemographyTab(StaffDemographyListParams StaffDemographyListParams);
        public Task<MM_Tabs> CreateStaffDemographyTab(MM_Tabs mm_tabs);
        public Task<MM_Tabs> UpdateStaffDemographyTab(MM_Tabs mm_tabs);
        public Task<MM_Tabs> DeleteStaffDemographyTab(int TabId, long LoginUserId, int moduleId, int menuId);
        public Task<object> GetStaffDemographybyID(int TabId, long LoginUserId, int moduleId, int menuId);

        //License
        Task<PaginatedResponse<object>> GetAllStaffDemographyLicense(StaffDemographyLicenseListParams staffdemographyLicenseListParams);
        public Task<MM_License> CreateStaffDemographyLicense(MM_License mm_license);
        public Task<MM_License> UpdateStaffDemographyLicense(MM_License mm_license);
        public Task<object> GetStaffDemographyLicensebyID(int LicenseId, long LoginUserId, int moduleId, int menuId);
        public Task<MM_License> DeleteStaffDemographyLicense(int LicenseId, long LoginUserId, int moduleId, int menuId);

        //Additional

        Task<PaginatedResponse<object>> GetAllStaffDemographyAdditional(StaffDemographyAdditionalListParams staffdemographyAdditionalListParams);
        public Task<MM_AdditionalTab> CreateStaffDemographyAdditional(MM_AdditionalTab mm_additionaltab);
        public Task<MM_AdditionalTab> UpdateStaffDemographyAdditional(MM_AdditionalTab mm_additionaltab);
        public Task<object> GetStaffDemographyAdditionabyID(int AdditionalTabId, long LoginUserId, int moduleId, int menuId);
        public Task<MM_AdditionalTab> DeleteStaffDemographyAddition(int AdditionalTabId, long LoginUserId, int moduleId, int menuId);

        //Certification
        Task<PaginatedResponse<object>> GetAllStaffDemographyCertification(StaffDemographyCertificationListParams staffdemographyCertificationListParams);
        public Task<MM_Certification> CreateStaffDemographyCertification(MM_Certification mm_certification);
        public Task<MM_Certification> UpdateStaffDemographyCertification(MM_Certification mm_certification);
        public Task<object> GetStaffDemographyCertificationbyID(int CertificateId, long LoginUserId, int moduleId, int menuId);



        //Verification Status

        Task<PaginatedResponse<object>> GetStaffDemographyAllVerificationStatus(StaffDemographyVerificationStatusListParams staffdemographyVerificationStatusListParams);
        public Task<MM_VerificationStatus> CreateStaffDemographyVerificationStatus(MM_VerificationStatus mm_verificationstatus);
        public Task<MM_VerificationStatus> UpdateStaffDemographyVerificationStatus(MM_VerificationStatus mm_verificationstatus);
        public Task<object> GetStaffdemographyVerificationStatusById(int VerificationId, long LoginUserId, int moduleId, int menuId);

        //Verification By HR
        Task<PaginatedResponse<object>> GetStaffDemographyAllVerificationByHR(StaffDemographyVerificationByHRListParams staffdemographyVerificationByHRListParams);
        public Task<MM_VerificationByHR> CreateStaffDemographyVerificationByHR(MM_VerificationByHR mm_verificationbyhr);
        public Task<MM_VerificationByHR> UpdateStaffDemographyVerificationByHR(MM_VerificationByHR mm_verificationbyhr);
        public Task<object> GetStaffdemographyVerificationByHRById(int CertificateId, long LoginUserId, int moduleId, int menuId);



    }
}
