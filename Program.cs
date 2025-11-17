using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Task2()
        {
            Console.WriteLine("תכתוב את קמות הצריכה של החשמל בקוטש ");
            int num = int.Parse(Console.ReadLine());
            double prais = double.Parse(Console.ReadLine());
            if (num <= 300)
                prais = 0.5;
            if (num <= 301 && num >= 600)
                prais = 0.7;
            if (num >= 600)
                prais = 1;
            

        }

        static void myFunc()
        {
            Console.WriteLine("enter every number you want ");
            int num = int.Parse(Console.ReadLine());
            if (num > 0)
            {       
                Console.WriteLine("the number is positive");
                if (num % 2 == 0)
                    Console.WriteLine("Even");
                else
                    Console.WriteLine("odd");
            }
            else if (num < 0)
                Console.WriteLine("the number is negative");
            else
                Console.WriteLine("the number is zero");
        }
        static void Main(string[] args)
        {
            Task2()


        }
    }
}
