using System;
using System.Collections.Generic;

namespace RequestSystem
{
    // Модель данных
    public class Request
    {
        public int Id { get; set; }
        public string Date { get; set; }
        public string Equipment { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
    }

    // Интерфейс стратегии (общий контракт для всех алгоритмов обработки)
    public interface IRequestProcessingStrategy
    {
        void Process(Request request);
    }

    // Конкретная стратегия: Установка ПО
    public class SoftwareInstallStrategy : IRequestProcessingStrategy
    {
        public void Process(Request request)
        {
            Console.WriteLine($"\n[Стратегия: Установка ПО]");
            Console.WriteLine($"Заявка №{request.Id}: {request.Description}");
            Console.WriteLine("-> Проверка наличия лицензий на ПО...");
            Console.WriteLine("-> Загрузка установочных файлов с корпоративного сервера...");
            Console.WriteLine("-> Задача назначена специалисту по лицензированию.");
            request.Status = "В работе";
        }
    }

    // Конкретная стратегия: Устранение неисправностей
    public class TroubleshootingStrategy : IRequestProcessingStrategy
    {
        public void Process(Request request)
        {
            Console.WriteLine($"\n[Стратегия: Устранение неисправностей]");
            Console.WriteLine($"Заявка №{request.Id}: {request.Description}");
            Console.WriteLine("-> Диагностика оборудования удаленно...");
            Console.WriteLine("-> Создание задачи в очереди к ближайшему свободному мастеру...");
            Console.WriteLine("-> Мастер выедет в аудиторию в течение 2 часов.");
            request.Status = "В работе";
        }
    }

    // Конкретная стратегия: Замена оборудования
    public class HardwareReplacementStrategy : IRequestProcessingStrategy
    {
        public void Process(Request request)
        {
            Console.WriteLine($"\n[Стратегия: Замена оборудования]");
            Console.WriteLine($"Заявка №{request.Id}: {request.Description}");
            Console.WriteLine("-> Проверка наличия детали на складе...");
            Console.WriteLine("-> Резервирование оборудования со склада...");
            Console.WriteLine("-> Задача назначена техническому специалисту для замены.");
            request.Status = "В работе";
        }
    }

    // Клиентский код
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Система учета заявок на ремонт ===\n");

            // Выбор типа обращения
            Console.WriteLine("Выберите тип обращения:");
            Console.WriteLine("1. Установка ПО");
            Console.WriteLine("2. Устранение неисправностей");
            Console.WriteLine("3. Замена оборудования");
            int typeChoice = int.Parse(Console.ReadLine());

            // Ввод описания
            Console.WriteLine("Введите описание проблемы:");
            string description = Console.ReadLine();

            // Преобразование типа в строку
            string typeName = typeChoice == 1 ? "Установка ПО"
                            : (typeChoice == 2 ? "Устранение неисправностей"
                            : "Замена оборудования");

            // Создание объекта заявки
            Request request = new Request
            {
                Id = new Random().Next(1000, 9999),
                Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                Equipment = "Рабочий компьютер",
                Type = typeName,
                Description = description,
                Status = "Новая"
            };

            // Выбор нужной стратегии в зависимости от типа заявки
            IRequestProcessingStrategy strategy;
            if (typeChoice == 1)
                strategy = new SoftwareInstallStrategy();
            else if (typeChoice == 2)
                strategy = new TroubleshootingStrategy();
            else
                strategy = new HardwareReplacementStrategy();

            // Вызов единого метода Process — логика зависит от конкретной стратегии
            strategy.Process(request);

            Console.WriteLine($"\nЗаявка №{request.Id} обработана. Статус: {request.Status}");
        }
    }
}