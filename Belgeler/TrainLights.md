# TrainLights

- Kod: `Assets/_Project/Scripts/Runtime/TrainLights.cs`
- Test: `Assets/_Project/Tests/PlayMode/WorldSceneTests.cs`

## Ne işe yarar?

Hava kararınca trenin ışıklarını yakar, aydınlanınca kapatır:

- Öndeki kabinin farı rayı aydınlatır. Dönüşte öteki kabin öne geçtiği için onun farı yanar.
- Vagonların içinde lamba yanar.
- Camlar ve küçük farlar parlar.

## Dikkat edilecek satırlar

- `on && !journey.IsReturning` Hava karanlıksa ve tren Sahil'e gidiyorsa ön far yanar. Dönüşte arkadaki yanar.
- `SetPropertyBlock(_properties)` Yalnızca bu nesnelerin rengini değiştirir. Projedeki malzeme dosyasına dokunmaz.
- `if (_isOn == on) return;` Durum değişmediyse aynı işi tekrar yapmaz.
