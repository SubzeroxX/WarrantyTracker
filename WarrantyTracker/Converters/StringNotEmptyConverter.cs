using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace WarrantyTracker.Converters
{
    internal class StringNotEmptyConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            bool hasText = value is string s && !string.IsNullOrEmpty(s.Trim());
            if (parameter is string param && param.Equals("Invert", StringComparison.OrdinalIgnoreCase))
            {
                return !hasText;
            }
            return hasText;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
