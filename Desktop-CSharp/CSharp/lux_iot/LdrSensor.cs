using System;
using System.Collections.Generic;
using System.Text;

namespace lux_iot
{
    public class LdrSensor
    {
        // The value of the fixed resistor in Ohms.
        public double FixedResistor { get; private set; }

        // The maximum steps of the ADC (4095 for ESP32).
        public int AdcResolution { get; private set; }

        // Constructor to set configuration with default values.
        public LdrSensor(double fixedResistor = 10000.0, int adcResolution = 4095)
        {
            // Save the fixed resistor value.
            FixedResistor = fixedResistor;
            // Save the ADC resolution value.
            AdcResolution = adcResolution;
        }

        // Calculate the real LDR resistance from ADC input.
        public double CalculateResistance(int adcValue)
        {
            // Avoid division by zero if ADC is 0.
            if (adcValue <= 0) return double.MaxValue;

            // Return 0 Ohm if ADC is at maximum value.
            if (adcValue >= AdcResolution) return 0.0;

            // Use the voltage divider formula to get resistance.
            double resistance =  FixedResistor * (((double)AdcResolution / adcValue) - 1.0);

            //cast the double to int and return the value
            return (int)resistance;
        }
    }
}
