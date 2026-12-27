# Timetable

- Kod: `Assets/_Project/Scripts/Simulation/Timetable.cs`
- Testler: `Assets/_Project/Tests/EditMode/TimetableTests.cs`

## Ne işe yarar?

Saat tablosu. Trenin hangi saatte hangi yoldan gideceğini söyler. Dört rota var, sonra başa döner:

| Saat | Rota |
|---|---|
| 08 | Merkez, Orman, Göl, Sahil |
| 09 | Merkez, Dağ, Sahil |
| 10 | Merkez, Orman, Liman, Sahil |
| 11 | Merkez, Dağ, Göl, Sahil |
| 12 | Yeniden 08'in rotası |

## Metotlar

| Metot | Ne yapar | Süre |
|---|---|---|
| `RouteAt(hour)` | O saatin rotasını bağlı liste olarak verir. | O(1) |
| `Route(stops)` | Yalnızca sınıfın içinden çağrılır, duraklardan liste kurar. | O(n) |

## Dikkat edilecek satır

- `(hour + 24 - FirstHour) % _routes.Length` Saat 8 için 0, 9 için 1, 12 için yine 0 verir. 24 eklemek, 08'den önceki saatlerde sayının eksiye düşmesini önler.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `RouteAt_ChangesEveryHourAndRepeats` | Her saat doğru rota geliyor ve tekrar ediyor |
| `EveryRoute_RunsOnExistingTracks` | Bütün rotalar gerçekten var olan raylardan geçiyor |
