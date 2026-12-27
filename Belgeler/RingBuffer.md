# RingBuffer

- Kod: `Assets/_Project/Scripts/Collections/RingBuffer.cs`
- Testler: `Assets/_Project/Tests/EditMode/RingBufferTests.cs`

## Ne işe yarar?

Son birkaç kaydı hatırlayan, boyu hiç değişmeyen bir halka. Dolunca yeni kayıt en eskisinin yerine yazılır. Kayıtlar en yeniden en eskiye doğru geri alınır. Oyunda son 10 saniyeyi [TimeCompass](TimeCompass.md) bununla tutar.

## Örnek

```csharp
var halka = new RingBuffer<int>(3);
halka.PushBack(1); halka.PushBack(2); halka.PushBack(3);
halka.PushBack(4);                 // 1 unutulur
halka.TryPopBack(out int son);     // 4
```

## Hız ve bellek

`PushBack` ve `TryPopBack` O(1), `Clear` O(kapasite). Bellek yalnızca başta ayrılır, sonra hiç ayrılmaz.

## Dikkat edilecek satırlar

- `(_start + Count) % _items.Length` Dizinin sonuna gelince başa döner. Halka adı buradan gelir.
- `if (IsFull) _start = ...` Doluyken en eskinin yeri bir ileri kayar.

## RingQueue'dan farkı

`RingQueue` dolunca büyür ve en eskiyi önce verir. `RingBuffer` büyümez, en eskiyi unutur ve en yeniyi önce verir.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `TryPopBack_GivesTheNewestFirst` | En yeni önce geliyor |
| `PushBack_WhenFull_ForgetsTheOldest` | Doluyken en eski unutuluyor |
| `PushingAgainAfterPopping_KeepsTheOrder` | Alıp yeniden ekleyince sıra bozulmuyor |
| `EmptyOrCleared_GivesNothing` | Boşken hata yok, yalnızca `false` |
| `NoRoom_Throws` | Kapasite sıfır olamaz |
| `PushBack_DoesNotAllocate` | Bellek ayrılmıyor |
