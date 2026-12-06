using System.Globalization;

namespace WarrantyTracker.Converters
{
    internal class WarrantyDateConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values is null || values.Length < 2 || values[1] is not string warrantyTypeName)
                return string.Empty;

            if (!int.TryParse(System.Convert.ToString(values[0], culture), NumberStyles.Integer, culture, out int warrantyAmount))
                return string.Empty;

            if (warrantyAmount <= 0)
                return "A garancia lejárt.";

            return $"A garancia még {warrantyAmount} {warrantyTypeName}ig érvényes.";
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
