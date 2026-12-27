# TrainGame

- Kod: `Assets/_Project/Scripts/Simulation/TrainGame.cs`, `TripPhase.cs`
- Testler: `Assets/_Project/Tests/EditMode/TrainGameTests.cs`

## Ne işe yarar?

Oyunun kuralları burada birleşir: yolculuk, yolcular, soru, para ve dükkân.

## Oyunun sırası (TripPhase)

| Aşama | Ne olur? |
|---|---|
| `ShowingRoute` | Yalnızca Merkez'de, saat başında. O saatin rotası 6 saniye görünür. |
| `Choosing` | Tren senin cevabını bekler. Süre sınırı yok, dükkân açık. |
| `Boarding` | Seçtiğin durağın yolcuları biner ve öder. Dükkân kapanır. |
| `Moving` | Tren gerçek rotasındaki durağa gider. |
| `Lost` | Üst üste dört hata yapıldı, oyun durur. Ayrıntısı: [MistakeRules.md](MistakeRules.md) |
| `DayOver` | Saat 21:00 oldu, gün bitti. Ayrıntısı: [EndHud.md](EndHud.md) |
| `Rewinding` | Zaman geriye akar, sonunda yine `Choosing` gelir. Ayrıntısı: [TimeCompass.md](TimeCompass.md) |

Sonraki durakta yolcular iner ve sıra yeniden başlar.

## Üyeler

| Üye | Ne yapar |
|---|---|
| `Begin()` | Oyunu başlatır, ilk yolcular gelir. |
| `Advance(seconds)` | Zamanı ilerletir ve aşamaları değiştirir. |
| `Choose(option)` | Dört seçenekten birini seçer (0 ile 3 arası). |
| `Skip()` | Treni cevapsız ve boş gönderir. T tuşu bunu kullanır. |
| `Rewind()` | Yanlış seçimi para karşılığı geri alır. `CanRewind` mümkün mü, `RewindPrice` kaç lira söyler. |
| `Log`, `StopCounter` | Yolcu listesi ve durak sayacı. |
| `ShownStop` | Tabelada yazacak durak. Cevaptan önce boştur, böylece cevabı ele vermez. |
| `Arrived`, `Departed` | Tren varınca ve kalkınca haber veren olaylar. |

## Dikkat edilecek satırlar

- `if (Phase == TripPhase.Choosing) return;` Cevap gelene kadar zaman ilerlemez.
- `Wallet.Pay(result.Refund);` Kızgın yolcuların parası geri verilir. Yolda alışveriş yapılamadığı için bu para hep cüzdandadır.
- `_stopAfterNext` Tren kalkarken sonraki istasyonun kalabalığı hazırlanır, böylece varınca boş bir peron görmezsin.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `Start_ShowsTheRouteAndThenWaitsForAnAnswer` | Rota görünüyor, sonra tren cevap bekliyor |
| `RightAnswer_KeepsTheMoney` | Doğru cevapta para kalıyor |
| `WrongAnswer_TheTrainStillFollowsTheRouteAndTheMoneyGoesBack` | Yanlışta tren yine gerçek rotada, para geri gidiyor |
| `Shop_IsOpenOnlyBeforeTheAnswer` | Dükkân yalnızca durakta açık |
| `ShownStop_...` | Tabela cevabı ele vermiyor |
| `Skip_SendsTheTrainOffEmpty` | Cevapsız tren boş gidiyor |
| `OnDeparture_PeopleAreWaitingAtTheNextStop` | Sonraki durakta yolcular bekliyor |
| `OneVeryLongStep_StopsAtTheNextStation` | Çok büyük zaman adımında da durak atlanmıyor |
| `Upgrade_ShortensTheTrip` | Hız alınca yol kısa sürüyor |
| `ManyHoursOfRightAnswers_...` | Dört saat doğru cevapta kimse kızmıyor, kazanç beklenen aralıkta |
| `At21_TheDayIsOver` | Saat 21'de oyun bitiyor |
| `TheGoal_CanBeReachedButNotWithManyMistakes` | Hedefe yetişmek mümkün, ama çok hatayla değil |
| `Advance_OnTheWay_DoesNotAllocate` | Yolda bellek ayrılmıyor |
