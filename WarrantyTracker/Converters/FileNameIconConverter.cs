using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace WarrantyTracker.Converters
{
    internal class FileNameIconConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not string s || string.IsNullOrWhiteSpace(s.Trim()))
                return "";

            return s.Trim().EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)
                ? "file.png"
                : "image.png";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
