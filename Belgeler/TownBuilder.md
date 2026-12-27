# TownBuilder ve TownModels

- Kod: `Assets/_Project/Scripts/Editor/TownBuilder.cs` ve `TownModels.cs`

## Ne işe yararlar?

`TownModels` tek tek modelleri yapar: insan, apartman, ev, vinç, gemi, şemsiye, palmiye. `TownBuilder` bunları durakların çevresine yerleştirir.

| Durak | Metot | Çevresinde ne var |
|---|---|---|
| Merkez | `City` | Gökdelenler, sokaklar, en kalabalık istasyon |
| Orman | `Cabins` | Sık ağaçlar ve ahşap kulübeler |
| Dağ | `SmallTown` | Az katlı binalar ve evler, arkada dağlar |
| Göl | `Village` | Göl kenarında köy evleri, iskele, kayıklar |
| Liman | `Harbour` | Vinç, konteynerler, yük gemileri |
| Sahil | `Beach` | Oteller, kumsal, şemsiyeler, palmiyeler |

Yalnızca sahne kurulurken çalışırlar. Otomatik testleri yok, ekran görüntüsüyle kontrol edildiler.

## Dikkat edilecek satırlar

- `Scatter(9, ...)` İstasyonun yanındaki bir alanda rastgele boş yerler arar ve 9 bina koyar. Daha çok bina istersen bu sayıyı büyüt.
- `Crowd(26)` Peronda bekleyen insan sayısı.
- `CanStand(...)` Binaların birbirinin, rayın ya da suyun üstüne gelmesini önler.
- `new System.Random(11)` Hep aynı sayıyla başladığı için şehirler her kuruluşta aynı olur.
