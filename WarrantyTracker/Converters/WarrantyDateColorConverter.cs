using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace WarrantyTracker.Converters
{
    internal class WarrantyDateColorConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values is null || values.Length < 3)
                return Binding.DoNothing;

            if (!int.TryParse(System.Convert.ToString(values[0], culture), NumberStyles.Integer, culture, out int warrantyAmountInt))
                return Binding.DoNothing;

            if (!int.TryParse(System.Convert.ToString(values[1], culture), NumberStyles.Integer, culture, out int warrantyTypeInDaysInt))
                return Binding.DoNothing;

            if (!DateTime.TryParse(System.Convert.ToString(values[2], culture), culture, DateTimeStyles.None, out DateTime dateOfPurchaseDateTime))
                return Binding.DoNothing;

            DateTime expireDate = dateOfPurchaseDateTime.AddDays(warrantyTypeInDaysInt * warrantyAmountInt);

            int remainingWarranty = (expireDate - DateTime.Now).Days;

            if (remainingWarranty <= 0)
                return Color.FromArgb("#E00606");

            if (remainingWarranty <= 30)
                return Color.FromArgb("#F24800");

            return Color.FromArgb("#008B05");
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
