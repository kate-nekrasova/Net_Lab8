using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Net_Lab8
{
    public class Point
    {
        private double x, y, y_cikl, y_rek;

        // Конструктор
        public Point(double x, double y, double y_cikl, double y_rek)
        {
            this.x = x;
            this.y = y;
            this.y_cikl = y_cikl;
            this.y_rek = y_rek;
        }

        // Властивості
        public double X
        {
            get { return x; }
            set { x = value; }
        }

        public double Y
        {
            get { return y; }
            set { y = value; }
        }

        public double Y_cikl
        {
            get { return y_cikl; }
            set { y_cikl = value; }
        }

        public double Y_rek
        {
            get { return y_rek; }
            set { y_rek = value; }
        }
    }
}

