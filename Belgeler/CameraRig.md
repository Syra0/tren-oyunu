# CameraRig

- Kod: `Assets/_Project/Scripts/Runtime/CameraRig.cs`
- Testler: `Assets/_Project/Tests/PlayMode/CameraTests.cs`

## Ne işe yarar?

Kamera treni hafif yukarıdan takip eder. Oyuncu kamerayı trenin etrafında sağa sola döndürebilir. Yükseklik değişmez.

| Tuş | Ne yapar? |
|---|---|
| Fareyle sürükleme (sol ya da sağ tuş) | Kamerayı döndürür |
| A ve D ya da sol ve sağ ok | Kamerayı döndürür |
| C | Kamerayı eski yerine getirir |
| M | Bütün haritayı gösterir, bir daha basınca trene döner |

Haritada durakların adları ve trenin yerini gösteren kırmızı top da görünür. Harita açıkken kamera dönmez. [Menü](GameMenu.md) açıkken bu tuşlar çalışmaz.

## Dikkat edilecek satırlar

- `Quaternion.Euler(0f, _turn, 0f) * followOffset` Kameranın trene göre yerini yalnızca yatay olarak döndürür. Bu yüzden yukarı aşağı hareket yoktur.
- `Physics.SphereCast(...)` Trenden kameraya doğru görünmez bir top yollar. Arada bina ya da tepe varsa kamera trene yaklaşır, içine girmez. Binalardaki `BoxCollider` ve zemindeki `MeshCollider` bunun içindir.
- `IsPointerOverGameObject()` Bir düğmenin üstünde başlayan sürükleme kamerayı döndürmez.
- `Mathf.DeltaAngle(0f, _turn)` (`TurnBack` içinde) C'ye basınca kamera kısa yoldan döner, birkaç tur atmış olsan bile.
- `RenderSettings.fog = !show` Haritaya geçince sisi kapatır, yoksa uzaktan hiçbir şey görünmezdi.
- `[DefaultExecutionOrder(100)]` Kameranın trenden sonra çalışmasını sağlar.
- `1f - Mathf.Exp(-smoothing * Time.deltaTime)` Hareketin her bilgisayarda aynı yumuşaklıkta olmasını sağlar.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `Keys_TurnTheCameraAroundTheTrainButNotUpOrDown` | Tuşlar döndürüyor, yükseklik aynı kalıyor, C geri getiriyor |
| `DraggingWithTheMouse_TurnsTheCamera` | Sürükleme döndürüyor, yalnızca fareyi oynatmak döndürmüyor |
| `OnTheMap_TheCameraDoesNotTurn` | Haritada dönmüyor |
| `TurningAllTheWayRoundInTheCity_NeverGoesIntoABuilding` | Şehirde tam tur atınca binaya girmiyor |
