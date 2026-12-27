# TrainView

- Kod: `Assets/_Project/Scripts/Runtime/TrainView.cs`
- Test: `Assets/_Project/Tests/PlayMode/WorldSceneTests.cs`

## Ne işe yarar?

Sürücü kabinlerini ve yolcu vagonlarını rayın üstüne, arka arkaya yerleştirir. Trenin nerede olduğuna karar vermez, `TrainJourney`'den okur.

Trenin iki ucunda da sürücü kabini var. Tren uç durakta dönmez, dönüşte öteki kabin öne geçer. Gerçek metrolar da böyle çalışır.

## Dikkat edilecek satırlar

- `front - (i + 1) * spacing` Her vagon bir öncekinin 4,5 birim arkasındadır. Virajda her biri kendi yerindeki yöne bakar, tren yılan gibi kıvrılır.
- `eastbound ? journey.LegProgress : 1f - journey.LegProgress` Batıya giderken yolu sondan başa okur.
- `ShowWagons()` Sahnede dört vagon hazır durur, yalnızca satın alınanlar gösterilir.
- `SpeedProfile.Ease(...)` Trenin yavaşça kalkıp yavaşça durmasını sağlar.
- `Quaternion.LookRotation(direction) * QuarterTurn` Vagonu yolun yönüne çevirir. Yokuşta burnu kalkar ama yana yatmaz.
- `transform.position = centre` Bu nesne hep trenin ortasındadır, kamera onu takip eder.
- `LateUpdate` Bütün `Update`'lerden sonra çalışır, yani saat ilerledikten sonra çizer.
