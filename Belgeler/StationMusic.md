# StationMusic ve WaitingMusic

- Kod: `Assets/_Project/Scripts/Runtime/StationMusic.cs`, `Scripts/Editor/WaitingMusic.cs`
- Ses dosyası: `Assets/_Project/Audio/StationMusic.wav`
- Testler: `Tests/PlayMode/SoundTests.cs`, `Tests/EditMode/SoundFilesTests.cs`

## Ne işe yararlar?

- **StationMusic** tren istasyonda beklerken sakin bekleme müziğini çalar. Menü açıkken de çalar. Tren kalkınca müzik yavaşça susar, sonraki durakta kaldığı yerden devam eder. Oyun bitince de susar.
- **WaitingMusic** bu müziği kodla yazar: yavaş bir bossa nova, asansör müziği gibi. 40 saniye sürer ve başa dönerken kesilme duyulmaz. Beste bu oyun için yazıldı, telif sorunu yoktur.

## Dikkat edilecek satırlar

- `loudness = 0.2f` Müziğin en yüksek seviyesi. Ayarlardaki müzik çubuğu başta %50 olduğu için 0.1 duyulur, yani müzik arka planda kalır. Unity'de `Station Music` nesnesine tıklayıp değiştirebilirsin.
- `fadeSeconds = 2f` Müziğin kaç saniyede açılıp kapandığı.
- `Mathf.MoveTowards(...)` Sesi bir anda değil, azar azar değiştirir.
- `source.Pause()` Durdurmak yerine duraklatır, bu yüzden müzik kaldığı yerden sürer.
- `Chords` ve `Tune` (`WaitingMusic` içinde) Akorlar ve melodi. Sayılar piyano tuşlarıdır, 60 orta do'dur.
- `(first + i) % sound.Length` Sondaki notaların uzantısı başa eklenir, böylece tekrar ederken kesilmez.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `Music_PlaysAtStationsAndGoesOnAtTheNextOne` | İstasyonda kısık çalıyor, yolda susuyor, kaldığı yerden devam ediyor |
| `Music_IsQuietWhenTheGameIsLost` | Oyun kaybedilince susuyor |
| `EverySound_IsLoudEnoughAndHasNoClickAtItsEnds` | Dosya sessiz değil, başa dönerken çıtlamıyor |
