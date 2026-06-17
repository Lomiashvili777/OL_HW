using System;
using System.Collections.Generic;
using System.Text;

namespace OL_HW
{
    public static class TemperatureConverter
    {
        public static double CelsiusToFahrenheit(double C)
        {
            return (C * 9 / 5) + 32;
        }

        public static double FahrenheitToCelsius(double F)
        {
            return (F - 32) * 5 / 9;
        }
    }
}
