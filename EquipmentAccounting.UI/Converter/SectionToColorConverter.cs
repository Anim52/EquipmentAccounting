using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentAccounting.UI.Converter
{
    public class SectionToColorConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not string currentSection || parameter is not string buttonSection)
                return Brushes.White;

            return currentSection == buttonSection
                ? new SolidColorBrush(Color.Parse("#CCE5FF")) // Активная кнопка — светло-синий
                : new SolidColorBrush(Colors.White);          // Неактивная — белая
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
