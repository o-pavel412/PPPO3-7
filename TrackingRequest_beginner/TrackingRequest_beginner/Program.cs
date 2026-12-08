using System;
using System.IO;

namespace RequestSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Система учета заявок на ремонт ===");

            // Запрос данных у пользователя
            Console.WriteLine("Выберите оборудование:");
            Console.WriteLine("1. Рабочий компьютер");
            Console.WriteLine("2. Электронная доска");
            int equipmentChoice = int.Parse(Console.ReadLine());

            Console.WriteLine("Выберите тип обращения:");
            Console.WriteLine("1. Установка ПО");
            Console.WriteLine("2. Устранение неисправностей");
            Console.WriteLine("3. Замена оборудования");
            int typeChoice = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите описание проблемы:");
            string description = Console.ReadLine();

            // Валидация
            if (equipmentChoice < 1 || equipmentChoice > 2)
            {
                Console.WriteLine("Ошибка: некорректный выбор оборудования");
                return;
            }

            if (typeChoice < 1 || typeChoice > 3)
            {
                Console.WriteLine("Ошибка: некорректный тип обращения");
                return;
            }

            if (string.IsNullOrEmpty(description))
            {
                Console.WriteLine("Ошибка: описание не может быть пустым");
                return;
            }

            // Преобразование выбора в строки
            string equipmentName = "";
            if (equipmentChoice == 1) equipmentName = "Рабочий компьютер";
            else if (equipmentChoice == 2) equipmentName = "Электронная доска";

            string typeName = "";
            if (typeChoice == 1) typeName = "Установка ПО";
            else if (typeChoice == 2) typeName = "Устранение неисправностей";
            else if (typeChoice == 3) typeName = "Замена оборудования";

            // Создание заявки
            int requestId = DateTime.Now.Millisecond;
            string requestDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string requestText = $"ID: {requestId}\nДата: {requestDate}\nОборудование: {equipmentName}\nТип: {typeName}\nОписание: {description}\nСтатус: Новая\n---\n";

            // Сохранение в файл
            File.AppendAllText("requests.txt", requestText);

            // Вывод результата
            Console.WriteLine($"\nЗаявка №{requestId} успешно создана!");
            Console.WriteLine("Данные сохранены в файл requests.txt");
        }
    }
}