# Sorting

- Kod: `Assets/_Project/Scripts/Collections/Sorting.cs`
- Testler: `Assets/_Project/Tests/EditMode/SortingTests.cs`

## Ne işe yarar?

Listeleri sıralamanın üç yolu. Hazır `List.Sort` yasak olduğu için kendimiz yazdık. Oyunda [yolcu listesi](PassengerLog.md) kullanır.

| Yöntem | Nasıl çalışır? | Süre | Eşitlerin sırası | Oyunda nerede? |
|---|---|---|---|---|
| `InsertionSort` | Her öğeyi soldaki yerine kaydırır | Neredeyse sıralıysa O(n), yoksa O(n²) | Korunur | Listeye yeni yolcu eklenince |
| `MergeSort` | İkiye böler, sıralar, birleştirir | Her zaman O(n log n) | Korunur | Ad, durak, ücret, durum sütunları |
| `QuickSort` | Bir orta değer seçer, küçükleri sola, büyükleri sağa atar | Ortalama O(n log n) | Korunmaz | Numara sütunu (eşit numara yoktur) |

Eşitlerin sırasını koruyan sıralamaya kararlı (stable) denir. Örneğin önce ada, sonra durağa göre sıralarsan aynı duraktakiler ada göre sıralı kalır.

## Örnek

```csharp
Sorting.MergeSort(sayilar, (a, b) => a.CompareTo(b));   // küçükten büyüğe
```

## Dikkat edilecek satırlar

- `compare(copy[left], copy[right]) <= 0` Eşitlikte soldaki önce gelir. Kararlılığı bu `<=` sağlar.
- `SmallPart = 16` Bu kadar az öğede ekleme sıralaması daha hızlıdır, bu yüzden QuickSort sonda ona geçer.
- `MiddleOfThree(...)` Baştaki, ortadaki ve sondaki değerin ortancasını seçer. Böylece zaten sıralı liste QuickSort'u yavaşlatmaz.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `Sorts` | Üç yöntem 0 ile 1000 arası öğede doğru sıralıyor |
| `SortedAndReversedLists_AreNoProblem` | Sıralı ve ters listeler sorun değil |
| `EqualItems_KeepTheirOrder` | Insertion ve Merge kararlı |
| `OnNearlySortedLists_InsertionSortComparesLeast` | Neredeyse sıralı listede en az karşılaştırmayı Insertion yapıyor |

`BannedApiTests` ayrıca oyun kodunda yasak hazır koleksiyon ve sıralama kullanılmadığını tarar.
