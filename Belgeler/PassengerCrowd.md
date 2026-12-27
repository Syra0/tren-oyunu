# PassengerCrowd ve PassengerView

- Kod: `Assets/_Project/Scripts/Runtime/PassengerCrowd.cs`, `PassengerView.cs`
- Test: `Assets/_Project/Tests/PlayMode/WorldSceneTests.cs`

## Ne işe yararlar?

- **PassengerView**: Ekrandaki tek bir yolcu. Bekler, zıplayarak kapıdan girer, koltuğa oturur ve sonra iner. Altın şapka VIP'yi, kırmızı ünlem kızgın yolcuyu gösterir.
- **PassengerCrowd**: Bütün figürleri yönetir. `PassengerService` "şu yolcu geldi, bindi, indi" dedikçe doğru figürü oynatır.

## Figürler neden yeniden kullanılıyor?

Oyun sırasında sürekli yeni nesne oluşturmak yavaştır. İnen yolcunun figürü silinmez, gizlenip `ArrayStack` yığınına konur. Yeni yolcu gelince oradan alınır. Buna nesne havuzu (object pool) denir.

## Dikkat edilecek satırlar

- `int place = _crowd.Count * 23 % (Rows * Columns);` Perondaki 57 yeri 23'er atlayarak doldurur. Her yer bir kez kullanılır ve kalabalık karışık görünür.
- `Mathf.Abs(Mathf.Sin(...))` Zıplama hareketi. Kollar ve bacaklar oynamaz.
- `body.sharedMesh = sits ? sitting : standing;` Otururken bacakları bükülmüş ikinci bir model gösterilir.
- `OnWentBack` Zaman geri sarılınca herkesi perondaki eski yerine koyar.
- `OnDeparted` Tren kalkınca yolda kalan herkes hemen oturur. T ile zaman hızlanınca gerekir.
