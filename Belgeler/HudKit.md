# HudKit, HudIcons, PipRow ve RouteLine

- Kod: `Assets/_Project/Scripts/Editor/HudKit.cs`, `HudIcons.cs` ve `Scripts/Runtime/PipRow.cs`, `RouteLine.cs`
- Resimler: `Assets/_Project/Art/Hud/`
- Testler: `Assets/_Project/Tests/PlayMode/HudTests.cs`

## Ne işe yararlar?

- **HudKit** ekranın ortak parçalarını yapar: panel, düğme, simge, yazı. Renklerin hepsi buradadır: lacivert ve krem durak tabelalarından, kırmızı trenin çizgisinden gelir.
- **HudIcons** yuvarlak köşeli paneli ve simgeleri (para, yolcu, vagon, hız, uyarı, geri al) kodla çizer. İnternetten alınmış resim yoktur.
- **PipRow** küçük lambalarla sayı gösterir. Örnek: 4 vagondan 3'ü varsa 3 lamba yanar.
- **RouteLine** rotayı metro haritası gibi çizer: bir çizgi, her durak için bir nokta ve ad.

`HudBuilder` bu parçaları ekrana yerleştirir.

## Dikkat edilecek satırlar

- `public static readonly Color Red = ...` Bir rengi değiştirmek istersen yalnızca `HudKit`'in başındaki satırı değiştir, sonra "Sahneyi Yeniden Kur" de.
- `importer.spriteBorder` Panel büyüyünce köşeleri bozulmaz, yalnızca ortası uzar.
- `Box(...)`, `Line(...)` Bir noktanın şekle uzaklığını söyler. Sıfırdan küçükse nokta şeklin içindedir ve boyanır.
- `pips[i].color = i < count ? on : off` İlk `count` lambayı yakar.
- `line.sizeDelta.x * used / (route.Count - 1)` Durakları çizgiye eşit aralıklarla dizer.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `Lamps_ShowWagonsAndSpeed` | Lambalar satın alınanları gösteriyor |
| `TheRoute_IsDrawnFromLeftToRight` | Duraklar doğru sırada, fazla durak yok |
| `EveryText_FitsIntoItsPlace` | Hiçbir yazı yerinden taşmıyor |
