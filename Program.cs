using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReverseANumber_GUEVARA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");
            string input = Console.ReadLine();

            Stack<char> s = new Stack<char>();

            foreach (char i in input)
            {
                s.Push(i);
            }

            Console.Write("Reversed: ");
            while (s.Count > 0)
            {
                Console.Write(s.Pop());
            }
            Console.Write("Reversed: ");
            while (s.Count > 0)
            {
                Console.Write(s.Pop());
            }
            Console.Write("Reversed: ");
            while (s.Count > 0)
            {
                Console.Write(s.Pop());
            }

        }
    }
}
