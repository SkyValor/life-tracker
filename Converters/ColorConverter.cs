namespace LifeTracker.Converters;

using System;
using System.Globalization;
using Windows.UI;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;

public partial class ColorConverter : IValueConverter
{
    public object? Convert(object value, Type targetType, object? parameter, string? language)
    {
        
        // This converts the color as a string to an object of type SolidColorBrush.
        if (value is string colorString)
        {
            Console.WriteLine($"Converting string {value}...");
            if (colorString.StartsWith('#'))
            {
                // Treat the string as a hexadecimal color descriptor
                colorString = colorString.TrimStart('#');
                byte a = 255;
                byte r = byte.Parse(colorString.Substring(0, 2), NumberStyles.HexNumber);
                byte g = byte.Parse(colorString.Substring(2, 2), NumberStyles.HexNumber);
                byte b = byte.Parse(colorString.Substring(4, 2), NumberStyles.HexNumber);

                if (colorString.Length == 8)
                    a = byte.Parse(colorString.Substring(6, 2), NumberStyles.HexNumber);

                return new SolidColorBrush(Color.FromArgb(a, r, g, b));
            }
            if (colorString.Contains(','))
            {
                // Treat the string as a comma-separated RGB descriptor
                var tokens = colorString.Split(',');
                byte a = 255;
                byte r = byte.Parse(tokens[0]);
                byte g = byte.Parse(tokens[1]);
                byte b = byte.Parse(tokens[2]);
                
                if (tokens.Length == 4)
                    a = byte.Parse(tokens[3]);
                
                return new SolidColorBrush(Color.FromArgb(a, r, g, b));
            }
        }
        
        if (value is Color color)
            return new SolidColorBrush(color);

        return value.ToString();
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language) => throw new NotImplementedException();
}
