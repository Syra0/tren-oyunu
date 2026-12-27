# PassengerLog (yolcu listesi)

- Kod: `Assets/_Project/Scripts/Simulation/PassengerLog.cs`, `PassengerColumn.cs`, `PassengerState.cs`, `PassengerNames.cs`, `Scripts/Runtime/PassengerListHud.cs`
- Testler: `Assets/_Project/Tests/EditMode/PassengerLogTests.cs`, `Tests/PlayMode/HudTests.cs`

## Oyunda ne yapar?

Yoldayken L tuşu o gün trene binen herkesin listesini açar: numara, ad, durak, ücret ve durum (Yolda, Mutlu, Kızgın). Sütun başlığına tıklayınca liste ona göre sıralanır, bir daha tıklayınca ters döner. Kırmızı ok hangi sütun olduğunu gösterir.

Soru sorulurken liste kapanır. Yoksa trenin geçtiği duraklar okunur ve soru kolaylaşırdı.

## Sınıflar

- **PassengerLog**: Listeyi tutar ve sıralar. Yöntemler [Sorting](Sorting.md) içinde.
- **PassengerColumn**: Sıralanabilen sütunlar. **PassengerState**: Yolcunun durumu. **PassengerNames**: 32 isim.
- **PassengerListHud**: Listeyi on satırlık sayfalarla gösterir.

## Dikkat edilecek satırlar

- `if (column == PassengerColumn.Number) Sorting.QuickSort(...) else Sorting.MergeSort(...)` Eşit satırların sırası önemliyse kararlı olan MergeSort kullanılır.
- `Turkish.Compare(...)` Ç harfini C'den, Ş harfini S'den hemen sonraya koyar.
- `Version` Liste değişince artar. Ekran yalnızca o zaman yeniden yazılır.
- `RemoveWaiting` Zaman geri sarılınca trene binmemiş sayılanları listeden çıkarır.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `Start_ShowsTheNewestFirst` | Başta en yeni yolcu üstte |
| `SortBy_SortsAndTheSecondTimeTurnsAround` | Sıralıyor, ikinci tıklamada ters dönüyor |
| `EqualRows_KeepTheOrderOfTheColumnBefore` | Eşit satırlar önceki sırasını koruyor |
| `Names_FollowTheTurkishAlphabet` | Cem, Çağla, Defne sırası doğru |
| `NewPassengers_GoToTheirPlace` | Yeni binenler doğru yere giriyor |
| `AfterGoingBack_TheRidersAreNotInTheList` | Geri sarınca listeden çıkıyorlar |
| `PassengerList_OpensOnTheWayAndSortsByAColumn` (PlayMode) | Yolda açılıyor, soruda kapanıyor, tıklayınca sıralanıyor |
