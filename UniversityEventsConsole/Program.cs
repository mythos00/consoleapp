using System.Globalization;
using UniversityEventsConsole.Exceptions;
using UniversityEventsConsole.Logging;
using UniversityEventsConsole.Services;

var logger = new FileLogger();
var eventService = new EventService(logger);

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== Universitet Tədbirlərinin İdarə Edilməsi ===");

while (true)
{
    Console.WriteLine("\n1. Yeni tədbir əlavə et");
    Console.WriteLine("2. Bütün tədbirləri göstər");
    Console.WriteLine("3. ID-yə görə tədbir tap");
    Console.WriteLine("0. Çıxış");
    Console.Write("Seçiminiz: ");

    string? choice = Console.ReadLine();
    if (choice == "0")
    {
        logger.Log("Exit", "Success");
        Console.WriteLine("Proqram bağlandı.");
        break;
    }

    try
    {
        switch (choice)
        {
            case "1":
                AddEvent();
                break;
            case "2":
                ListEvents();
                break;
            case "3":
                FindEvent();
                break;
            default:
                Console.WriteLine("Yanlış seçim. Yenidən cəhd edin.");
                logger.Log("Menu", "Error: Invalid menu choice");
                break;
        }
    }
    catch (InvalidEventException ex)
    {
        Console.WriteLine($"Xəta: {ex.Message}");
    }
    catch (EventNotFoundException ex)
    {
        Console.WriteLine($"Xəta: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Gözlənilməz xəta baş verdi. Proqram davam edir.");
        logger.Log("Unhandled Error", $"{ex.GetType().Name}: {ex.Message}");
    }
    finally
    {
        Console.WriteLine("Əməliyyat tamamlandı.");
    }
}

void AddEvent()
{
    Console.Write("Tədbirin adı: ");
    string? name = Console.ReadLine();

    Console.Write("Tarix (yyyy-MM-dd): ");
    string? dateInput = Console.ReadLine();
    if (!DateTime.TryParseExact(dateInput, "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out DateTime eventDate))
    {
        logger.Log("Add Event", "Error: Invalid date format");
        throw new InvalidEventException("Tarix yyyy-MM-dd formatında daxil edilməlidir.");
    }

    Console.Write("Maksimum iştirakçı sayı: ");
    string? participantsInput = Console.ReadLine();
    if (!int.TryParse(participantsInput, out int maxParticipants))
    {
        logger.Log("Add Event", "Error: Participant count is not numeric");
        throw new InvalidEventException("İştirakçı sayı rəqəm olmalıdır.");
    }

    var created = eventService.AddEvent(name, eventDate, maxParticipants);
    Console.WriteLine($"Tədbir əlavə edildi. ID: {created.Id}");
}

void ListEvents()
{
    var events = eventService.GetAllEvents();
    if (events.Count == 0)
    {
        Console.WriteLine("Hələ tədbir əlavə edilməyib.");
        return;
    }

    foreach (var item in events)
    {
        Console.WriteLine($"ID: {item.Id} | Ad: {item.Name} | Tarix: {item.EventDate:yyyy-MM-dd} | Maksimum iştirakçı: {item.MaxParticipants}");
    }
}

void FindEvent()
{
    Console.Write("Tədbirin ID-si: ");
    string? idInput = Console.ReadLine();

    if (!int.TryParse(idInput, out int id))
    {
        logger.Log("Find Event", "Error: ID is not numeric");
        throw new FormatException("ID rəqəm olmalıdır.");
    }

    var found = eventService.GetEventById(id);
    Console.WriteLine($"ID: {found.Id}\nAd: {found.Name}\nTarix: {found.EventDate:yyyy-MM-dd}\nMaksimum iştirakçı: {found.MaxParticipants}");
}
