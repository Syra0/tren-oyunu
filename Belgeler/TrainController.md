# TrainController

- Kod: `Assets/_Project/Scripts/Runtime/TrainController.cs`
- Test: `Assets/_Project/Tests/PlayMode/WorldSceneTests.cs`

## Ne işe yarar?

Oyunu (`TrainGame`) Unity'nin zamanıyla çalıştırır. Her karede geçen süreyi ona verir. Diğer sınıflar oyunu ve treni buradan okur. T basılıyken tren cevap beklemez, boş gider. T yalnızca Unity editöründe çalışır. Oyuncular tren yoldayken boşluk tuşunu basılı tutup biraz hızlanabilir.

## Inspector ayarları

| Ayar | Anlamı | Şimdiki değer |
|---|---|---|
| `Kilometres Per Second` | Trenin hızı | 0,15 |
| `Stop Seconds` | Cevaptan sonra yolcuların binme süresi | 5 |
| `Route Seconds` | Saat başında rotanın görünme süresi | 6 |
| `Fast Forward` | T tuşu basılıyken zaman kaç kat hızlı akar | 20 |
| `Hurry` | Yolda boşluk basılıyken zaman kaç kat hızlı akar | 2 |

Bu ayarlarla en kısa yol 20 saniye, en uzunu yaklaşık 47 saniye sürer. Bir tam tur (bir oyun saati) duraklarla birlikte 2,5 ile 3,5 dakika arasıdır.

Bu sayıları sahnedeki `Train` nesnesinde değiştirip deneyebilirsin. Değişiklik oyunu yeniden başlatınca geçerli olur.

## Dikkat edilecek satırlar

- `Game.Phase == TripPhase.Moving` Boşluk yalnızca yolda işler: rota gösterilirken, soruda ve yolcular binerken etkisi yoktur.
- `if (IsPaused) return;` [Menü](GameMenu.md) açıkken oyun durur.
- `CanFastForward => Application.isEditor` Unity içinde doğru, oyuncuya verilen oyunda yanlıştır. Bu yüzden oyuncular T'yi kullanamaz, ekrandaki T yazısını da görmez.
- `Keyboard.current.tKey.isPressed` T tuşu basılı olduğu sürece doğrudur. Geceyi görmek için uzun süre beklemek gerekmesin diye eklendi.
- `Game.Advance(Time.deltaTime * ...)` `deltaTime` son kareden beri geçen süredir. Böylece trenin hızı bilgisayarın hızına bağlı olmaz.
