using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace WebAPI.Helpers.Common
{
    public class HtmlTableHelperLinqBased
    {
        // Common styles for the table
        private static readonly string TableBorderColor = "#6c757d";
        private static readonly string HeaderBackgroundColor = "#0083C0";
        private static readonly string HeaderFontColor = "white";
        private static readonly string BodyBackgroundColor = "white";
        private static readonly string BodyFontColor = "black";
        private static readonly string FontFamily = "Lato, sans-serif";
        private static readonly string FontSize = "14px";

        /// <summary>
        /// Converts a dynamic list of objects to an HTML table with specified styles.
        /// </summary>
        /// <param name="data">The dynamic list of objects to convert.</param>
        /// <returns>An HTML string representing the table.</returns>
        private string FormatHeader(string header)
        {
            if (string.IsNullOrWhiteSpace(header))
                return header;

            // Insert spaces before capital letters and trim leading/trailing spaces
            return System.Text.RegularExpressions.Regex.Replace(header, "([a-z])([A-Z])", "$1 $2").Trim();
        }
        public string GenerateHtmlTable(IEnumerable<IDictionary<string, object>> data)
        {
            if (data == null || !data.Any())
                return "<p>No data available</p>";

            var sb = new StringBuilder();

            // Add reset styles for table
            sb.Append("<style>");
            sb.Append("table, th, td { border-collapse: collapse; }");
            sb.Append("</style>");

            // Extract headers from the first row
            var headers = data.First().Keys;

            // Build table with body background color, font family, and font size applied
            sb.Append($"<table style='border-collapse: collapse; width: 100%; font-family: {FontFamily}; font-size: {FontSize};'>");

            // Header
            sb.Append("<thead><tr>");
            foreach (var header in headers)
            {
                string formattedHeader = FormatHeader(header); // Format header for better readability
                sb.Append($"<th style='background-color: {HeaderBackgroundColor} !important; color: {HeaderFontColor}; border: 1px solid {TableBorderColor}; text-align: center; padding: 8px;'>{formattedHeader}</th>");
            }
            sb.Append("</tr></thead>");

            // Body
            sb.Append($"<tbody style='background-color: {BodyBackgroundColor}; color: {BodyFontColor};'>");
            foreach (var row in data)
            {
                sb.Append("<tr>");
                foreach (var cell in row.Values)
                {
                    sb.Append($"<td style='padding: 8px; border: 1px solid {TableBorderColor};'>{cell}</td>");
                }
                sb.Append("</tr>");
            }
            sb.Append("</tbody></table>");

            return sb.ToString();
        }


    }
}
