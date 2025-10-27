using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14
{
    class Program
    {
        static void Main()
        {
            
            var book = new Book("Война и мир");
            book.Pages = 1200;
            book.Info();

            
            book.Title = "";

            
            book.Title = "Краткая история";
            book.Pages = 1;
            book.Info();

            Console.ReadLine();
        }
    }
}
