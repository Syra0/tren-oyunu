# SpeedProfile

- Kod: `Assets/_Project/Scripts/Simulation/SpeedProfile.cs`
- Testler: `Assets/_Project/Tests/EditMode/SpeedProfileTests.cs`

## Ne işe yarar?

Tren duraktan yavaşça kalkar, hızlanır ve sonraki durağa yaklaşırken yavaşlar. Bu sınıf olmasaydı tren bir anda tam hızla fırlar, bir anda dururdu.

## Örnek

```csharp
float yol = SpeedProfile.Ease(0.02f, 0.15f);   // 0,02'den çok daha küçük: tren daha yeni kalkıyor
```

İlk sayı zamanın ne kadarının geçtiği, ikinci sayı yolculuğun ne kadarında hızlandığıdır. Sonuç, yolun ne kadarının gidildiğidir. Süresi O(1).

## Dikkat edilecek satırlar

- `progress * progress / ...` Hız düzgün artarken gidilen yol zamanın karesiyle büyür. Fizikteki `x = ½at²` formülüdür.
- `1f - Ease(1f - progress, ramp)` Yavaşlama, hızlanmanın aynadaki halidir. Ayrı formül yazmaya gerek kalmaz.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `Ease_KeepsStartMiddleAndEnd` | Baş, orta ve son yerinde kalıyor |
| `Ease_IsSlowAtBothEndsAndSteadyBetween` | Uçlarda yavaş, ortada sabit hızlı |
| `Ease_NeverGoesBackOrJumps` | Tren geri kaymıyor ve sıçramıyor |
