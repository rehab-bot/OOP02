namespace OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region EX01
            //     Person p1 = new Person(4);
            //     p1.Add(0, "Ahmed", 22);
            //     p1.Add(1, "Rehab", 21);
            //     p1.Add(2, "Shazli", 18);
            //     p1.Add(3, "Ayman", 11);
            //for(int i = 0;i < p1.Size; i++)
            //     {
            //         Console.WriteLine(p1[i]);
            //     } 
            #endregion
            #region EX02
            //int x1, y1, x2, y2;

            //bool Isparsed;
            //do
            //{
            //    Console.WriteLine("Enter x1: ");
            //    Isparsed = int.TryParse(Console.ReadLine(), out  x1);

            //}while (!Isparsed);

            //do
            //{
            //    Console.WriteLine("Enter y1: ");
            //    Isparsed = int.TryParse(Console.ReadLine(), out  y1);

            //} while (!Isparsed);
            //do
            //{
            //    Console.WriteLine("Enter x2: ");
            //    Isparsed = int.TryParse(Console.ReadLine(), out x2);

            //} while (!Isparsed);
            //do
            //{
            //    Console.WriteLine("Enter y2: ");
            //    Isparsed = int.TryParse(Console.ReadLine(), out  y2);

            //} while (!Isparsed);
            //Point p1 = new Point(x1, y1);
            //Point p2 = new Point(x2, y2);

            //Console.WriteLine(Point.calculateDistance(p1, p2)); 
            #endregion
            #region EX03
            //Person2 person = new Person2(3);

            //for (int i = 0; i < person.Size; i++)
            //{
            //    Console.WriteLine("Enter Name: ");
            //    string name = Console.ReadLine();

            //    Console.WriteLine("Enter Age: ");
            //    int age = int.Parse(Console.ReadLine());
            //    person.Add(i, name, age);
            //}

            //for (int i = 0; i < person.Size; i++)
            //{
            //    Console.WriteLine(person[i]);
            //} 
            #endregion
            Rectangle r1 = new Rectangle();
            r1.Length = 6;
            r1.Width = 4;
         
           r1.Displayinfo();



        }
    }
}