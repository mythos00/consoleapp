# University Events Console App — Laboratoriya işi № 11

C# Console App: tədbir əlavə etmək, siyahılamaq və ID-yə görə tapmaq. Custom exceptions, try-catch-finally və `events-log.txt` logging istifadə olunur.

## İşə salmaq

Visual Studio Developer PowerShell və ya terminalda layihə qovluğunda:

```powershell
dotnet restore
dotnet run
```

## Menyu
- 1: Yeni tədbir əlavə et
- 2: Bütün tədbirləri göstər
- 3: ID-yə görə tədbir tap
- 0: Çıxış

Tarix formatı: `yyyy-MM-dd` (məsələn `2026-12-20`). Log faylı proqramın işlədiyi çıxış qovluğunda yaradılır.

## Debugging üçün
Visual Studio-da `Services/EventService.cs` faylında `if (maxParticipants <= 0)` sətrinə breakpoint qoy. `AddEvent` metodunu F11 (Step Into) ilə daxil ol, F10 (Step Over) ilə addımla. Watch-a `name`, `eventDate`, `maxParticipants` əlavə et; Locals və Call Stack pəncərələrinə bax. Ən azı 3 screenshot öz Visual Studio mühitində çəkilməlidir.

## Test nümunələri
1. Düzgün tədbir: ad `Hackathon`, tarix gələcək tarix, iştirakçı `50` — əlavə olunmalıdır.
2. Boş ad — `InvalidEventException` mesajı.
3. İştirakçı `-5` — `InvalidEventException` mesajı.
4. Mövcud olmayan ID — `EventNotFoundException` mesajı.
5. ID yerinə `abc` — `FormatException` idarə olunur, proqram menyuya qayıdır.
6. Keçmiş tarix — `InvalidEventException` mesajı.

Tədbirlər bu nümunədə RAM-da saxlanılır; proqram bağlananda siyahı sıfırlanır.
