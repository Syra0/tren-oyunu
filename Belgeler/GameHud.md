# StopChoiceHud, MoneyHud ve ShopHud

- Kod: `Assets/_Project/Scripts/Runtime/` altında `StopChoiceHud.cs`, `MoneyHud.cs`, `ShopHud.cs`
- Test: `Assets/_Project/Tests/PlayMode/WorldSceneTests.cs` dükkân düğmelerini dener

## Ne işe yararlar?

- **StopChoiceHud**: Saat başında rotayı, durakta dört seçeneği gösterir. Fareyle ya da 1, 2, 3, 4 tuşlarıyla seçilir.
- **MoneyHud**: Parayı, yolcu sayısını, lambalarla vagonları, hızı ve üst üste hataları ve "16 yolcu bindi: +54 lira" gibi kısa mesajları gösterir.
- **ShopHud**: Dükkân penceresi. Yalnızca dükkân açıkken görünür. Paran yetmiyorsa düğme gri olur.

Hiçbiri kural bilmez. Kuralları `TrainGame`'den okur, düğmeye basılınca ona haber verir.

## Dikkat edilecek satırlar

- `int option = i;` Her düğme kendi numarasını saklar. Doğrudan `i` yazılsaydı döngü bitince hepsi aynı numarayı kullanırdı.
- `if (_shown == game.Phase) return;` Ekran yalnızca bir şey değişince yenilenir.
