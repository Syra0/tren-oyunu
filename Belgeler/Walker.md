# Walker

- Kod: `Assets/_Project/Scripts/Runtime/Walker.cs`

## Ne işe yarar?

İstasyonun arkasındaki bazı insanları zıplaya zıplaya ileri geri yürütür. Bacakları oynamaz. Otomatik testi yok.

Bu insanlar şimdilik yalnızca süs, trene binmiyorlar. Yolcular sonraki parçada gelecek.

## Dikkat edilecek satırlar

- `Mathf.Repeat(..., distance * 2f)` Gidiş ve dönüş yolunu tek bir döngü yapar. Yarısını geçince kişi geri döner.
- `Mathf.Abs(Mathf.Sin(...))` Sinüs dalgasının hep yukarıda kalan hali, yani art arda zıplamalar.
