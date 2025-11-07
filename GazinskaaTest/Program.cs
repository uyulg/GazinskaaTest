using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryLib;

namespace GazinskaaTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // создаём объект библиотеки, чтобы обращаться к её методам

            LibraryFunctions library = new LibraryFunctions();

            Console.WriteLine("Название библиотеки: " + library.GetLibraryName());
            Console.WriteLine("ФИО главного библиотекаря: " + library.GetChiefLibrarian());

            Console.WriteLine("\nПопробуем изменить главного библиотекаря на Петрова П.С.");
            library.SetChiefLibrarian("Петров П.С.");

            // пробуем изменить на несуществующего сотрудника (ошибка)
            Console.WriteLine("\nПопробуем изменить главного библиотекаря на Смирнова С.С.");
            library.SetChiefLibrarian("Смирнов С.С.");

            // генерация кода книги
            Console.WriteLine("\nГенерация кода книги:");
            string code = library.GenerateBookCode("HIS", new Random().Next(100, 999));
            Console.WriteLine("Сгенерированный код: " + code);


            // выводим список всех сотрудников
            Console.WriteLine("\nТекущий список сотрудников:");
            foreach (string person in library.GetStaff())
            {
                Console.WriteLine("- " + person);
            }

            // добавляем нового сотрудника
            Console.WriteLine("\nДобавляем нового сотрудника: Смирнов С.С.");
            library.AddStaff("Смирнов С.С.");

            Console.ReadKey();
        }
    }
}

