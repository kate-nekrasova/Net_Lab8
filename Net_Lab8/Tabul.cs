using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Net_Lab8
{
    public class Tabul
    {
        public List<Point> points = new List<Point>();

        public void Add(Point point)
        {
            points.Add(point);
        }

        // Метод для заповнення списку точок на проміжку [xn, xk] з кроком h
        public void GetList(double xn, double xk, double h, int terms = 50)
        {
            try
            {
                double x = xn;

                while (x <= xk)
                {
                    var sinSeries = new X(x);

                    double y_cikl = sinSeries.SinSeries_Cycle(terms);
                    double y_rec = sinSeries.SinSeries_Recursion_Start(terms);

                    var point = new Point(x, 0, y_cikl, y_rec); // y можна залишити як 0 або для додаткового значення
                    Add(point);

                    x += h;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка при обчисленні: " + ex.Message);
            }
        }
    }
}