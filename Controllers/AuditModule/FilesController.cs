using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule.DTO;
using WebAPI.Services.Contracts.AuditModule;
using WebAPI.Services.Implementation.AuditModule;

namespace WebAPI.Controllers.AuditModule
{
    [Authorize]
    [Route("api/files")]
    [ApiController]
    public class FilesController : Controller
    {
        private readonly IFileService _service;
        private readonly string _storagePath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
        public FilesController(IFileService service)
        {
            _service = service;

            if (!Directory.Exists(_storagePath))
                Directory.CreateDirectory(_storagePath);
        }



        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload([FromForm] FileUploadRequest request)
        {
        var file = request.File;

            if (file == null || file.Length == 0)
            {
                // Case: No file content — insert only metadata
                var fileName = request.FileName ?? "Untitled";
                var contentType ="application/octet-stream";
                byte[] emptyContent = Array.Empty<byte>(); // empty bytes

                await _service.SaveFileAsync(fileName, contentType, emptyContent);

                return Ok(new { Message = "File metadata saved successfully (no content).", FileName = fileName });
            }

                // Case: File provided
                var filePath = Path.Combine(_storagePath, file.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                byte[] fileContent;
                using (var memoryStream = new MemoryStream())
                {
                    await file.CopyToAsync(memoryStream);
                    fileContent = memoryStream.ToArray();
                }

            await _service.SaveFileAsync(file.FileName, file.ContentType, fileContent);

            return Ok(new { Message = "File uploaded successfully", FileName = file.FileName });
        }



        [HttpGet("download/{fileName}")]
        public async Task<IActionResult> Download(string fileName)
        {
            var filePath = Path.Combine(_storagePath, fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound("File not found.");

            var fileMeta = await _service.GetFileByNameAsync(fileName);
            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);

            return File(fileBytes, fileMeta.ContentType, fileName);
        }


       
        [HttpGet("all")]
        public async Task<IActionResult> GetAllFiles()
        {
            var files = await _service.GetAllFilesAsync();
            return Ok(files);
        }



        //Excel upload + auto-convert to JSON
        [HttpPost("upload-excel")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadExcel([FromForm] FileUploadRequest request)
        {
            var file = request.File;

            if (file == null || file.Length == 0)
                return BadRequest(new { Message = "No Excel file uploaded." });

            try
            {
                // Step 1: Convert Excel to JSON using service layer
                var excelData = await _service.ConvertExcelToJsonAsync(file);

                // Step 2: Save file content and metadata
                using var memoryStream = new MemoryStream();
                await file.CopyToAsync(memoryStream);
                var fileBytes = memoryStream.ToArray();

                await _service.SaveFileAsync(file.FileName, file.ContentType, fileBytes);

                // Step 3: Return response with JSON data
                return Ok(new
                {
                    Message = "Excel file uploaded and converted successfully.",
                    FileName = file.FileName,
                    RowCount = excelData.Count, 
                    Data = excelData
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Error processing Excel file.", Error = ex.Message });
            }
        }



        ////// Get Excel file from DB, convert to JSON, and return as downloadable file
        //[HttpGet("convert-excel/{fileName}")]
        //public async Task<IActionResult> ConvertExcelFromDatabase(string fileName)
        //{
        //    try
        //    {
        //        // case 1: URL decode the filename
        //        var decodedFileName = Uri.UnescapeDataString(fileName);

        //        // case 2: Get file from DB
        //        var fileEntity = await _service.GetFileByNameAsync(decodedFileName);
        //        if (fileEntity == null || fileEntity.Content == null || fileEntity.Content.Length == 0)
        //        {
        //            return NotFound(new { Message = $"File '{decodedFileName}' not found or empty." });
        //        }

        //        // case 3: More flexible Excel validation
        //        var validExtensions = new[] { ".xlsx", ".xls", ".xlsm", ".docx"};
        //        var validContentTypes = new[]
        //        {
        //                "spreadsheet",
        //                "excel",
        //                "application/vnd.ms-excel",
        //                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        //        };

        //        bool isValidExtension = validExtensions.Any(ext =>
        //            decodedFileName.EndsWith(ext, StringComparison.OrdinalIgnoreCase));

        //        bool isValidContentType = validContentTypes.Any(ct =>
        //            fileEntity.ContentType?.Contains(ct, StringComparison.OrdinalIgnoreCase) == true);

        //        if (!isValidExtension && !isValidContentType)
        //        {
        //            return BadRequest(new
        //            {
        //                Message = $"File is not a valid Excel format. File: {decodedFileName}, Type: {fileEntity.ContentType}"
        //            });
        //        }

        //        // case 4: Convert Excel to JSON using your service method
            
        //        using var memoryStream = new MemoryStream(fileEntity.Content);
        //        memoryStream.Position = 0; 

        //        // Create a mock IFormFile from the byte array
        //        var formFile = new FormFile(memoryStream, 0, fileEntity.Content.Length, decodedFileName, decodedFileName)
        //        {
        //            Headers = new HeaderDictionary(),
        //            ContentType = fileEntity.ContentType
        //        };

        //        var excelData = await _service.ConvertExcelToJsonAsync(formFile);

        //        // case 5: Convert to JSON string
        //        var jsonString = System.Text.Json.JsonSerializer.Serialize(excelData,
        //            new System.Text.Json.JsonSerializerOptions { WriteIndented = true });

        //        // case 6: Convert JSON to bytes for download
        //        var jsonBytes = System.Text.Encoding.UTF8.GetBytes(jsonString);

        //        // case 7: Set downloadable file name
        //        var jsonFileName = Path.GetFileNameWithoutExtension(decodedFileName) + ".json";

        //        // case 8: Return downloadable JSON file
        //        return File(jsonBytes, "application/json", jsonFileName);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { Message = "Error converting Excel from database.", Error = ex.Message });
        //    }
        //}









        //[HttpGet("convert-excel/{fileName}")]

        //public async Task<IActionResult> ConvertExcelFromDatabase(string fileName)
        //{
        //    try
        //    {
        //        // Step 1: Get file from DB
        //        var fileEntity = await _service.GetFileByNameAsync(fileName);
        //        if (fileEntity == null || fileEntity.Content == null || fileEntity.Content.Length == 0)
        //            return NotFound(new { Message = "File not found or has no content." });

        //        // Step 2: Verify it's an Excel file
        //        if (!fileEntity.ContentType.Contains("excel") &&
        //            !fileEntity.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) &&
        //            !fileEntity.FileName.EndsWith(".xls", StringComparison.OrdinalIgnoreCase))
        //        {
        //            return BadRequest(new { Message = "File is not an Excel type." });
        //        }

        //        // Step 3: Convert byte[] to MemoryStream
        //        using var memoryStream = new MemoryStream(fileEntity.Content);

        //        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        //        var records = new List<ExcelRecord>();

        //        using (var reader = ExcelDataReader.ExcelReaderFactory.CreateReader(memoryStream))
        //        {
        //            var result = reader.AsDataSet(new ExcelDataReader.ExcelDataSetConfiguration()
        //            {
        //                ConfigureDataTable = (_) => new ExcelDataReader.ExcelDataTableConfiguration()
        //                {
        //                    UseHeaderRow = true
        //                }
        //            });

        //            var table = result.Tables[0];
        //            foreach (DataRow row in table.Rows)
        //            {
        //                var record = new ExcelRecord();
        //                foreach (DataColumn column in table.Columns)
        //                {
        //                    record.Data[column.ColumnName] = row[column];
        //                }
        //                records.Add(record);
        //            }
        //        }

        //        // Step 4: Convert records to JSON string
        //        var jsonString = System.Text.Json.JsonSerializer.Serialize(records,
        //            new System.Text.Json.JsonSerializerOptions { WriteIndented = true });

        //        // Step 5: Convert JSON to bytes (for download)
        //        var jsonBytes = System.Text.Encoding.UTF8.GetBytes(jsonString);

        //        // Step 6: Set downloadable file name (same as Excel but with .json)
        //        var jsonFileName = Path.GetFileNameWithoutExtension(fileEntity.FileName) + ".json";

        //        // Step 7: Return downloadable JSON file
        //        return File(jsonBytes, "application/json", jsonFileName);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { Message = "Error converting Excel from database.", Error = ex.Message });
        //    }




    }
}








































//[HttpPost("upload")]
//[Consumes("multipart/form-data")]
//public async Task<IActionResult> Upload([FromForm] FileUploadRequest request)
//{
//    var file = request.File;

//    if (file == null || file.Length == 0)
//        return BadRequest("No file uploaded.");

//    var filePath = Path.Combine(_storagePath, file.FileName);

//    using (var stream = new FileStream(filePath, FileMode.Create))
//    {
//        await file.CopyToAsync(stream);
//    }

//    await _service.SaveFileAsync(file.FileName, file.ContentType);

//    return Ok(new { Message = "File uploaded successfully", FileName = file.FileName });
//}

//[HttpPost("upload")]
//public async Task<IActionResult> Upload([FromForm] IFormFile file)
//{
//    if (file == null || file.Length == 0)
//        return BadRequest("No file uploaded.");

//    var filePath = Path.Combine(_storagePath, file.FileName);

//    using (var stream = new FileStream(filePath, FileMode.Create))
//    {
//        await file.CopyToAsync(stream);
//    }

//    await _service.SaveFileAsync(file.FileName, file.ContentType);

//    return Ok(new { Message = "File uploaded successfully", FileName = file.FileName });
//}








