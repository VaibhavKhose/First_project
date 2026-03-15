using System.Security.Cryptography.X509Certificates;

namespace First_Project
{
    internal class Program
    {
        void add()
        {
            int a, b, c;
            Console.WriteLine("Enter First Number");
             a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Second Number");
            b = Convert.ToInt32(Console.ReadLine());

            c = a + b;
            Console.WriteLine("The Sum of " + a + " and " + b + " is: " + c);
        }

        void sub()
        {
            int a, b, c;
            Console.WriteLine("Enter First Number");
            b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Second Number");
            a = Convert.ToInt32(Console.ReadLine());

            c = b-a;
            Console.WriteLine("The Sum of " + a + " and " + b + " is: " + c);
        }
        static void Main(string[] args)
        {
            Program p = new Program();
        //    p.add();
            p.sub();
        }
         
           
        }
    }
