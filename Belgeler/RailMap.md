# RailMap

- Kod: `Assets/_Project/Scripts/Simulation/RailMap.cs`
- Testler: `Assets/_Project/Tests/EditMode/RailMapTests.cs`

## Ne işe yarar?

Oyunun haritası. Hangi iki durak arasında ray var ve kaç kilometre, onu bilir. Buna "graf" denir: duraklar düğüm, raylar kenardır. İleride en kısa yolu bulan BFS ve Dijkstra bunun üstünde çalışacak.

## Örnek

```csharp
RailMap harita = RailMap.CreateDefault();
int km = harita.DistanceBetween(Station.Merkez, Station.Orman);   // 3
```

## Metotlar

| Metot | Ne yapar | Süre |
|---|---|---|
| `Connect(a, b, kilometres)` | İki durağı iki yönde bağlar. 1'den küçük mesafede hata verir. | O(1) |
| `DistanceBetween(a, b)` | Aradaki kilometreyi verir. Ray yoksa hata verir. | O(1) |
| `CreateDefault()` | Oyunun 6 duraklı, 8 raylı haritasını kurar. | O(1) |

## Dikkat edilecek satırlar

- `int[,] _kilometres` İki boyutlu tablo: satır bir durak, sütun öteki durak. Kutudaki 0 "ray yok" demektir.
- `Connect` tabloya iki kez yazar, çünkü tren aynı raydan geri de döner.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `DistanceBetween_IsTheSameInBothDirections` | Gidiş ve dönüş mesafesi aynı |
| `DistanceBetween_WithoutTrack_Throws` | Ray yoksa hata veriyor |
| `Connect_WithDistanceBelowOne_Throws` | 0 kilometre kabul edilmiyor |
| `StationNames_UseTurkishLetters` | Durak adları Türkçe harflerle yazılıyor |
