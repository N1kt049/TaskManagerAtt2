using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class InputManager
    {
        public string GetInput()
        {
            Console.WriteLine("Ввод: ");
            string str = Console.ReadLine();
            if (str == "")
            {
                Console.WriteLine("Ошибка ввода");
                return GetInput();
            }
            else
            {
                return str;
            }
        }
        public char GetCharInput()
        {
            Console.WriteLine("Введите номер: ");
            char input = Console.ReadKey().KeyChar;
            if (input == null)
            {
                Console.WriteLine();
                Console.WriteLine("Вы ввели некоректный номер");
                return GetCharInput();
            }
            else
            {
                return input;
            }
        }


    }
}
