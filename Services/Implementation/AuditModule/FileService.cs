using ExcelDataReader;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.AuditModule.DTO;
using WebAPI.Respository.Contracts.AuditModule;
using WebAPI.Services.Contracts.AuditModule;

namespace WebAPI.Services.Implementation.AuditModule
{
    public class FileService : IFileService
    {
        private readonly IFileRepository _repository;

        public FileService(IFileRepository repository)
        {
            _repository = repository;
            
        }

        public async Task<FileUploads> SaveFileAsync(string fileName, string contentType, byte[] content)
        {
            var file = new FileUploads
            {
                FileName = fileName,
                ContentType = contentType,
                Size = content.Length, 
               
            };

            return await _repository.SaveFileAsync(file);
        }



        public async Task<FileUploads> GetFileByNameAsync(string fileName)
        {
            return await _repository.GetFileByNameAsync(fileName);
        }



        public async Task<List<FileUploads>> GetAllFilesAsync()
        {
            return await _repository.GetAllFilesAsync();
        }


        public async Task<List<ExcelRecord>> ConvertExcelToJsonAsync(IFormFile file)
        {
            using var stream = file.OpenReadStream();
            return await ConvertExcelStreamToJsonAsync(stream);
        }



        public async Task<List<ExcelRecord>> ConvertExcelToJsonAsync(byte[] fileContent)
        {
            using var stream = new MemoryStream(fileContent);
            return await ConvertExcelStreamToJsonAsync(stream);
        }


        private async Task<List<ExcelRecord>> ConvertExcelStreamToJsonAsync(Stream stream)
        {
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            var records = new List<ExcelRecord>();

            using var reader = ExcelReaderFactory.CreateReader(stream);
            var result = reader.AsDataSet(new ExcelDataSetConfiguration()
            {
                ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                {
                    UseHeaderRow = true
                }
            });

            var table = result.Tables[0];

            foreach (DataRow row in table.Rows)
            {
                var record = new ExcelRecord();
                foreach (DataColumn column in table.Columns)
                {
                    record.Data[column.ColumnName] = row[column];
                }
                records.Add(record);
            }

            return records;
        }





    }


}

