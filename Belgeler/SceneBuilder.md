# SceneBuilder ve model kuran sınıflar

- Kod: `Assets/_Project/Scripts/Editor/` klasörü

## Ne işe yararlar?

Haritayı, istasyonları, treni, ağaçları ve kamerayı kodla kurup `Assets/_Project/Scenes/World.unity` sahnesine kaydederler. Yalnızca editörde çalışırlar, oyunun içinde yokturlar. Otomatik testleri yok, sonuç ekran görüntüsüyle ve oyun testiyle kontrol edildi.

| Sınıf | Görevi |
|---|---|
| `SceneBuilder` | Sahneyi baştan sona kurar. Durakların yerleri ve raylar burada yazar. |
| `Landscape`, `GroundBuilder` | Zemini yapar. Ayrı anlatılıyor: [Landscape.md](Landscape.md) |
| `TownBuilder`, `TownModels` | Şehirleri, köyü ve insanları yapar. Ayrı anlatılıyor: [TownBuilder.md](TownBuilder.md) |
| `TrainModels` | Sürücü kabinini ve yolcu vagonunu, yanındaki tabelayla birlikte yapar. |
| `PassengerBuilder` | Yolcu figürlerini hazırlar ve sahneye bağlar. |
| `HudBuilder` | Ekrandaki yazıları, seçenek düğmelerini ve dükkânı kurar. |
| `SceneryModels` | İstasyonu, ağacı ve dağı yapar. |
| `ModelKit` | Ortak araçlar: renkler, kutular, yazılar, prefab kaydetme. `Merge` bir modelin parçalarını tek şekilde birleştirir, böylece oyun hızlı çalışır. |
| `MeshFactory` | Basit şekilleri üretir: yuvarlak kenarlı kutu, piramit, kapsül, duvar, ray. |
| `FlatMesh` | Üçgenleri toplayıp Unity'nin çizebileceği bir şekle çevirir. |

## Yeniden kurmak

Menüde **Tren Oyunu > Sahneyi Yeniden Kur** var. Dikkat: World sahnesinde ve hazır modellerde elle yaptığın değişiklikler silinir. Önce sana sorar.

## Dikkat edilecek satırlar

- `Places` tablosu: durakların haritadaki yeri (X doğu, Y yükseklik, Z kuzey). Dağ 30, Göl -4 yükseklikte.
- `Waters` tablosu: göl, liman ve denizlerin yeri ile büyüklüğü.
- `new System.Random(6)` Hep aynı sayıyla başladığı için ağaçlar her kuruluşta aynı yere gelir.
- `IsAwayFromTowns(...)` Binaların arasına ve kameranın önüne ağaç dikilmesini önler.
