using System;
using System.Collections.Generic; // для RequestService

using System.IO; // для FileRequestRepository

namespace RequestSystem
{
    // Класс Request (модель данных)
    public class Request
    {
        public int Id { get; set; }
        public string Date { get; set; }
        public string Equipment { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }

        public override string ToString()
        {
            return $"ID: {Id}\nДата: {Date}\nОборудование: {Equipment}\nТип: {Type}\nОписание: {Description}\nСтатус: {Status}\n---\n";
        }
    }

    // Интерфейс (абстракция хранилища)
    public interface IRequestRepository
    {
        void Save(Request request);
    }

    // Класс (работа с файлами)
    public class FileRequestRepository : IRequestRepository
    {
        private string _filePath;

        public FileRequestRepository(string filePath)
        {
            _filePath = filePath;
        }

        public void Save(Request request)
        {
            File.AppendAllText(_filePath, request.ToString());
        }
    }

    // Класс (бизнес-логика)
    public class RequestService
    {
        private IRequestRepository _repository;
        private Dictionary<int, string> _equipmentTypes;
        private Dictionary<int, string> _requestTypes;

        public RequestService(IRequestRepository repository)
        {
            _repository = repository;

            // Инициализация типов оборудования
            _equipmentTypes = new Dictionary<int, string>
            {
                { 1, "Рабочий компьютер" },
                { 2, "Электронная доска" }
            };

            // Инициализация типов заявок
            _requestTypes = new Dictionary<int, string>
            {
                { 1, "Установка ПО" },
                { 2, "Устранение неисправностей" },
                { 3, "Замена оборудования" }
            };
        }

        public bool ValidateEquipmentChoice(int choice)
        {
            return _equipmentTypes.ContainsKey(choice);
        }

        public bool ValidateTypeChoice(int choice)
        {
            return _requestTypes.ContainsKey(choice);
        }

        public string GetEquipmentName(int choice)
        {
            return _equipmentTypes[choice];
        }

        public string GetRequestTypeName(int choice)
        {
            return _requestTypes[choice];
        }

        public Request CreateRequest(int equipmentChoice, int typeChoice, string description)
        {
            Request request = new Request
            {
                Id = DateTime.Now.Millisecond,
                Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                Equipment = GetEquipmentName(equipmentChoice),
                Type = GetRequestTypeName(typeChoice),
                Description = description,
                Status = "Новая"
            };

            _repository.Save(request);

            return request;
        }
    }

    // Класс (взаимодействие с пользователем)
    public class ConsoleUI
    {
        public int GetEquipmentChoice()
        {
            Console.WriteLine("Выберите оборудование:");
            Console.WriteLine("1. Рабочий компьютер");
            Console.WriteLine("2. Электронная доска");
            return int.Parse(Console.ReadLine());
        }

        public int GetTypeChoice()
        {
            Console.WriteLine("Выберите тип обращения:");
            Console.WriteLine("1. Установка ПО");
            Console.WriteLine("2. Устранение неисправностей");
            Console.WriteLine("3. Замена оборудования");
            return int.Parse(Console.ReadLine());
        }

        public string GetDescription()
        {
            Console.WriteLine("Введите описание проблемы:");
            return Console.ReadLine();
        }

        public void ShowError(string message)
        {
            Console.WriteLine($"Ошибка: {message}");
        }

        public void ShowSuccess(Request request)
        {
            Console.WriteLine($"\nЗаявка №{request.Id} успешно создана!");
            Console.WriteLine("Данные сохранены в файл requests.txt");
        }
    }


    // Точка входа
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Система учета заявок на ремонт ===");

            // Создание зависимостей
            IRequestRepository repository = new FileRequestRepository("requests.txt");
            RequestService service = new RequestService(repository);
            ConsoleUI ui = new ConsoleUI();

            // Получение данных от пользователя
            int equipmentChoice = ui.GetEquipmentChoice();
            int typeChoice = ui.GetTypeChoice();
            string description = ui.GetDescription();

            // Валидация и создание заявки
            if (!service.ValidateEquipmentChoice(equipmentChoice))
            {
                ui.ShowError("некорректный выбор оборудования");
                return;
            }

            if (!service.ValidateTypeChoice(typeChoice))
            {
                ui.ShowError("некорректный тип обращения");
                return;
            }

            if (string.IsNullOrEmpty(description))
            {
                ui.ShowError("описание не может быть пустым");
                return;
            }

            Request request = service.CreateRequest(equipmentChoice, typeChoice, description);
            ui.ShowSuccess(request);
        }
    }
}

