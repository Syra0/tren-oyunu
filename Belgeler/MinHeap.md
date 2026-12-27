# MinHeap

- Kod: `Assets/_Project/Scripts/Collections/MinHeap.cs`
- Testler: `Assets/_Project/Tests/EditMode/MinHeapTests.cs`

## Ne işe yarar?

Öncelikli sıra. Kim önce gelirse gelsin, öncelik sayısı en küçük olan ilk çıkar. Oyunda iki yerde kullanılıyor:

- **Trene biniş:** Altın şapkalı VIP yolcular öne geçer.
- **En kısa yol:** Dijkstra her adımda en yakın durağı buradan alır.

## Örnek

```csharp
var sira = new MinHeap<string>();
sira.Insert("Ayşe", 5);
sira.Insert("VIP Can", 1);

string ilk = sira.ExtractMin();   // "VIP Can"
```

## Nasıl çalışır?

Öğeler bir ağaç gibi dizilir ama hepsi tek bir dizide durur. `i` numaralı öğenin altındaki iki öğe `2i + 1` ve `2i + 2` numaralı yerlerdedir. Üstteki her zaman altındakilerden küçüktür, bu yüzden en küçük hep 0 numarada olur.

## Metotlar

| Metot | Ne yapar | Süre |
|---|---|---|
| `Insert(item, priority)` | Öğeyi en sona koyar, küçükse yukarı taşır. | O(log n) |
| `ExtractMin()` | En küçüğü çıkarır. Boşsa hata verir. | O(log n) |
| `TryExtractMin(out item)` | Aynısı, ama boşken `false` döner. | O(log n) |
| `Clear()` | Hepsini siler. | O(n) |

## Dikkat edilecek satırlar

- `int parent = (child - 1) / 2;` Bir öğenin üstündekini bulur.
- `_nodes[0] = _nodes[--Count];` En küçük çıkınca yerine son öğe konur. `MoveDown` onu doğru yerine indirir.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `ExtractMin_ReturnsSmallestPriorityFirst` | Karışık eklenenler sırayla çıkıyor |
| `ManyItems_BeyondCapacity_ComeOutInOrder` | 500 rastgele sayı da sırayla çıkıyor |
| `WhenEmpty_TryExtractReturnsFalseAndExtractThrows` | Boşken doğru davranıyor |
| `Clear_EmptiesTheHeap` | Temizlenince yeniden kullanılabiliyor |
| `WithinCapacity_DoesNotAllocate` | Kapasite aşılmadıkça bellek ayrılmıyor |
