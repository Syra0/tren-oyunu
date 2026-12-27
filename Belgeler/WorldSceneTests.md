# WorldSceneTests

- Kod: `Assets/_Project/Tests/PlayMode/WorldSceneTests.cs`

## Ne işe yarar?

Gerçek sahneyi açar, oyunu 40 kat hızlı oynatır ve treni dört oyun saati boyunca izler. Her durakta cevap verir, her dördüncü cevap bilerek yanlıştır. Yaklaşık 20 saniye sürer. Şunları kontrol eder:

- Tren altı durağın hepsinde duruyor.
- Durunca trenin ortası tam istasyonun yerinde.
- Tren yokuşta ve virajda yana yatmıyor.
- Trenin ışıkları karanlıkta yanıyor, gün doğunca sönüyor. Far hep gidilen yönde yanıyor.
- Tabelalarda seçimden önce "?", sonra doğru yazı var.
- Yolda, binen her yolcu bir vagonda oturuyor.
- Doğru cevaplarda memnun, yanlışlarda kızgın yolcular iniyor ve para birikiyor.

Üçüncü test üst üste dört yanlış seçim yapar: oyun kaybediliyor ve "Yeniden başla" yeni oyun açıyor.

İkinci test dükkân düğmelerine basar: vagon ekleniyor, geri alınca vagon gidiyor ve para geri geliyor.

Test Runner'da PlayMode sekmesinden çalıştırılır.
