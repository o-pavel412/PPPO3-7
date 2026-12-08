using System;

using System.Collections.Generic;
using System.IO;

namespace RequestSystem
{
    // Продукт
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

    // Интерфейс строителя
    public interface IRequestBuilder
    {
        IRequestBuilder SetEquipment(Equipment equipment);
        IRequestBuilder SetRequestType(string type);
        IRequestBuilder SetDescription(string description);
        Request Build();
    }

    // Конкретный строитель 
    public class RequestBuilder : IRequestBuilder
    {
        private Request _request;

        public RequestBuilder()
        {
            _request = new Request
            {
                Id = GenerateUniqueId(),
                Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                Status = "Новая"
            };
        }

        public IRequestBuilder SetEquipment(Equipment equipment)
        {
            _request.Equipment = equipment;
            return this;
        }

        public IRequestBuilder SetRequestType(string type)
        {
            _request.Type = type;
            return this;
        }

        public IRequestBuilder SetDescription(string description)
        {
            _request.Description = description;
            return this;
        }

        public Request Build()
        {
            if (_request.Equipment == null)
                throw new InvalidOperationException("Оборудование должно быть указано.");

            return _request;
        }

        private int GenerateUniqueId()
        {
            return new Random().Next(1000, 9999);
        }
    }

    // Директор
    public class RequestDirector
    {
        private IRequestBuilder _builder;

        public RequestDirector(IRequestBuilder builder)
        {
            _builder = builder;
        }

        public Request ConstructStandardRequest(Equipment equipment, string type, string description)
        {
            return _builder
                .SetEquipment(equipment)
                .SetRequestType(type)
                .SetDescription(description)
                .Build();
        }
    }

    // Существующие компоненты (LSP, ISP, DIP)
    public abstract class Equipment
    {
        public int Id { get; protected set; }
        public string Name { get; protected set; }
        public Equipment(int id, string name) { Id = id; Name = name; }
        public virtual string GetFullDescription() => $"Оборудование: {Name} (ID: {Id})";
    }

    public class Computer : Equipment
    {
        public string InventoryNumber { get; private set; }
        public Computer(int id, string inventoryNumber) : base(id, "Рабочий компьютер") { InventoryNumber = inventoryNumber; }
        public override string GetFullDescription() => $"{base.GetFullDescription()}, Инв. номер: {InventoryNumber}";
    }

    public class ElectronicBoard : Equipment
    {
        public string Model { get; private set; }
        public ElectronicBoard(int id, string model) : base(id, "Электронная доска") { Model = model; }
        public override string GetFullDescription() => $"{base.GetFullDescription()}, Модель: {Model}";
    }

    public interface IWritableRepository { void Save(Request request); }
    public interface IReadableRepository { Request GetById(int id); List<Request> GetAll(); }
    public interface IRequestRepository : IReadableRepository, IWritableRepository { }

    public class FileRequestRepository : IRequestRepository
    {
        private string _filePath;
        public FileRequestRepository(string filePath) { _filePath = filePath; }
        public void Save(Request request) => File.AppendAllText(_filePath, request.ToString());
        public void Update(Request request) => File.AppendAllText(_filePath, $"[UPDATE] {request.ToString()}");
        public Request GetById(int id) => null;
        public List<Request> GetAll() => new List<Request>();
    }

    // Клиент
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Система учета заявок на ремонт (с паттерном Builder) ===");

            // Инициализация зависимостей (DIP)
            IRequestRepository repository = new FileRequestRepository("requests.txt");

            // Выбор оборудования
            Console.WriteLine("\nВыберите оборудование:");
            Console.WriteLine("1. Рабочий компьютер");
            Console.WriteLine("2. Электронная доска");
            int equipmentChoice = int.Parse(Console.ReadLine());

            Equipment equipment = null;
            if (equipmentChoice == 1)
            {
                Console.WriteLine("Введите инвентарный номер:");
                string invNumber = Console.ReadLine();
                equipment = new Computer(1, invNumber);
            }
            else if (equipmentChoice == 2)
            {
                Console.WriteLine("Введите модель доски:");
                string model = Console.ReadLine();
                equipment = new ElectronicBoard(2, model);
            }

            if (equipment == null)
            {
                Console.WriteLine("Ошибка: некорректный выбор оборудования");
                return;
            }

            // Выбор типа обращения
            Console.WriteLine("\nВыберите тип обращения:");
            Console.WriteLine("1. Установка ПО");
            Console.WriteLine("2. Устранение неисправностей");
            Console.WriteLine("3. Замена оборудования");
            int typeChoice = int.Parse(Console.ReadLine());

            Dictionary<int, string> requestTypes = new Dictionary<int, string>
            {
                { 1, "Установка ПО" },
                { 2, "Устранение неисправностей" },
                { 3, "Замена оборудования" }
            };

            if (!requestTypes.ContainsKey(typeChoice))
            {
                Console.WriteLine("Ошибка: некорректный тип обращения");
                return;
            }

            string type = requestTypes[typeChoice];

            // Ввод описания
            Console.WriteLine("\nВведите описание проблемы:");
            string description = Console.ReadLine();

            if (string.IsNullOrEmpty(description))
            {
                Console.WriteLine("Ошибка: описание не может быть пустым");
                return;
            }

            // Использование паттерна Строитель
            IRequestBuilder builder = new RequestBuilder();
            RequestDirector director = new RequestDirector(builder);
            Request newRequest = director.ConstructStandardRequest(equipment, type, description);

            // Сохранение через абстракцию
            repository.Save(newRequest);

            Console.WriteLine($"\nЗаявка №{newRequest.Id} успешно создана и сохранена!");
        }
    }
}