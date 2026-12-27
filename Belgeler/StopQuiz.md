# StopQuiz

- Kod: `Assets/_Project/Scripts/Simulation/StopQuiz.cs`
- Testler: `Assets/_Project/Tests/EditMode/StopQuizTests.cs`

## Ne işe yarar?

"Sıradaki durak hangisi?" sorusunun dört seçeneğini hazırlar: biri doğru, üçü yanlış. Trenin durduğu istasyon seçeneklerde çıkmaz.

## Örnek

```csharp
soru.Ask(Station.Orman, Station.Gol);   // Orman'dayız, doğru cevap Göl
Station ilkSecenek = soru.Option(0);
```

## Dikkat edilecek satırlar

- `Shuffle(1, count);` Önce yanlış duraklar karıştırılır, böylece hangi üçünün çıkacağı değişir.
- `Shuffle(0, OptionCount);` Sonra dört seçenek karıştırılır, böylece doğru cevap hep aynı yerde durmaz.
- `Shuffle` içindeki yöntemin adı Fisher-Yates. Her sıralama eşit olasılıklıdır, süresi O(n).

## Test

`Ask_GivesFourDifferentStationsWithTheRightOneAndWithoutThisOne`: 200 soruda dört farklı durak var, doğru cevap içlerinde, bulunduğumuz durak yok ve doğru cevap dört yerde de çıkabiliyor.
