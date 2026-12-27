# RailTrack

- Kod: `Assets/_Project/Scripts/Runtime/RailTrack.cs`
- Testler: `Assets/_Project/Tests/EditMode/RailTrackTests.cs`

## Ne işe yarar?

İki durak arasındaki kıvrımlı yolun şeklidir. "Batıdaki duraktan 20 birim gidince neredeyim ve ne yöne bakıyorum?" sorusunu cevaplar. Yol duraktan düz çıkar, kıvrılır ve öteki durağa düz girer. Duraklar farklı yükseklikteyse yol arada yumuşakça çıkar ya da iner.

## Metotlar

| Üye | Ne yapar | Süre |
|---|---|---|
| `RailTrack(west, east, straight)` | Yolu hesaplar. `straight` durak yanındaki düz kısmın uzunluğudur. | O(nokta) |
| `Length` | Yolun toplam uzunluğu. | O(1) |
| `Evaluate(distance, out position, out direction)` | O mesafedeki yeri ve yönü verir. | O(log nokta) |

## Dikkat edilecek satırlar

- `Bezier(...)` Dört noktadan yumuşak bir eğri çizer. Baştaki ve sondaki noktalar durak tarafı, ortadakiler eğriyi çeken noktalardır.
- `_distances` Her noktanın batı durağına uzaklığı. Eğride eşit `t` adımları eşit yol demek değildir. Bu tablo sayesinde tren virajda hızlanıp yavaşlamaz.
- `while (high - low > 1)` İkili arama: tabloyu her adımda ikiye bölerek doğru aralığı bulur.
- Yolun dışındaki mesafelerde düz devam eder, çünkü tren durakta dururken ucu durağı geçer.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `Evaluate_AtBothEnds_IsAtTheStations` | Yol iki durakta başlayıp bitiyor |
| `Evaluate_BesideAStation_RunsStraightEast` | Durak yanında yol düz |
| `Evaluate_OutsideTheTrack_ContinuesStraight` | Yolun dışında düz devam ediyor |
| `Evaluate_BetweenStationsAtDifferentHeights_ClimbsWithoutDipping` | Yokuş düzgün çıkıyor, arada çukur yok |
| `Evaluate_InEqualSteps_MovesEvenlyWithoutSharpTurns` | Hız sabit, keskin dönüş yok |
