# GameSounds, TrainSound ve SoundBuilder

- Kod: `Assets/_Project/Scripts/Runtime/GameSounds.cs`, `TrainSound.cs` ve `Scripts/Editor/SoundBuilder.cs`
- Ses dosyaları: `Assets/_Project/Audio/`
- Testler: `Tests/PlayMode/SoundTests.cs`, `Tests/EditMode/SoundFilesTests.cs`

## Ne işe yararlar?

- **GameSounds** oyunda bir şey olunca kısa bir ses çalar.
- **TrainSound** trenin yol sesini çalar. Tren hızlandıkça ses yükselir ve incelir, durunca susar.
- **SoundBuilder** bütün ses dosyalarını kodla üretir. İnternetten ses alınmadığı için telif sorunu yoktur.

| Dosya | Ne zaman çalar? |
|---|---|
| `Train` | Tren giderken, sürekli tekrar eder |
| `Horn` | Tren duraktan kalkınca |
| `Chime` | Tren durağa varınca |
| `Coin` | Yolcular binip para ödeyince, satın alma geri alınınca |
| `Right` / `Wrong` | Varışta, seçim doğruysa / yanlışsa |
| `Buy` | Vagon ya da hız alınca |
| `Rewind` | Zaman geri sarılırken |
| `Win` / `DayOver` / `Lose` | Kazanınca / hedefe yetişemeden gün bitince / kaybedince |

## Nasıl çalışır?

`GameSounds`, `TrainGame`'in `Arrived` ve `Departed` olaylarını dinler. Oyun kuralları sesleri hiç bilmez, bu yüzden sesler çıkarılsa da oyun aynı çalışır. İki `AudioSource` vardır: biri istasyon sesleri, biri cevabın sesleri için. Böylece zil ile cevap birbirini kesmez.

## Dikkat edilecek satırlar

- `GameSettings.Effects * ...` Ses seviyesini [ayarlardaki](GameMenu.md) "Tren ve efektler" çubuğuyla çarpar.
- `answerDelay = 0.9f` Doğru ya da yanlış sesi zilden biraz sonra gelir.
- `Mathf.Clamp01(speed / fullSpeed)` Hızı 0 ile 1 arasına çevirir. 1, hız geliştirmelerinin hepsi alınmış trendir.
- `source.pitch = Mathf.Lerp(0.6f, 1.4f, _strength)` Hızlı trende ses daha ince ve tekerlek vuruşları daha sık olur.
- `Mathf.Sin(2f * Mathf.PI * hertz * time)` Tek bir notanın ses dalgası. Melodiler bu notaların art arda gelmesidir.
- `spatialBlend = 0f` Ses kameranın uzaklığından etkilenmez, haritada da duyulur.

## Kendi sesini koymak istersen

`Audio` klasöründeki dosyayı aynı adlı bir `.wav` ile değiştir. Dikkat: menüden "Sahneyi Yeniden Kur" dersen `SoundBuilder` o dosyaların üzerine yine kendi seslerini yazar.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `TheTrain_IsHeardOnTheWayAndQuietAtAStop` | Tren yolda duyuluyor, durakta susuyor |
| `ARightAnswer_SoundsLikeCoinsThenHornThenChimeAndPraise` | Doğru cevabın sesleri doğru sırada |
| `WrongAnswers_SoundWrongAndTheFourthSoundsLost` | Yanlış sesi, dördüncüde kaybetme sesi |
| `Buying_HasItsOwnSoundAndUndoGivesTheCoinsBack` | Satın alma ve geri alma sesi |
| `EverySound_IsLoudEnoughAndHasNoClickAtItsEnds` | Dosyalar sessiz ya da cızırtılı değil |
