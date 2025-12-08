using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace WebAPI.Helpers.Common
{
    public class PDFDownload
    {
        public const string PdfMimeType = "application/pdf";
        public const string DefaultFileName = "Download.pdf";

        public static FileContentResult GeneratePdfFile<T>(
            List<T> data,
            string imageUrl,
            string MenuName,
            string Company,
            string UserName,
            List<(string TableColumnMapping, string FieldEnglishLabel, bool IsShow)> labelResourceMapping = null)
        {
            using (var stream = new MemoryStream())
            {
                var document = new Document(PageSize.A4, 36, 36, 36, 36);
                var writer = PdfWriter.GetInstance(document, stream);
                writer.PageEvent = new PdfPageEvents();
                document.Open();

                var content = writer.DirectContent;
                var pageSize = document.PageSize;
                content.Rectangle(30, 30, pageSize.Width - 60, pageSize.Height - 60);
                content.Stroke();

                // Create a table for the header (company name + image)
                PdfPTable headerTable = new PdfPTable(2);
                headerTable.WidthPercentage = 100; // Full width
                headerTable.SetWidths(new float[] { 3, 1 }); // 3:1 ratio for text and image

                PdfPCell textCell = new PdfPCell(new Phrase(Company, new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD)))
                {
                    Border = Rectangle.NO_BORDER,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    PaddingRight = 10
                };
                headerTable.AddCell(textCell);

                if (!string.IsNullOrEmpty(imageUrl))
                {
                    var image = Image.GetInstance(imageUrl);
                    image.ScaleToFit(100f, 100f);
                    PdfPCell imageCell = new PdfPCell(image)
                    {
                        Border = Rectangle.NO_BORDER,
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        VerticalAlignment = Element.ALIGN_MIDDLE
                    };
                    headerTable.AddCell(imageCell);
                }
                else
                {
                    headerTable.AddCell(new PdfPCell { Border = Rectangle.NO_BORDER });
                }

                document.Add(headerTable);

                PdfPTable titleTable = new PdfPTable(1)
                {
                    WidthPercentage = 100,
                    SpacingBefore = 10,
                    SpacingAfter = 10
                };

                PdfPCell titleCell = new PdfPCell(new Phrase(MenuName, new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD)))
                {
                    BackgroundColor = BaseColor.LIGHT_GRAY,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Padding = 4,
                    Border = Rectangle.BOX
                };

                titleTable.AddCell(titleCell);
                document.Add(titleTable);

                if (data != null && data.Any())
                {
                    var firstItem = data.First();
                    var properties = firstItem.GetType().GetProperties();
                    int columnCount = properties.Length;

                    // Adjust font size based on number of columns
                    int fontSize = columnCount > 5 ? 6 : 8;

                    // Create table with dynamic column count and widths
                    PdfPTable table = new PdfPTable(columnCount)
                    {
                        WidthPercentage = columnCount <= 3 ? 50 : 100,
                        HorizontalAlignment = Element.ALIGN_CENTER
                    };

                    float[] columnWidths = Enumerable.Repeat(1f / columnCount, columnCount).ToArray();
                    table.SetWidths(columnWidths);

                    // Set the header row to repeat on each page
                    table.HeaderRows = 1;

                    // Add headers based on labelResourceMapping and records' column names
                    foreach (var prop in properties)
                    {
                        string columnName = prop.Name;
                        var labelResource = labelResourceMapping?
                            .FirstOrDefault(lr => lr.TableColumnMapping.Equals(columnName, StringComparison.OrdinalIgnoreCase));

                        // Check if labelResource is not null
                        if (labelResource.HasValue)
                        {
                            var label = labelResource.Value; // Unwrap the nullable tuple
                                                             // Use FieldEnglishLabel from labelResource if available
                            string formattedHeader = label.FieldEnglishLabel;

                            if (!label.IsShow)
                            {
                                // Skip this column if IsShow is false
                                continue;
                            }

                            PdfPCell headerCell = new PdfPCell(new Phrase(formattedHeader, new Font(Font.FontFamily.HELVETICA, fontSize, Font.BOLD)))
                            {
                                Padding = 5,
                                HorizontalAlignment = Element.ALIGN_CENTER,
                                VerticalAlignment = Element.ALIGN_MIDDLE,
                                BackgroundColor = BaseColor.LIGHT_GRAY
                            };
                            table.AddCell(headerCell);
                        }
                        else
                        {
                            // If no matching labelResource, use the column name as header
                            string formattedHeader = FormatColumnHeader(columnName);
                            PdfPCell headerCell = new PdfPCell(new Phrase(formattedHeader, new Font(Font.FontFamily.HELVETICA, fontSize, Font.BOLD)))
                            {
                                Padding = 5,
                                HorizontalAlignment = Element.ALIGN_CENTER,
                                VerticalAlignment = Element.ALIGN_MIDDLE,
                                BackgroundColor = BaseColor.LIGHT_GRAY
                            };
                            table.AddCell(headerCell);
                        }
                    }


                    // Add data rows, center-aligning all cells
                    foreach (var item in data)
                    {
                        foreach (var prop in properties)
                        {
                            var value = prop.GetValue(item) ?? string.Empty;
                            string cellValue = "";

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
                            PdfPCell cell = new PdfPCell(new Phrase(cellValue, new Font(Font.FontFamily.HELVETICA, fontSize)))
                            {
                                Padding = 5,
                                HorizontalAlignment = Element.ALIGN_CENTER,
                                VerticalAlignment = Element.ALIGN_MIDDLE,
                                NoWrap = false
                            };
                            table.AddCell(cell);
                        }
                    }

                    document.Add(table);
                }

                // Adding the bordered "Generated By" section after the data table
                PdfPTable infoTable = new PdfPTable(4); // 4 columns for layout: label-value pairs
                infoTable.WidthPercentage = 100;
                infoTable.SetWidths(new float[] { 1f, 2f, 1f, 2f }); // Adjust column widths as needed

                // Add "Generated By" label and value
                infoTable.AddCell(new PdfPCell(new Phrase("Generated By:", new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD))) { Border = Rectangle.NO_BORDER });
                infoTable.AddCell(new PdfPCell(new Phrase(UserName, new Font(Font.FontFamily.HELVETICA, 10))) { Border = Rectangle.NO_BORDER });

                // Add "Generated Date" label and value
                infoTable.AddCell(new PdfPCell(new Phrase("Generated Date:", new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD))) { Border = Rectangle.NO_BORDER });
                infoTable.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToString("dd-MM-yyyy hh:mm tt"), new Font(Font.FontFamily.HELVETICA, 10))) { Border = Rectangle.NO_BORDER });

                // Wrap the infoTable in a bordered container
                PdfPCell borderedContainer = new PdfPCell(infoTable)
                {
                    Colspan = 4,
                    Border = Rectangle.BOX,
                    Padding = 5f
                };

                PdfPTable outerTable = new PdfPTable(1);
                outerTable.WidthPercentage = 100;
                outerTable.AddCell(borderedContainer);
                outerTable.SpacingBefore = 10f;

                // Add the bordered info table to the document
                document.Add(outerTable);
                document.Close();
                var pdfBytes = stream.ToArray();

                return new FileContentResult(pdfBytes, PdfMimeType)
                {
                    FileDownloadName = DefaultFileName
                };
            }
        }

        private static string FormatColumnHeader(string propertyName)
        {
            // Add spaces before capital letters (excluding the first one)
            return System.Text.RegularExpressions.Regex.Replace(propertyName, "([a-z])([A-Z])", "$1 $2");
        }

        private class PdfPageEvents : PdfPageEventHelper
        {
            public override void OnEndPage(PdfWriter writer, Document document)
            {
                // Draw border on each page
                PdfContentByte content = writer.DirectContent;
                var pageSize = document.PageSize;
                content.Rectangle(30, 30, pageSize.Width - 60, pageSize.Height - 60);
                content.Stroke();

                // Add page number in bottom-right corner
                string pageText = $"Page No {writer.PageNumber}";
                var font = FontFactory.GetFont(FontFactory.HELVETICA, 10);
                var pageNumberPhrase = new Phrase(pageText, font);

                // Get dimensions for page number positioning
                float xPos = pageSize.Width - 50;
                float yPos = 20;
                ColumnText.ShowTextAligned(content, Element.ALIGN_RIGHT, pageNumberPhrase, xPos, yPos, 0);
            }
        }
    }
}
