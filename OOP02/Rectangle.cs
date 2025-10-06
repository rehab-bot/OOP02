using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP02
{
    internal struct Rectangle
    {
        private double length;
        private double width;
        public double Length
        {
            get { return length; }
            set
            {
                if (value >= 0)
                    length = value;
                else
                    Console.WriteLine("not allowed");

            }
        }
        public double Width
        {
            get { return width; }
            set
            {
                if (value >= 0)
                    width = value;
                else
                    Console.WriteLine("not allowed");

            }
        }

        public double Area
        { get
            {
                return length * width;
            }
        }
        public void Displayinfo()
        {
            Console.WriteLine($"length: {length}, width: {width}, Area: {Area}");
        }
    }
}


