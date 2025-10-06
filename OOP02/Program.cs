namespace OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person p1 = new Person(4);
            p1.Add(0, "Ahmed", 22);
            p1.Add(1, "Rehab", 21);
            p1.Add(2, "Shazli", 18);
            p1.Add(3, "Ayman", 11);
       for(int i = 0;i < p1.Size; i++)
            {
                Console.WriteLine(p1[i]);
            }

        }
    }
}
