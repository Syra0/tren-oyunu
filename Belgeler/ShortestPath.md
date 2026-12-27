# ShortestPath

- Kod: `Assets/_Project/Scripts/Simulation/ShortestPath.cs`
- Testler: `Assets/_Project/Tests/EditMode/ShortestPathTests.cs`

## Ne işe yarar?

İki durak arasındaki en kısa yolu Dijkstra algoritmasıyla bulur. Bilet ücreti buna göre hesaplanır: kilometre başına 1 lira. Yan yana olmayan duraklar için de çalışır.

## Örnek

```csharp
var yol = new ShortestPath(RailMap.CreateDefault());
int km = yol.Kilometres(Station.Merkez, Station.Sahil);   // 10
```

Merkez'den Sahil'e Dağ üzerinden 14 km, Orman ve Göl üzerinden 10 km'dir. Kısa olanı seçer.

## Nasıl çalışır?

1. Başlangıç durağının uzaklığı 0, diğerleri "bilinmiyor" sayılır.
2. `MinHeap`'ten en yakın durak alınır.
3. Komşularına o duraktan geçerek daha kısa gidiliyorsa yeni uzaklık yazılır.
4. Hedef durak sıradan çıkınca cevap bulunmuştur.

Süre O(durak sayısının karesi), çünkü her durak diğer bütün duraklara bakar. Altı durak için çok azdır.

## Dikkat edilecek satır

- `if (distance >= _best[i]) continue;` Yeni yol daha kısa değilse geçilir.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `Kilometres_IsTheShortestWay` | Beş farklı yolda doğru sonuç, gidişte ve dönüşte aynı |
| `Kilometres_WithoutAWay_Throws` | Yol yoksa hata veriyor |
