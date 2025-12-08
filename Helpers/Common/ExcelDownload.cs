using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace WebAPI.Helpers.Common
{
    public class ExcelDownload
    {
        public const string ExcelMimeType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        public const string DefaultFileName = "Download.xlsx";

        public static FileContentResult GenerateExcelFile<T>(
            List<T> data,
            List<(string TableColumnMapping, string FieldEnglishLabel, bool IsShow)> labelResourceMapping = null)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Data");

                if (data != null && data.Any())
                {
                    var firstItem = data.First();
                    var properties = firstItem.GetType().GetProperties();
                    int columnCount = properties.Length;

                    bool skipFirstColumn = columnCount > 0 && properties[0].Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase);
                    int outputColumnIndex = 1;

                    for (int i = (skipFirstColumn ? 1 : 0); i < columnCount; i++)
                    {
                        string originalHeader = properties[i].Name;
                        string headerToDisplay = originalHeader;

                        var mapping = labelResourceMapping?.FirstOrDefault(
                            x => !string.IsNullOrEmpty(x.TableColumnMapping) &&
                                 x.TableColumnMapping.Equals(originalHeader, StringComparison.OrdinalIgnoreCase));

                        if (mapping != null && !string.IsNullOrEmpty(mapping.Value.TableColumnMapping))
                        {
                            if (mapping.Value.IsShow)
                            {
                                headerToDisplay = mapping.Value.FieldEnglishLabel;
                            }
                            else
                            {
                                continue;
                            }
                        }

                        worksheet.Cell(1, outputColumnIndex).Value = headerToDisplay;
                        outputColumnIndex++;
                    }

                    for (int rowIndex = 0; rowIndex < data.Count; rowIndex++)
                    {
                        int outputDataColumnIndex = 1;

                        for (int columnIndex = (skipFirstColumn ? 1 : 0); columnIndex < columnCount; columnIndex++)
                        {
                            var propertyName = properties[columnIndex].Name;
                            var mapping = labelResourceMapping?.FirstOrDefault(
                                x => !string.IsNullOrEmpty(x.TableColumnMapping) &&
                                     x.TableColumnMapping.Equals(propertyName, StringComparison.OrdinalIgnoreCase));

                            if (mapping != null && !string.IsNullOrEmpty(mapping.Value.TableColumnMapping) && !mapping.Value.IsShow)
                            {
                                continue;
                            }

                            var value = properties[columnIndex].GetValue(data[rowIndex]);
                            string cellValue = string.Empty;

                            if (value is DateTime dateTimeValue)
                            {
                                cellValue = dateTimeValue.TimeOfDay.TotalSeconds == 0
                                    ? dateTimeValue.ToString("dd-MM-yyyy")
                                    : dateTimeValue.ToString("dd-MM-yyyy HH:mm");
                            }
                            else
                            {
                                cellValue = value?.ToString() ?? string.Empty;
                            }

                            worksheet.Cell(rowIndex + 2, outputDataColumnIndex).Value = cellValue;
                            outputDataColumnIndex++;
                        }
                    }
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var excelBytes = stream.ToArray();

                    return new FileContentResult(excelBytes, ExcelMimeType)
                    {
                        FileDownloadName = DefaultFileName
                    };
                }
            }
        }

        public static FileContentResult GenerateDashboardExcelFile(
     List<dynamic> data,
     List<(string TableColumnMapping, string FieldEnglishLabel, bool IsShow)> labelResourceMapping = null)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Data");

                if (data != null && data.Any())
                {
                    var firstItem = data.First();
                    List<string> properties;

                    // Determine properties based on the type of first item
                    if (firstItem is IDictionary<string, object> dict)
                    {
                        properties = dict.Keys.ToList();
                    }
                    else
                    {
                        properties = new List<string>();
                        foreach (PropertyInfo prop in firstItem.GetType().GetProperties())
                        {
                            properties.Add(prop.Name);
                        }
                    }

                    // Remove ID column if it's the last column
                    if (properties.Count > 0 &&
                        (properties[properties.Count - 1].Equals("Id", StringComparison.OrdinalIgnoreCase) ||
                         properties[properties.Count - 1].Equals("ID", StringComparison.OrdinalIgnoreCase)))
                    {
                        properties.RemoveAt(properties.Count - 1);
                    }

                    int outputColumnIndex = 1;

                    // Writing Headers
                    foreach (var property in properties)
                    {
                        string headerToDisplay = property;
                        bool shouldDisplay = true;

                        // Check mapping if labelResourceMapping is provided
                        if (labelResourceMapping != null && labelResourceMapping.Count > 0)
                        {
                            var mapping = labelResourceMapping.FirstOrDefault(
                                x => !string.IsNullOrEmpty(x.TableColumnMapping) &&
                                     x.TableColumnMapping.Equals(property, StringComparison.OrdinalIgnoreCase));

                            if (mapping.TableColumnMapping != null)
                            {
                                shouldDisplay = mapping.IsShow;
                                headerToDisplay = mapping.FieldEnglishLabel ?? property;
                            }
                        }

                        if (shouldDisplay)
                        {
                            worksheet.Cell(1, outputColumnIndex).Value = headerToDisplay;
                            outputColumnIndex++;
                        }
                    }

                    // Writing Data
                    for (int rowIndex = 0; rowIndex < data.Count; rowIndex++)
                    {
                        int outputDataColumnIndex = 1;

                        foreach (var propertyName in properties)
                        {
                            bool shouldDisplay = true;

                            // Check mapping if labelResourceMapping is provided
                            if (labelResourceMapping != null && labelResourceMapping.Count > 0)
                            {
                                var mapping = labelResourceMapping.FirstOrDefault(
                                    x => !string.IsNullOrEmpty(x.TableColumnMapping) &&
                                         x.TableColumnMapping.Equals(propertyName, StringComparison.OrdinalIgnoreCase));

                                if (mapping.TableColumnMapping != null)
                                {
                                    shouldDisplay = mapping.IsShow;
                                }
                            }

                            if (shouldDisplay)
                            {
                                dynamic currentItem = data[rowIndex];
                                var value = GetPropertyValue(currentItem, propertyName);
                                worksheet.Cell(rowIndex + 2, outputDataColumnIndex).Value = value?.ToString() ?? string.Empty;
                                outputDataColumnIndex++;
                            }
                        }
                    }
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var excelBytes = stream.ToArray();
                    return new FileContentResult(excelBytes, ExcelMimeType)
                    {
                        FileDownloadName = DefaultFileName
                    };
                }
            }
        }

        // Helper method to safely get property value
        private static object GetPropertyValue(dynamic item, string propertyName)
        {
            if (item == null) return null;

            // For dictionary
            if (item is IDictionary<string, object> dict)
            {
                return dict.TryGetValue(propertyName, out var value) ? value : null;
            }

            // For other types
            try
            {
                var prop = item.GetType().GetProperty(propertyName);
                return prop?.GetValue(item);
            }
            catch
            {
                return null;
            }
        }

    }
}
