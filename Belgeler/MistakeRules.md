# MistakeRules

- Kod: `Assets/_Project/Scripts/Simulation/MistakeRules.cs`
- Testler: `Assets/_Project/Tests/EditMode/MistakeRulesTests.cs`, `TrainGameTests.cs` ve `Tests/PlayMode/WorldSceneTests.cs`

## Ne işe yarar?

Üst üste yapılan yanlış seçimleri sayar ve cezayı söyler. "Kaybettin!" ekranını [EndHud](EndHud.md) gösterir.

| Üst üste hata | Ne olur? |
|---|---|
| 1 | Yalnızca bilet parası geri verilir |
| 2 | Bilet parası + 50 lira ceza |
| 3 | Bilet parası + 150 lira ceza |
| 4 | Oyun kaybedilir |

Doğru seçim sayacı sıfırlar. Cüzdanda cezadan az para varsa kalan paranın hepsi gider, para eksiye düşmez.

## Örnek

```csharp
int ceza = kurallar.AddMistake();   // ilk hata: 0
ceza = kurallar.AddMistake();       // ikinci hata: 50
kurallar.Forgive();                 // doğru cevap, sayaç sıfır
```

## Dikkat edilecek satırlar

- `Fines = { 0, 50, 150, 0 }` Cezaları değiştirmek istersen yalnızca bu satırı değiştir. Sondaki 0 dördüncü hata içindir, orada oyun zaten biter.
- `Math.Min(Mistakes.AddMistake(), Wallet.Money)` (`TrainGame` içinde) Olmayan parayı kesmez.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `MistakesInARow_CostMoreAndMoreUntilTheGameIsLost` | Ceza artıyor, dördüncüde oyun bitiyor |
| `ARightAnswer_StartsTheCountAgain` | Doğru cevap sayacı sıfırlıyor |
| `SecondMistakeInARow_AlsoCostsAFine` | Para gerçekten 50, sonra 150 azalıyor |
| `Fine_TakesOnlyTheMoneyThatIsThere` | Para eksiye düşmüyor |
| `FourthMistakeInARow_LosesTheGame` | Kaybedince tren ve dükkân duruyor |
| `ARightAnswerBetweenMistakes_StartsTheCountAgain` | Araya doğru cevap girince oyun sürüyor |
| `SkippingAStop_IsNeitherRightNorWrong` | T ile geçilen durak hata sayılmıyor |
| `FourMistakesInARow_LoseTheGameAndTheButtonStartsANewOne` | Kaybetme ekranı açılıyor, düğme yeni oyun başlatıyor |
