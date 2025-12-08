using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.IO;

namespace WebAPI.Helpers.Common
{
    public class ExcelDownload_old
    {
        public const string ExcelMimeType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        public const string DefaultFileName = "Dowload.xlsx";
        public static FileContentResult GenerateExcelFile<T>(List<T> data)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Data");

                // Load the data into the worksheet
                worksheet.Cell(1, 1).InsertTable(data);

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var excelBytes = stream.ToArray();

                    // Return the FileContentResult directly from the helper
                    return new FileContentResult(excelBytes, ExcelMimeType)
                    {
                        FileDownloadName = DefaultFileName
                    };
                }
            }
        }
    }
}
