using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mobilprog_zhgyak1
{
    //számhoz:
    public class GradeToProgressConverter : IValueConverter
    {
        //value = a hallgató átlaga
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return ((double)value) / 5; // pl. 5 -> 1.0, 2.5 -> 0.5
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
    //színhez:
    public class GradeToColorConverter : IValueConverter
    {
        //value = a hallgató átlaga
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            double grade = (double)value;
            if (grade >= 4)
            {
                return Colors.Green;
            }
            else if (grade <= 1)
            {
                return Colors.Red;
            }
            else
            {
                return Colors.Yellow;
            }
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}
