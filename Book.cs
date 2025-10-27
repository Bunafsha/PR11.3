using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14
{

    class Book
    {

        private string title;


        public int Pages { get; set; } = 1;


        public string Title
        {
            get => title;
            set
            {

                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Название не может быть пустым!");
                    return;
                }
                title = value;
            }
        }


        public bool IsLong => Pages > 300;


        public Book(string title)
        {
            Title = title;
        }


        public void Info()
        {
            Console.WriteLine($"Книга: {Title}, " +
                             $"страниц: {Pages}, " +
                             $"длинная: {(IsLong ? "да" : "нет")}");
        }
    }
}