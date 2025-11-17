using System;
using System.ComponentModel;

namespace Net_Lab8
{
    [DisplayName("Sin(x) Series Calculator")]
    [Description("Компонент для обчислення суми ряду")]
    [DefaultProperty("X")]
    public class X : Component
    {
        private double x;

        [Description("Вхідне значення 'x' для розрахунку ряду")]
        [Category("Parameters")]
        [DefaultValue(0.0)]
        public double XValue
        {
            get { return x; }
        }

        public X(double xx)
        {
            x = xx;
        }
        public X()
        {
            x = 0;
        }
        public double SinSeries_Cycle(int terms = 50)
        {
            double sum = 0;
            for (int n = 1; n <= terms; n++)
            {
                double term = Math.Sin(n * x) / n;
                if (n % 2 == 0) term *= -1;
                sum += term;
            }
            return 2 * sum;
        }
        
        public double SinSeries_Recursion(int n, int terms = 50)
        {
            if (n > terms) return 0;
            double term = Math.Sin(n * x) / n;
            if (n % 2 == 0) term *= -1;
            return term + SinSeries_Recursion(n + 1, terms);
        }

        public double SinSeries_Recursion_Start(int terms = 50)
        {
            return 2 * SinSeries_Recursion(1, terms);
        }
    }
}
