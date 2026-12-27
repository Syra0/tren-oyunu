# PassengerService

- Kod: `Assets/_Project/Scripts/Simulation/PassengerService.cs`, `Passenger.cs`, `TripResult.cs`
- Testler: `Assets/_Project/Tests/EditMode/PassengerServiceTests.cs`

## Ne işe yararlar?

- **Passenger**: Bir yolcu. Nereye gideceğini, VIP olup olmadığını ve ne kadar ödediğini bilir.
- **PassengerService**: Yolcuların peronda beklemesini, binmesini ve inmesini yönetir.
- **TripResult**: İnen yolcuların kaçı memnun, kaçı kızgın, ne kadar para geri alındı ve ne kadar ceza kesildi.

## Kurallar

- Peronda 14 ile 36 kişi trenin gerçekten gideceği durağı bekler. Diğer her durak için 3 ile 5 kişi vardır.
- Senin seçtiğin durağa gitmek isteyenler biner. Bilet kilometre başına 1 liradır.
- VIP yolcular önce biner ve iki kat öder. On yolcudan yaklaşık biri VIP'dir.
- Sonraki durakta herkes iner. Yanlış yere gelenler parasını geri alır.

## Örnek

```csharp
int kazanc = yolcular.Board(Station.Merkez, Station.Orman, 16);   // 16 koltuk var
TripResult sonuc = yolcular.GetOff(Station.Orman);                // hepsi memnun
```

## Hangi veri yapısı nerede?

- `_waiting` bir `RingQueue`: önce gelen önde bekler.
- `_boarding` bir `MinHeap`: VIP'leri öne alır.

## Dikkat edilecek satırlar

- `passenger.IsVip ? place : place + people` VIP'lerin öncelik sayısı herkesinkinden küçük olur. Aynı türdeki yolcular geliş sırasını korur.
- `_platformBefore` Binmeden önce peronda kimlerin beklediği. `GoBack` bunları eski sırasıyla geri koyar.
- `Came`, `Boarded`, `GotOff`, `WentBack` olaylardır (event). Bu sınıf ekranı tanımaz, yalnızca olanı haber verir. `PassengerCrowd` dinler ve figürleri oynatır.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `Board_TakesOnlyPeopleForTheAnnouncedStop` | Yalnızca o durağa gidenler biniyor |
| `Board_StopsWhenTheSeatsAreFull` | Koltuk dolunca binme duruyor |
| `Board_VipsSitFirstAndPayDouble` | VIP'ler önce oturuyor ve iki kat ödüyor |
| `GetOff_AtTheRightStation_NobodyWantsMoneyBack` | Doğru durakta para geri alınmıyor |
| `GetOff_AtTheWrongStation_EverybodyTakesTheMoneyBack` | Yanlış durakta bütün para geri alınıyor |
| `Gather_ReplacesTheOldCrowd` | Yeni kalabalık eskisinin yerine geliyor |
