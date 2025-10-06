using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP02
{
    internal struct Point
    {
        public int X;
        public int Y;
        public Point(int x ,int y)
        {
            this.X = x;
            this.Y = y;

        }
        public static double calculateDistance(Point p1, Point p2)
        {  
            return (int)Math.Sqrt(Math.Pow((p2.X - p1.X), 2) + Math.Pow((p2.Y - p1.Y), 2));
        }
    }
}
