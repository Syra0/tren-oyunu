# ArrayStack

- Kod: `Assets/_Project/Scripts/Collections/ArrayStack.cs`
- Testler: `Assets/_Project/Tests/EditMode/ArrayStackTests.cs`

## Ne işe yarar?

Üst üste konmuş tabaklar gibi çalışır: en son koyduğunu ilk alırsın (LIFO).

Oyunda iki yerde kullanılıyor: dükkânda son alışı geri almak için ([Shop.md](Shop.md)) ve gizlenen yolcu figürlerini saklamak için ([PassengerCrowd.md](PassengerCrowd.md)).

## Örnek

```csharp
var hamleler = new ArrayStack<string>();
hamleler.Push("Ray koy");
hamleler.Push("Vagon ekle");

string son = hamleler.Pop();   // "Vagon ekle"
// hamleler.Count artık 1
```

## İçinde ne var?

- `_items`: Öğelerin durduğu dizi.
- `Count`: Öğe sayısı. Bir sonraki öğenin konacağı yeri de gösterir. Dışarıdan okunur ama değiştirilemez.

## Metotlar

| Metot | Ne yapar | Süre |
|---|---|---|
| `ArrayStack(capacity)` | Boş yığın kurar. Kapasite yazmazsan 16 olur, 1'den küçükse hata verir. | O(kapasite) |
| `Push(item)` | Öğeyi en üste koyar. Yer yoksa önce diziyi büyütür. | Amortize O(1) |
| `Pop()` | En üsttekini çıkarıp verir. Yığın boşsa hata verir. | O(1) |
| `TryPop(out item)` | `Pop` gibidir ama boşken hata vermez, `false` döner. | O(1) |
| `Peek()` | En üsttekini çıkarmadan gösterir. Yığın boşsa hata verir. | O(1) |
| `Clear()` | Hepsini siler, yığın yeniden kullanılabilir. | O(n) |
| `Grow()` | Yalnızca sınıfın içinden çağrılır. İki kat büyük dizi açıp öğeleri taşır. | O(n) |

## Dikkat edilecek satırlar

- `_items[Count++] = item;` Öğeyi `Count` numaralı yere koyar, sonra `Count`'u bir artırır.
- `item = _items[--Count];` Önce `Count`'u bir azaltır, sonra o yerdeki öğeyi alır.
- `_items[Count] = default;` Boşalan yeri temizler. Bu olmasaydı dizi, çıkan nesneyi tutmaya devam eder ve bellekten silinmesini engellerdi.
- **Neden iki kat büyüyor?** Her seferinde bir yer ekleseydik her `Push` bütün öğeleri kopyalardı.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `Pop_ReturnsItemsInReverseOrder` | 1, 2, 3 eklenince 3, 2, 1 çıkıyor |
| `Push_BeyondCapacity_GrowsAndKeepsOrder` | Kapasite 1 iken 100 öğe eklenince sıra bozulmuyor |
| `Peek_ReturnsTopWithoutRemovingIt` | `Peek` öğeyi çıkarmıyor |
| `TryPop_WhenNotEmpty_RemovesTop` | Doluyken öğeyi verip çıkarıyor |
| `TryPop_WhenEmpty_ReturnsFalse` | Boşken `false` dönüyor |
| `PopAndPeek_WhenEmpty_Throw` | Boşken ikisi de hata veriyor |
| `Constructor_WithCapacityBelowOne_Throws` | Kapasite 0 kabul edilmiyor |
| `Clear_EmptiesStackAndAllowsReuse` | Temizlendikten sonra yeniden kullanılabiliyor |
| `PushAndPop_WithinCapacity_DoNotAllocate` | Kapasite aşılmadıkça bellek ayrılmıyor |
