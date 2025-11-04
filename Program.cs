using System.Transactions;
using MSBuild;

namespace BuildTutorial
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string good = "not";
            bool guy = true;
            while (guy is true)
            {

                int num;
                Console.WriteLine("Enter a number to check if it is a prime number ");
                int number = int.Parse(Console.ReadLine()!);
                Primenumber zim = new();
                if (zim.IsPrime(number))
                {
                    Console.WriteLine(number + " "+ " is a prime number");
                   // Console.WriteLine("Enter 0 to Exit");
                }
                else
                {
                    Console.WriteLine(number+ " " + "is not a prime number");
                    Console.WriteLine("Enter 1 to see its factors");
                }
                num = int.Parse(Console.ReadLine()!);
                
                if (num == 1)
                {

                    Console.WriteLine(number + " = " + zim.PrimeFactors(number));
                }
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("Enter 2 to continue \n Enter 3 to close");
                int luop = int.Parse(Console.ReadLine()!);
                Console.WriteLine();
                Console.WriteLine();
                if (luop == 2)
                {
                    guy = true;
                }
                else
                { 
                guy = false;
                
                }
            }
        }
        
    }
}
