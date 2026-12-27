# EndHud (oyunun sonu)

- Kod: `Assets/_Project/Scripts/Runtime/EndHud.cs`
- Testler: `Assets/_Project/Tests/EditMode/TrainGameTests.cs`, `Tests/PlayMode/WorldSceneTests.cs`

## Oyunun amacı

Saat 21:00 olmadan vagon sayısını ve hızı sona getirmek: 4 vagon ve 4 hız seviyesi. Hepsi toplam 4750 lira tutar.

## Ne işe yarar?

Oyun bitince sonuç ekranını ve "Yeniden başla" ile "Ana menü" düğmelerini gösterir.

| Başlık | Ne zaman? |
|---|---|
| Kazandın! | 21:00'de tren sonuna kadar gelişmişse |
| Gün bitti! | 21:00'de eksik kalmışsa. Ne kadar geliştirdiğin yazar. |
| Kaybettin! | Üst üste dört hatada, saat kaç olursa olsun |

## Dikkat edilecek satırlar

- `TrainGame.LastHour = 21` Oyunun bittiği saat. Değiştirmek istersen yalnızca bu sayıyı değiştir.
- `TrainUpgrades.IsComplete` Vagon ve hız sonda mı? Kazanmayı bu belirler.
- `GameMenu.Restart(...)` Sahneyi baştan açar, böylece her şey ilk haline döner.

## Hedef ne kadar zor?

`TheGoal_CanBeReachedButNotWithManyMistakes` testi yüz günü bilgisayara oynatır ve para yettikçe alışveriş yapar. Hiç hata yapmayınca tren saat 16 civarında tamamlanıyor. Her iki seçimden biri yanlışsa hiçbir gün tamamlanmıyor.

`At21_TheDayIsOver` testi de saat 21 olunca trenin ve dükkânın durduğunu kontrol eder.
