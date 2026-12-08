using System;
using System.IO;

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

    // Целевой интерфейс
    public interface ISaver
    {
        void Save(Request request);
    }

    // Существующий класс (сохранение в файл)
    public class FileSaver : ISaver
    {
        public void Save(Request request)
        {
            string text = $"ID: {request.Id}\nДата: {request.Date}\nОборудование: {request.Equipment}\nТип: {request.Type}\nОписание: {request.Description}\nСтатус: {request.Status}\n---\n";
            File.AppendAllText("requests.txt", text);
        }
    }

    // Адаптируемый класс (Adaptee)
    // Внешняя система ВУЗа, которую мы не можем менять
    public class LegacyTicketSystem
    {
        // Метод принимает XML-строку — несовместимо с нашим Request
        public void SendXmlTicket(string xmlData)
        {
            Console.WriteLine($"[Внешняя система] Отправлена заявка:\n{xmlData}");
        }
    }

    // Адаптер (Adapter)
    // Делает несовместимый LegacyTicketSystem совместимым с ISaver
    public class LegacySystemAdapter : ISaver
    {
        private LegacyTicketSystem _legacySystem;

        public LegacySystemAdapter(LegacyTicketSystem legacySystem)
        {
            _legacySystem = legacySystem;
        }

        public void Save(Request request)
        {
            // Преобразуем наш Request в XML, который требует внешняя система
            string xml = $"<ticket>" +
                         $"<id>{request.Id}</id>" +
                         $"<date>{request.Date}</date>" +
                         $"<equipment>{request.Equipment}</equipment>" +
                         $"<type>{request.Type}</type>" +
                         $"<description>{request.Description}</description>" +
                         $"<status>{request.Status}</status>" +
                         $"</ticket>";

            // Вызываем несовместимый метод внешней системы
            _legacySystem.SendXmlTicket(xml);
        }
    }

    // Клиент
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Система учета заявок на ремонт ===");

            // Ввод данных (без изменений)
            Console.WriteLine("Выберите оборудование:\n1. Компьютер\n2. Электронная доска");
            int equipmentChoice = int.Parse(Console.ReadLine());

            Console.WriteLine("Выберите тип обращения:\n1. Установка ПО\n2. Устранение неисправностей\n3. Замена оборудования");
            int typeChoice = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите описание проблемы:");
            string description = Console.ReadLine();

            string equipmentName = equipmentChoice == 1 ? "Рабочий компьютер" : "Электронная доска";
            string typeName = typeChoice == 1 ? "Установка ПО" : (typeChoice == 2 ? "Устранение неисправностей" : "Замена оборудования");

            Request request = new Request
            {
                Id = new Random().Next(1000, 9999),
                Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                Equipment = equipmentName,
                Type = typeName,
                Description = description,
                Status = "Новая"
            };

            // Главное место использования адаптера
            // Можем сохранить в файл:
            ISaver saver = new FileSaver();
            saver.Save(request);

            // А можем через Адаптер отправить во внешнюю систему:
            ISaver adapter = new LegacySystemAdapter(new LegacyTicketSystem());
            adapter.Save(request);

            Console.WriteLine($"\nЗаявка №{request.Id} успешно создана!");
        }
    }
}