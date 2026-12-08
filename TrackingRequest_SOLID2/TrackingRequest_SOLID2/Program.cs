using System;

// для FileRequestRepository
using System.IO;
using System.Collections.Generic; // + для RequestService

namespace RequestSystem
{
    // Базовый класс и подклассы (LSP)
    public abstract class Equipment
    {
        public int Id { get; protected set; }
        public string Name { get; protected set; }

        public Equipment(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public virtual string GetFullDescription()
        {
            return $"Оборудование: {Name} (ID: {Id})";
        }
    }

    public class Computer : Equipment
    {
        public string InventoryNumber { get; private set; }

        public Computer(int id, string inventoryNumber)
            : base(id, "Рабочий компьютер")
        {
            InventoryNumber = inventoryNumber;
        }

        public override string GetFullDescription()
        {
            return $"{base.GetFullDescription()}, Инв. номер: {InventoryNumber}";
        }
    }

    public class ElectronicBoard : Equipment
    {
        public string Model { get; private set; }

        public ElectronicBoard(int id, string model)
            : base(id, "Электронная доска")
        {
            Model = model;
        }

        public override string GetFullDescription()
        {
            return $"{base.GetFullDescription()}, Модель: {Model}";
        }
    }

    // разделенные интерфейсы (ISP)
    // Интерфейс только для чтения
    public interface IReadableRepository
    {
        Request GetById(int id);
        List<Request> GetAll();
    }

    // Интерфейс только для записи
    public interface IWritableRepository
    {
        void Save(Request request);
        void Update(Request request);
    }

    // Полный интерфейс (комбинация)
    public interface IRequestRepository : IReadableRepository, IWritableRepository
    {
    }

    // Реализация хранилища с соблюдением DIP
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

        public void Update(Request request)
        {
            // Упрощенная реализация
            File.AppendAllText(_filePath, $"[UPDATE] {request.ToString()}");
        }

        public Request GetById(int id)
        {
            // Упрощенная реализация
            return null;
        }

        public List<Request> GetAll()
        {
            // Упрощенная реализация
            return new List<Request>();
        }
    }

    // Класс (модель данных)
    public class Request
    {
        public int Id { get; set; }
        public string Date { get; set; }
        public Equipment Equipment { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }

        public override string ToString()
        {
            return $"ID: {Id}\nДата: {Date}\n{Equipment.GetFullDescription()}\nТип: {Type}\nОписание: {Description}\nСтатус: {Status}\n---\n";
        }
    }

    // класс (зависит от абстракций - DIP)
    public class RequestService
    {
        private IWritableRepository _writeRepository;
        private IReadableRepository _readRepository;
        private Dictionary<int, string> _requestTypes;

        public RequestService(IWritableRepository writeRepository, IReadableRepository readRepository)
        {
            _writeRepository = writeRepository;
            _readRepository = readRepository;

            _requestTypes = new Dictionary<int, string>
            {
                { 1, "Установка ПО" },
                { 2, "Устранение неисправностей" },
                { 3, "Замена оборудования" }
            };
        }

        public bool ValidateTypeChoice(int choice)
        {
            return _requestTypes.ContainsKey(choice);
        }

        public string GetRequestTypeName(int choice)
        {
            return _requestTypes[choice];
        }

        public Request CreateRequest(Equipment equipment, int typeChoice, string description)
        {
            Request request = new Request
            {
                Id = DateTime.Now.Millisecond,
                Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                Equipment = equipment,
                Type = GetRequestTypeName(typeChoice),
                Description = description,
                Status = "Новая"
            };

            _writeRepository.Save(request);

            return request;
        }

        public List<Request> GetAllRequests()
        {
            return _readRepository.GetAll();
        }
    }

    // Класс (взаимодействие с пользователем)
    public class ConsoleUI
    {
        public Equipment GetEquipment()
        {
            Console.WriteLine("Выберите оборудование:");
            Console.WriteLine("1. Рабочий компьютер");
            Console.WriteLine("2. Электронная доска");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                Console.WriteLine("Введите инвентарный номер:");
                string invNumber = Console.ReadLine();
                return new Computer(1, invNumber);
            }
            else if (choice == 2)
            {
                Console.WriteLine("Введите модель доски:");
                string model = Console.ReadLine();
                return new ElectronicBoard(2, model);
            }

            return null;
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

    // Класс (композиция через абстракции)
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Система учета заявок на ремонт ===");

            // Создание зависимостей через абстракции (DIP)
            IRequestRepository repository = new FileRequestRepository("requests.txt");
            RequestService service = new RequestService(repository, repository);
            ConsoleUI ui = new ConsoleUI();

            // Получение данных от пользователя
            Equipment equipment = ui.GetEquipment();
            int typeChoice = ui.GetTypeChoice();
            string description = ui.GetDescription();

            // Валидация
            if (equipment == null)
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

            // Создание заявки
            Request request = service.CreateRequest(equipment, typeChoice, description);
            ui.ShowSuccess(request);
        }
    }
}