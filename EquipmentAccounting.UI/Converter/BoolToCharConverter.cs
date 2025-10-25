using Avalonia.Data.Converters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentAccounting.UI.Converter
{
    public class BoolToCharConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // Если true — показываем пароль, значит не маскируем символом (null char)
            if (value is bool isVisible && isVisible)
                return '\0'; // '\0' — значит без маскировки

            // Если false — маскируем символом '●'
            return '●';
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
