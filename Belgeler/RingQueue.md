# RingQueue

- Kod: `Assets/_Project/Scripts/Collections/RingQueue.cs`
- Testler: `Assets/_Project/Tests/EditMode/RingQueueTests.cs`

## Ne işe yarar?

Gişe sırası gibi çalışır: ilk gelen ilk çıkar (FIFO).

Sunumda istasyondaki sıra için düşünülmüş. Bekleyen yolcular henüz yazılmadı, şimdilik yalnızca altyapısı hazır.

## Örnek

```csharp
var sira = new RingQueue<string>();
sira.Enqueue("Ayşe");
sira.Enqueue("Mehmet");

string ilk = sira.Dequeue();   // "Ayşe"
// sira.Count artık 1
```

## Neden halka?

Düz bir dizide baştaki kişi çıkınca herkesi bir yer öne kaydırmak gerekir, bu da O(n) sürer. Burada kimse kaymaz, yalnızca "sıranın başı" işareti ilerler. Dizinin sonuna gelince baştaki boş yerlere dönülür.

Kapasite 4 iken 1, 2, 3 eklenir, 1 ve 2 çıkar, sonra 4 ve 5 eklenir:

```
yer:      0    1    2    3
öğe:      5    -    3    4
                    ^ baş (_head = 2)
```

Çıkış sırası yine 3, 4, 5 olur.

## İçinde ne var?

- `_items`: Öğelerin durduğu dizi.
- `_head`: Sıranın başındaki öğenin yeri.
- `Count`: Öğe sayısı. Dışarıdan okunur ama değiştirilemez.

## Metotlar

| Metot | Ne yapar | Süre |
|---|---|---|
| `RingQueue(capacity)` | Boş kuyruk kurar. Kapasite yazmazsan 16 olur, 1'den küçükse hata verir. | O(kapasite) |
| `Enqueue(item)` | Öğeyi sıranın sonuna ekler. Yer yoksa önce diziyi büyütür. | Amortize O(1) |
| `Dequeue()` | Baştakini çıkarıp verir. Kuyruk boşsa hata verir. | O(1) |
| `TryDequeue(out item)` | `Dequeue` gibidir ama boşken hata vermez, `false` döner. | O(1) |
| `Peek()` | Baştakini çıkarmadan gösterir. Kuyruk boşsa hata verir. | O(1) |
| `Clear()` | Hepsini siler, kuyruk yeniden kullanılabilir. | O(kapasite) |
| `Grow()` | Yalnızca sınıfın içinden çağrılır. İki kat büyük dizi açıp öğeleri sırayla taşır. | O(n) |

## Dikkat edilecek satırlar

- `_items[(_head + Count) % _items.Length] = item;` Sıranın sonunu bulur. `%` (bölümden kalan) dizinin sonunu geçince başa döndürür: kapasite 4 iken `(2 + 2) % 4 = 0`.
- `_head = (_head + 1) % _items.Length;` Baş işaretini bir ilerletir, gerekirse başa döndürür.
- `_items[_head] = default;` Çıkan nesnenin bellekte boşuna tutulmasını önler.
- **`Grow` neden iki kez kopyalıyor?** Sıra dizinin sonundan başına dönmüş olabilir. Önce baştan dizinin sonuna kadar olan parça, sonra dizinin başındaki parça kopyalanır. Yeni dizide sıra 0'dan başlar.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `Dequeue_ReturnsItemsInArrivalOrder` | 1, 2, 3 eklenince 1, 2, 3 çıkıyor |
| `Enqueue_AfterWrap_GrowKeepsOrder` | Sıra başa dönmüşken büyüyünce düzen bozulmuyor |
| `Peek_ReturnsFirstWithoutRemovingIt` | `Peek` öğeyi çıkarmıyor |
| `TryDequeue_WhenNotEmpty_RemovesFirst` | Doluyken öğeyi verip çıkarıyor |
| `TryDequeue_WhenEmpty_ReturnsFalse` | Boşken `false` dönüyor |
| `DequeueAndPeek_WhenEmpty_Throw` | Boşken ikisi de hata veriyor |
| `Constructor_WithCapacityBelowOne_Throws` | Kapasite 0 kabul edilmiyor |
| `Clear_AfterWrap_EmptiesQueueAndAllowsReuse` | Temizlendikten sonra yeniden kullanılabiliyor |
| `EnqueueAndDequeue_WithinCapacity_DoNotAllocate` | Kapasite aşılmadıkça bellek ayrılmıyor |
