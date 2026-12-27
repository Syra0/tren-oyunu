# JourneyHud

- Kod: `Assets/_Project/Scripts/Runtime/JourneyHud.cs`

## Ne işe yarar?

Ekranın sol üstünde oyun saatini ve sonraki durağı gösterir. Sen cevap verene kadar durak yerine "?" yazar. Altında Merkez'in haritada en az kaç durak uzakta olduğu yazar ([StopCounter](StopCounter.md)). Sol alttaki T yardımını yalnızca Unity içinde gösterir, oyuncular görmez.

## Dikkat edilecek satırlar

- `if (time != _shownTime)` Yazıyı yalnızca dakika değişince yeniler.
- `clock.SetText("{0:00}:{1:00}", ...)` `:00` sayıyı iki haneli yazar: 8 yerine 08. `SetText` her seferinde yeni bir yazı oluşturmadığı için bellek harcamaz.
