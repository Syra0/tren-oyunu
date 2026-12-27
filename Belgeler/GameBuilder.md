# GameBuilder (oyunu .exe olarak çıkarmak)

- Kod: `Assets/_Project/Scripts/Editor/GameBuilder.cs`

## Ne işe yarar?

Oyunu Unity olmadan açılan bir Windows programı yapar. Unity'de üst menüden **Tren Oyunu > Oyunu Çıkar (.exe)** seç. Program `Build/Tren Oyunu/` klasörüne ve `Build/Tren Oyunu.zip` dosyasına yazılır. Oyunda bir şey değiştirirsen bunu yeniden çalıştırman gerekir.

## Oyunu başkasına vermek

`Build/Tren Oyunu.zip` dosyasını ver. `Tren Oyunu.exe` tek başına yetmez, yanındaki dosyalar da gerekir ve zip'te hepsi vardır.

Oyun tam ekran açılır. Menüdeki Çıkış düğmesiyle kapanır.

## Dikkat edilecek satırlar

- `Pack()` Zip dosyasını her seferinde yeniden yapar. `DontShip` yazan klasör yalnızca hata aramak içindir, zip'e girmez.
- `scenes = new[] { Scene }` Programa yalnızca `World` sahnesi girer.
- `target = BuildTarget.StandaloneWindows64` 64 bit Windows için çıkarır.
- `throw new BuildFailedException(...)` Bir hata olursa sessizce geçmez, haber verir.

## Nasıl denendi?

Oyunun kendi kendini oynatan bir deneme kopyası Unity dışında çalıştırıldı: ana menü, ses ayarları, boşlukla hızlanma, Esc menüsü, soru, geri sarma, yolcu listesi, kaybetme ekranı ve Çıkış çalıştı. T tuşu orada bir şey yapmıyor.
