# RailNetwork, TrackView ve StationView

- Kod: `Assets/_Project/Scripts/Runtime/RailNetwork.cs`, `TrackView.cs`, `StationView.cs`
- Test: `Assets/_Project/Tests/PlayMode/WorldSceneTests.cs`

## Ne işe yararlar?

Sahnedeki nesneleri oyunun mantığına bağlarlar.

- **StationView**: Sahnedeki bir istasyonun hangi durak olduğunu söyler.
- **TrackView**: Sahnedeki bir rayın hangi iki durağı bağladığını söyler ve şeklini (`RailTrack`) verir.
- **RailNetwork**: Bütün rayları bilir. Trene "Orman'dan Göl'e giden ray hangisi?" sorusunun cevabını verir.

## Metotlar

| Üye | Ne yapar | Süre |
|---|---|---|
| `TrackView.Track` | Yolun şekli. İlk istendiğinde bir kez hesaplanır. | Sonraki okumalarda O(1) |
| `RailNetwork.Find(from, to, out eastbound)` | İki durak arasındaki rayı bulur. Ray yoksa hata verir. | O(ray sayısı) |

## Dikkat edilecek satırlar

- `out bool eastbound` Her ray batıdan doğuya tanımlı. Tren ters yöne gidiyorsa bu değer `false` olur.
- `_track ??= new RailTrack(...)` `??=` "daha önce yapılmadıysa yap" demektir.
