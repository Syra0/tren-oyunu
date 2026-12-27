# TrainJourney

- Kod: `Assets/_Project/Scripts/Simulation/TrainJourney.cs`
- Testler: `Assets/_Project/Tests/EditMode/TrainJourneyTests.cs`

## Ne işe yarar?

Trenin beyni. Tren hangi durakta, sonraki durak neresi, yolun ne kadarını gitti ve saat kaç, hepsini bilir. Ekrana hiçbir şey çizmez.

Tren durakta bekler, sonraki durağa gider, Sahil'de aynı yoldan geri döner. Merkez'e gelince bir saat geçmiş olur ve yeni rota başlar.

## Örnek

```csharp
var yolculuk = new TrainJourney(new Timetable(), RailMap.CreateDefault(), 0.15f, 5f);
yolculuk.Advance(10f);                 // 10 saniye ilerlet
Station sonraki = yolculuk.NextStop;   // Orman
```

`0.15f` saniyede gidilen kilometre, `5f` duraktaki bekleme saniyesidir.

## Üyeler

| Üye | Ne verir |
|---|---|
| `Hour`, `Minute` | Oyun saati |
| `IsStopped` | Tren durakta mı bekliyor? |
| `IsReturning` | Merkez'e mi dönüyor? |
| `Current` | Bulunduğu ya da son ayrıldığı durak |
| `NextStop` | Sonraki durak. Vagonların yanında bu yazar. |
| `LegProgress` | İki durak arasındaki yolun ne kadarı bitti (0 ile 1 arası) |
| `IsHeld`, `Release()` | Tren oyuncunun cevabını bekliyor mu? `Release` treni serbest bırakır, sonra biniş süresi başlar. |
| `StopAfterNext` | Sonraki duraktan sonra gidilecek durak |
| `Route` | Bu saatin rotası, bağlı liste olarak |
| `KilometresPerSecond` | Hız. Dükkândan alınan hız bunu artırır. |
| `Advance(seconds)` | Zamanı ilerletir. Geçilen durak başına sabit iş yapar. |

## Dikkat edilecek satırlar

- `while (seconds > 0f)` Verilen süre birden çok adıma yetebilir: bekleme biter, yol başlar. Süre bitene kadar sırayla işlenir. Böylece yavaş bilgisayarda da tren aynı yere varır.
- `_route.Reverse();` Dönüş yolu ayrıca yazılmadı, bağlı liste ters çevriliyor. Merkez'de ikinci kez çevrilince liste eski haline gelir.
- `Minute` Turun ne kadarının bittiğini 60 dakikaya çevirir. Tren dururken saat de durur.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `Start_WaitsAtMerkezForTheFirstStop` | Oyun Merkez'de bekleyerek başlıyor |
| `Advance_AfterTheStop_MovesAlongTheLeg` | Bekleme bitince tren yola çıkıyor |
| `Advance_ToTheEndOfTheLeg_StopsAtTheNextStation` | Yol bitince sonraki durakta duruyor |
| `AtSahil_TurnsBackOnTheSameRoute` | Sahil'den aynı yoldan dönüyor |
| `BackAtMerkez_TheNextHourAndRouteBegin` | Merkez'de yeni saat ve rota başlıyor |
| `ARouteUsedAgain_StillStartsAtMerkez` | Rota ikinci kez gelince yine Merkez'den başlıyor |
| `AfterTheLastHourOfTheDay_TheClockStartsAtZero` | 23'ten sonra saat 0 oluyor |
| `ManySmallSteps_MatchOneBigStep` | Çok küçük adım ile tek büyük adım aynı sonucu veriyor |
| `WhenHeld_WaitsUntilReleased` | Cevap gelene kadar bekliyor, sonra tek durak gidiyor |
| `StopAfterNext_IsAlwaysTheFollowingNextStop` | Dönüşlerde de bir sonrakini doğru biliyor |
| `Advance_DoesNotAllocate` | Oyun sırasında bellek ayrılmıyor |
