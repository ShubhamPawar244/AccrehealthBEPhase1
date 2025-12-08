namespace WebAPI.Models.Common
{
    public class Result
    {
        public string Message { get; set; }

        public Status Status { get; set; }

        public object Data { get; set; }
    }
    public enum Status
    {
        Success,
        Failure
    }

    public static class Message
    {
        //----------common messages start-------------------//
        public const string Add = "Record Created Successfully";
        public const string Update = "Record Updated Successfully";
        public const string Delete = "Record Deleted Successfully";
        public const string Failure = "Operation Failed";
        public const string NoRecord = "No Record Found";
        public const string Submit = "Record Submitted Successfully";
        public const string Approved = "Record Approved Successfully";
        public const string Reject = "Record Rejected Successfully";
        public const string Cancel = "Record Cancelled Successfully";
        public const string Upload = "Record Uploaded Successfully";
        public const string Fetch = "Record Fetched Successfully";
        public const string Exist = "Record Already Exist";
        public const string FileSuccess = "File Generated Successfully";
        public const string FileFailure = "File Generation Failed";
        public const string InvalidLicense = "Invalid License Key! Please contact System Admin...";
        public const string LicenseActivated = "License Key Activated Successfully";
        public const string MailSendSuccess = "Mail Sent Sucessfully";
        public const string FacilityNull = "Facility Cannot be null or Empty";
        public const string FacilityInvalid = "Facility Cannot be Invalid";        
        public const string InvalidPayload = "Invalid Request Payload";
        public const string InvalidFileType = "Invalid file type. Only Images, PDF, Word and Excel files are allowed.";
        public const string ValidationFailed = "Validation Failed";
        public const string ImportSuccess = "Import Successful";
        public const string ExcelFormat = "Invalid file format. Only .xlsx files are supported.";
        public const string NoExcelAttachment = "No Excel Attachment Found";
        public const string NoData = "The provided Excel file contains no data.";
        public const string ProcessingError = "An error occurred while processing the file.";
        public const string Success = "Success";
        public const string NotExist = "does not Exist";             
        //----------common messages end-------------------//

        //----------incident messages start-------------------//
        public const string NoIncidentNumber = "Incident Number not mapped for this Facility. Contact Administrator";
        public const string CAExist = "Category Affected already exists";
        public const string CLExist = "Consequence Level already exists";
        public const string ConseqExist = "Consequence already exists";
        public const string LHExist = "Likelihood already exists";
        public const string ScoreExist = "Score already exists";
        public const string IRLExist = "Incident Risk Level already exists";
        public const string IRNExist = "Incident Reference Number already exists";
        public const string INTExist = "Incident Type already exists for Facility";
        public const string IHLExist = "Harm Level already exists for Facility";
        public const string IMHLExist = "Medication Harm Level already exists for Facility";
        public const string CMFExist = "Contributing Main Factor already exists for Facility";
        public const string CSFExist = "Contributing Sub Factor already exists for Facility";
        public const string ISNLExist = "Level of Staff Negligence already exists for Facility";
        public const string IEBExist = "Report to External Body already exists for Facility";
        public const string IJLExist = "JAWDA Incident Level already exists for Facility";
        public const string ReusePassword = "ReusePassword does not Exist";
        public const string Merge = "Incident Merged Successfully";
        public const string Skip = "Investigation Skipped Successfully";
        public const string Request = "Opinion Requested Successfully";
        public const string Assigned = "Investigator Assigned Successfully";
        public const string ReAssigned = "{0} Re-Assigned Successfully";
        public const string RCAQExist = "RCA Question Incident Level already exists";
        public const string MCExist = "Main Category already exists";
        public const string SCExist = "SubCategory already exists";
        public const string IDExist = "Incident Detail already exists";
        public const string UserMerge = "User Merged Successfully";
        public const string CustomDashboardExist = " is Already Exist for this facility.";        
        //----------incident messages end-------------------//
    }

}


