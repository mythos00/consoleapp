using UniversityEventsConsole.Exceptions;
using UniversityEventsConsole.Logging;
using UniversityEventsConsole.Models;

namespace UniversityEventsConsole.Services;

public class EventService
{
    private readonly List<Event> _events = new();
    private readonly FileLogger _logger;
    private int _nextId = 1;

    public EventService(FileLogger logger) => _logger = logger;

    public Event AddEvent(string? name, DateTime eventDate, int maxParticipants)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidEventException("Tədbirin adı boş ola bilməz.");
            if (maxParticipants <= 0)
                throw new InvalidEventException("İştirakçı sayı 0-dan böyük olmalıdır.");
            if (eventDate.Date < DateTime.Today)
                throw new InvalidEventException("Tədbirin tarixi keçmiş tarix ola bilməz.");

            var newEvent = new Event
            {
                Id = _nextId++,
                Name = name.Trim(),
                EventDate = eventDate,
                MaxParticipants = maxParticipants
            };

            _events.Add(newEvent);
            _logger.Log("Add Event", "Success");
            return newEvent;
        }
        catch (InvalidEventException ex)
        {
            _logger.Log("Add Event", $"Error: {ex.Message}");
            throw;
        }
        finally
        {
            // Bu blok əməliyyat uğurlu və ya uğursuz bitəndə icra olunur.
        }
    }

    public List<Event> GetAllEvents()
    {
        _logger.Log("List Events", $"Success: {_events.Count} event(s)");
        return _events.ToList();
    }

    public Event GetEventById(int id)
    {
        try
        {
            var found = _events.FirstOrDefault(e => e.Id == id);
            if (found is null)
                throw new EventNotFoundException($"ID-si {id} olan tədbir tapılmadı.");

            _logger.Log("Find Event", "Success");
            return found;
        }
        catch (EventNotFoundException ex)
        {
            _logger.Log("Find Event", $"Error: {ex.Message}");
            throw;
        }
        finally
        {
            // Bu blok əməliyyat bitdikdə icra olunur.
        }
    }
}
