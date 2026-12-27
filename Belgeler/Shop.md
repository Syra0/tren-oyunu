# Shop (dükkân ve para)

- Kod: `Assets/_Project/Scripts/Simulation/` altında `Shop.cs`, `Wallet.cs`, `TrainUpgrades.cs`, `ICommand.cs`, `BuyWagonCommand.cs`, `BuySpeedCommand.cs`
- Testler: `Assets/_Project/Tests/EditMode/ShopTests.cs`

## Ne işe yararlar?

- **Wallet**: Oyuncunun parası. Sıfırın altına düşemez.
- **TrainUpgrades**: Trenin vagon sayısı ve hız seviyesi.
- **ICommand**: Yapılabilen ve geri alınabilen bir iş: `Execute` yapar, `Undo` geri alır.
- **BuyWagonCommand, BuySpeedCommand**: Bir vagon ya da bir hız seviyesi alır.
- **Shop**: Fiyatları bilir, satar ve son alışı geri alır.

## Fiyatlar

| Ürün | İlk fiyat | Sonrakiler | En fazla |
|---|---|---|---|
| Vagon (8 koltuk) | 600 lira | Her alışta yarısı kadar artar: 900 | 4 vagon |
| Hız (+%25) | 400 lira | 600, 900, 1350 | 4 seviye |

Dükkân yalnızca tren istasyonda dururken, cevap vermeden önce açıktır.

## Örnek

```csharp
dukkan.TryBuyWagon();   // para yetiyorsa vagon alır ve true döner
dukkan.TryUndo();       // vagonu geri verir, 600 lira geri gelir
```

## Geri alma nasıl çalışır?

Her alış bir komut nesnesidir ve `ArrayStack` yığınına konur. Geri al deyince en üstteki, yani en son alınan çıkar ve `Undo` çağrılır. Buna Command deseni denir. Tren yola çıkınca yığın temizlenir, eski alışlar geri alınamaz.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `WithoutEnoughMoney_NothingIsSold` | Para yetmeyince satış yok |
| `BuyWagon_TakesTheMoneyAndTheNextOneCostsHalfMore` | Para azalıyor, koltuk artıyor, fiyat yükseliyor |
| `BuySpeed_MakesTheTrainFaster` | Tren hızlanıyor |
| `AtTheMost_NothingMoreIsSold` | Sınıra gelince satış duruyor |
| `Undo_TakesBackTheLastPurchaseFirst` | Son alış ilk geri alınıyor |
| `ClosedShop_SellsNothingAndForgetsWhatCouldBeUndone` | Kapalıyken satış ve geri alma yok |
| `Wallet_CannotPayMoreThanItHas` | Olmayan para harcanamıyor |
