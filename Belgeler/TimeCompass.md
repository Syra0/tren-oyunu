# TimeCompass (zamanı geri sarma)

- Kod: `Assets/_Project/Scripts/Simulation/TimeCompass.cs`, `JourneyMoment.cs`, `Scripts/Runtime/RewindHud.cs`
- Testler: `Assets/_Project/Tests/EditMode/RewindTests.cs`, `Tests/PlayMode/RewindSceneTests.cs`

## Oyunda ne yapar?

Yanlış durak seçtiğini tren kalkınca tabeladan anlarsın. O zaman ekranın altında "Geri sar" düğmesi çıkar. Düğmeye ya da R tuşuna basınca tren istasyona geri gider, yolcular perona döner ve aynı soruyu bir daha cevaplarsın.

- Yalnızca cevaptan sonraki 10 saniye içinde olur. Kalan süre düğmede yazar.
- İlk seferde 40 lira, sonra her seferinde 20 lira daha pahalıdır.
- Yanlış binen yolcular parasını geri alır. Geri sarmayı bu parayla ödeyemezsin.
- Geri sarılan seçim hata sayılmaz.

## Sınıflar

- **JourneyMoment**: Trenin bir andaki yeri.
- **TimeCompass**: Son 10 saniyeyi saniyede 50 kayıtla tutar: 500 kayıt, [RingBuffer](RingBuffer.md) içinde. Geri sararken kayıtları sondan başa verir.
- **RewindHud**: Düğmeyi, fiyatı ve kalan süreyi gösterir.

## Dikkat edilecek satırlar

- `if (_records.IsFull) _hasBeginning = false;` Yolculuğun başı unutuldu, artık istasyona dönülemez.
- `FirstRewindPrice = 40, RewindPriceStep = 20` (`TrainGame` içinde) Fiyatı buradan değiştirebilirsin.
- `RewindSpeed = 4f` (`TrainGame` içinde) Zaman geriye 4 kat hızlı akar.
- `JourneyMoment` bir `struct`: kaydederken bellek harcamaz.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `AfterAWrongAnswer_TimeGoesBackToTheQuestion` | Tren, yolcular ve para doğru yere dönüyor |
| `AfterARewind_TheRightAnswerWorksAsAlways` | Sonra oyun normal sürüyor |
| `AfterTenSeconds_ItIsTooLate` | 10 saniye geçince olmuyor |
| `ARightAnswerOrStandingStill_CannotBeRewound` | Doğru cevapta ve tren kalkmadan önce olmuyor |
| `TheFaresOfTheWrongRiders_CannotPayForIt` | Yanlış yolcuların parası yetmiyor |
| `EachRewind_MakesTheNextOneDearer` | Fiyat artıyor |
| `RewindingAndRecording_DoNotAllocate` | Bellek ayrılmıyor |
| `TakingAWrongAnswerBack_...` (PlayMode) | Sahnede herkes peronda, tren istasyonda, ses çalıyor |
| `WithoutMoney_...`, `AfterARightAnswer_...` (PlayMode) | Düğme gerektiğinde kapalı ya da gizli |
