using System;
using System.Globalization;
namespace WebAPI.Helpers.Common
{
    public class DateFormatHelper
    {
        /// <summary>
        /// Returns the current date and time formatted according to the given format string.
        /// </summary>
        /// <param name="format">The date-time format string (e.g., "DDMMYYYY HH:mm:ss", "YYYY", "MMDDYYYY HH:mm").</param>
        /// <returns>A string representation of the current date and time in the specified format.</returns>
        public static string GetCurrentDateTimeInFormat(string format)
        {
            if (string.IsNullOrEmpty(format))
                throw new ArgumentException("Format cannot be null or empty.", nameof(format));

            // Normalize format to standard .NET date-time formatting
            format = format
                .Replace("DD", "dd")
                .Replace("YYYY", "yyyy")
                .Replace("MM", "MM")
                .Replace("HH", "HH")
                .Replace("mm", "mm")
                .Replace("ss", "ss");

            try
            {
                return DateTime.Now.ToString(format, CultureInfo.InvariantCulture);
            }
            catch (FormatException ex)
            {
                throw new ArgumentException("Invalid date-time format.", ex);
            }
        }
    }
}
