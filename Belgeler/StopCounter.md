# StopCounter

- Kod: `Assets/_Project/Scripts/Simulation/StopCounter.cs`
- Testler: `Assets/_Project/Tests/EditMode/StopCounterTests.cs`

## Ne işe yarar?

Bir duraktan diğerine haritada en az kaç durak olduğunu bulur (BFS, enine arama). Sol üstteki "Merkez'e en az 2 durak" yazısı bundan gelir. Trenin o saatki rotası daha uzun olabilir, bu yüzden "en az" yazar.

## Nasıl çalışır?

Önce bütün komşulara, sonra onların komşularına bakar. Sıra bekleyen durakları `RingQueue` tutar. Hedefe ilk ulaşılan yol en az duraklı yoldur.

## ShortestPath'ten farkı

`ShortestPath` kilometreyi sayar, bu sınıf durağı. Merkez'den Sahil'e Orman ve Göl üzerinden 10 km ama 3 durak, Dağ üzerinden 14 km ama 2 duraktır.

## Dikkat edilecek satırlar

- `_stops[i] != NotSeen` Bir durağa ikinci kez bakılmaz, böylece arama sonsuza kadar sürmez.
- `_stops[(int)here] + 1` Komşu, bulunduğumuz duraktan bir durak daha uzaktadır.

Altı durakta süre O(durak²), bellek ayrılmaz.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `Count_IsTheFewestStops` | Altı örnekte ve ters yönde doğru sayı |
| `NoWay_IsMinusOne` | Yol yoksa -1 |
