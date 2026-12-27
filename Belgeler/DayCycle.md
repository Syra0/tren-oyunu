# DayCycle ve DayNight

- Kod: `Assets/_Project/Scripts/Simulation/DayCycle.cs` ve `Assets/_Project/Scripts/Runtime/DayNight.cs`
- Testler: `Assets/_Project/Tests/EditMode/DayCycleTests.cs` ve `Assets/_Project/Tests/PlayMode/WorldSceneTests.cs`

## Ne işe yararlar?

- **DayCycle** saate bakıp havanın ne kadar aydınlık olduğunu söyler: 0 gece, 1 gündüz.
- **DayNight** bu sayıya göre güneşi, gökyüzünü ve sisi değiştirir.

| Saat | Hava |
|---|---|
| 08:00 - 09:00 | Gün doğuyor |
| 09:00 - 19:00 | Gündüz |
| 19:00 - 20:00 | Gün batıyor |
| 20:00 - 08:00 | Gece |

## Örnek

```csharp
float aydinlik = DayCycle.Daylight(8, 30);   // 0,5: gün doğuyor
bool karanlik = DayCycle.IsDark(21, 0);      // true
```

İkisinin de süresi O(1).

## Dikkat edilecek satırlar

- `risen - set` Sabah doğan güneşten akşam batan güneş çıkarılır. Gün ortasında 1 - 0 = 1, gece 1 - 1 = 0 olur.
- `Color.Lerp(...)` İki renk arasında geçiş yapar. Gökyüzü geceden turuncuya, turuncudan maviye döner.
- `if (time == _shownTime) return;` Renkleri yalnızca oyun dakikası değişince hesaplar.
- Gece güneş kapanmaz, zayıf ve mavi bir ışık olur. Ay ışığı gibi görünür ve ekran tamamen kararmaz.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `Daylight_FollowsTheClock` | Günün on farklı anında aydınlık doğru |
| `IsDark_AtNightOnly` | Yalnızca gece karanlık |
| `WorldSceneTests` | Oyunda gün doğunca güneş güçleniyor |
