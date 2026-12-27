# Station ve StationNames

- Kod: `Assets/_Project/Scripts/Simulation/Station.cs` ve `StationNames.cs`
- Test: `Assets/_Project/Tests/EditMode/RailMapTests.cs` içindeki `StationNames_UseTurkishLetters`

## Ne işe yararlar?

`Station` bir enum, yani sabit bir seçenek listesidir: Merkez, Orman, Dag, Gol, Liman, Sahil. Durakları yazı yerine bununla tutunca yanlış yazılan bir durak adı derlenmez.

`StationNames` durağın ekranda görünecek adını verir. Kodda `Dag` ve `Gol` yazıyoruz, oyuncu "Dağ" ve "Göl" görüyor.

## Örnek

```csharp
string ad = StationNames.Of(Station.Dag);   // "Dağ"
```
