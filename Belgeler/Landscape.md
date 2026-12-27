# Landscape ve GroundBuilder

- Kod: `Assets/_Project/Scripts/Editor/Landscape.cs` ve `GroundBuilder.cs`

## Ne işe yararlar?

- **Landscape** zeminin şeklini hesaplar: "Şu noktada zemin ne kadar yüksek?" ve "Buraya ev konabilir mi?"
- **GroundBuilder** bu şekli Unity'nin çizeceği zemine çevirir ve boyar: çimen, kum, kaya, şehir sokakları.

İkisi de yalnızca sahne kurulurken çalışır. Otomatik testleri yok, ekran görüntüsüyle kontrol edildi.

## Yükseklik nasıl bulunuyor?

1. Zemin, yakınındaki rayın yüksekliğini alır. Dağ yolunda ray çıktıkça zemin de çıkar.
2. Raydan uzakta tepeler eklenir.
3. İstasyonların çevresi düzleştirilir.
4. Göl ve deniz olan yerler aşağı çekilir.

## Dikkat edilecek satırlar

- `1f / ((square + 0.5f) * ...)` Her ray noktasının ağırlığı. Yakın noktalar çok, uzak noktalar neredeyse hiç sayılmaz.
- `Smooth(...)` İki değer arasında yumuşak geçiş yapar. Zeminde basamak oluşmasını önler.
- `IsFree(...)` Suyun ve rayın üstüne, bir de kamerayla tren arasına bir şey konmasını önler.
