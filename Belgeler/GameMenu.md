# GameMenu, SettingsHud ve GameSettings (ana menü ve ayarlar)

- Kod: `Assets/_Project/Scripts/Runtime/GameMenu.cs`, `SettingsHud.cs`, `GameSettings.cs`, `Scripts/Editor/MenuBuilder.cs`
- Testler: `Assets/_Project/Tests/PlayMode/MenuTests.cs`

## Oyunda ne yapar?

Oyun ana menüyle açılır: **Oyna**, **Ayarlar**, **Çıkış**. Arkada kamera trenin etrafında yavaşça döner. Oyun sırasında Esc'e basınca oyun durur ve aynı menü **Devam et**, **Ayarlar**, **Ana menüye dön**, **Çıkış** ile gelir. Esc'e bir daha basınca oyun sürer.

Ayarlarda üç ses çubuğu ve tam ekran düğmesi vardır:

| Ayar | Neyi değiştirir? |
|---|---|
| Genel ses | Bütün sesleri |
| Müzik | İstasyon müziğini, başta %50 |
| Tren ve efektler | Tren sesini, zili, kornayı ve diğer kısa sesleri |

Ses ayarları bilgisayarda saklanır, oyun kapanınca unutulmaz.

## Sınıflar

- **GameMenu**: Menüyü açar, kapatır ve düğmeleri çalıştırır.
- **SettingsHud**: Çubukları ve yüzdeleri gösterir.
- **GameSettings**: Ses değerlerini tutar ve saklar.
- **MenuBuilder**: Menüyü sahneye kurar. Renkler ve parçalar [HudKit](HudKit.md)'ten gelir, bu yüzden oyunun ekranıyla aynı görünür.

## Dikkat edilecek satırlar

- `controller.IsPaused = true` Menü açıkken tren ve saat durur, oyun tuşları çalışmaz.
- `PlayerPrefs.SetFloat(...)` Değeri bilgisayara yazar.
- `AudioListener.volume` Unity'de bütün seslerin ortak seviyesi.
- `private static bool _startsPlaying` `static` olduğu için sahne yeniden yüklenince silinmez. "Yeniden başla" menüyü bu sayede atlar.
- `#if UNITY_EDITOR` Unity içinde Çıkış yalnızca oyunu durdurur, Unity'yi kapatmaz.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `TheGame_WaitsBehindTheMainMenuUntilPlayIsClicked` | Oyna'ya basılana kadar oyun başlamıyor |
| `Esc_StopsTheTrainAndGoesOnAgain` | Esc treni durduruyor, ikinci Esc sürdürüyor |
| `WhilePaused_TheNumberKeysDoNotAnswer` | Menü açıkken sayı tuşları cevap vermiyor |
| `MainMenuButton_LeadsToANewGameBehindTheMainMenu` | Ana menüye dönünce yeni oyun hazır |
| `Sliders_ChangeTheSoundAndAreRemembered` | Çubuklar sesi değiştiriyor ve saklanıyor |
| `Space_MakesTheTrainFasterOnlyOnTheWay` | Boşluk treni 2 kat hızlandırıyor, yalnızca yolda |
