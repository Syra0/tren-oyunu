# Tren Oyunu: kod rehberi

Her sınıf kendi kod dosyasında durur ve bu klasörde kendi açıklama dosyası vardır.

| Kod dosyası (`Assets/_Project/` altında) | Ne işe yarar | Açıklaması |
|---|---|---|
| `Scripts/Collections/ArrayStack.cs` | Yığın: son giren ilk çıkar | [ArrayStack.md](ArrayStack.md) |
| `Scripts/Collections/RingQueue.cs` | Kuyruk: ilk giren ilk çıkar | [RingQueue.md](RingQueue.md) |
| `Scripts/Collections/MinHeap.cs` | Öncelikli sıra: VIP yolcular ve en kısa yol | [MinHeap.md](MinHeap.md) |
| `Scripts/Collections/DoublyLinkedList.cs, DLNode.cs` | Bağlı liste: trenin rotasını tutar | [DoublyLinkedList.md](DoublyLinkedList.md) |
| `Scripts/Collections/RingBuffer.cs` | Halka: son 10 saniyeyi hatırlar | [RingBuffer.md](RingBuffer.md) |
| `Scripts/Collections/Sorting.cs` | Üç sıralama yöntemi | [Sorting.md](Sorting.md) |
| `Scripts/Simulation/Station.cs, StationNames.cs` | Altı durak ve ekrandaki adları | [Station.md](Station.md) |
| `Scripts/Simulation/RailMap.cs` | Harita: hangi duraklar bağlı, kaç km | [RailMap.md](RailMap.md) |
| `Scripts/Simulation/Timetable.cs` | Her saatin rotası | [Timetable.md](Timetable.md) |
| `Scripts/Simulation/TrainJourney.cs` | Trenin yeri, durakları ve oyun saati | [TrainJourney.md](TrainJourney.md) |
| `Scripts/Simulation/TrainGame.cs, TripPhase.cs` | Oyunun kuralları ve sırası | [TrainGame.md](TrainGame.md) |
| `Scripts/Simulation/PassengerService.cs, Passenger.cs, TripResult.cs` | Yolcuların beklemesi, binmesi ve inmesi | [PassengerService.md](PassengerService.md) |
| `Scripts/Simulation/StopQuiz.cs` | Durak sorusunun dört seçeneği | [StopQuiz.md](StopQuiz.md) |
| `Scripts/Simulation/ShortestPath.cs` | En kısa yol (Dijkstra), bilet ücreti için | [ShortestPath.md](ShortestPath.md) |
| `Scripts/Simulation/StopCounter.cs` | En az kaç durak olduğu (BFS) | [StopCounter.md](StopCounter.md) |
| `Scripts/Simulation/TimeCompass.cs, JourneyMoment.cs`, `Scripts/Runtime/RewindHud.cs` | Yanlış seçimde zamanı geri sarma | [TimeCompass.md](TimeCompass.md) |
| `Scripts/Simulation/PassengerLog.cs, PassengerColumn.cs, PassengerState.cs, PassengerNames.cs`, `Scripts/Runtime/PassengerListHud.cs` | Sıralanabilen yolcu listesi | [PassengerLog.md](PassengerLog.md) |
| `Scripts/Simulation/Shop.cs, Wallet.cs, TrainUpgrades.cs, ICommand.cs, BuyWagonCommand.cs, BuySpeedCommand.cs` | Dükkân, para ve geri alma | [Shop.md](Shop.md) |
| `Scripts/Simulation/MistakeRules.cs` | Üst üste hatanın cezası | [MistakeRules.md](MistakeRules.md) |
| `Scripts/Simulation/SpeedProfile.cs` | Yavaşça kalkıp yavaşça durma | [SpeedProfile.md](SpeedProfile.md) |
| `Scripts/Simulation/DayCycle.cs`, `Scripts/Runtime/DayNight.cs` | Gece ve gündüz | [DayCycle.md](DayCycle.md) |
| `Scripts/Runtime/TrainLights.cs` | Trenin gece yanan ışıkları | [TrainLights.md](TrainLights.md) |
| `Scripts/Runtime/RailTrack.cs` | İki durak arasındaki kıvrımlı yol | [RailTrack.md](RailTrack.md) |
| `Scripts/Runtime/RailNetwork.cs, TrackView.cs, StationView.cs` | Sahnedeki rayları ve durakları koda bağlar | [RailNetwork.md](RailNetwork.md) |
| `Scripts/Runtime/TrainController.cs` | Treni oyun zamanıyla çalıştırır | [TrainController.md](TrainController.md) |
| `Scripts/Runtime/TrainView.cs` | Vagonları rayın üstüne yerleştirir | [TrainView.md](TrainView.md) |
| `Scripts/Runtime/DestinationSign.cs` | Vagonların yanındaki durak yazısı | [DestinationSign.md](DestinationSign.md) |
| `Scripts/Runtime/JourneyHud.cs` | Ekrandaki saat, sonraki durak ve Merkez'e uzaklık | [JourneyHud.md](JourneyHud.md) |
| `Scripts/Runtime/StopChoiceHud.cs, MoneyHud.cs, ShopHud.cs` | Seçenekler, para ve dükkân ekranı | [GameHud.md](GameHud.md) |
| `Scripts/Editor/HudKit.cs, HudIcons.cs`, `Scripts/Runtime/PipRow.cs, RouteLine.cs` | Ekranın renkleri, simgeleri ve parçaları | [HudKit.md](HudKit.md) |
| `Scripts/Runtime/GameMenu.cs, SettingsHud.cs, GameSettings.cs`, `Scripts/Editor/MenuBuilder.cs` | Ana menü, ses ayarları ve çıkış | [GameMenu.md](GameMenu.md) |
| `Scripts/Runtime/EndHud.cs` | Oyunun amacı ve bitiş ekranı | [EndHud.md](EndHud.md) |
| `Scripts/Runtime/GameSounds.cs, TrainSound.cs`, `Scripts/Editor/SoundBuilder.cs` | Oyunun sesleri | [GameSounds.md](GameSounds.md) |
| `Scripts/Runtime/StationMusic.cs`, `Scripts/Editor/WaitingMusic.cs` | İstasyondaki bekleme müziği | [StationMusic.md](StationMusic.md) |
| `Scripts/Runtime/PassengerCrowd.cs, PassengerView.cs` | Ekrandaki yolcular | [PassengerCrowd.md](PassengerCrowd.md) |
| `Scripts/Runtime/CameraRig.cs` | Dönen kamera ve M tuşuyla harita | [CameraRig.md](CameraRig.md) |
| `Scripts/Runtime/Walker.cs` | Zıplayarak yürüyen insanlar | [Walker.md](Walker.md) |
| `Scripts/Editor/Landscape.cs, GroundBuilder.cs` | Zemini, tepeleri ve suları yapar | [Landscape.md](Landscape.md) |
| `Scripts/Editor/TownBuilder.cs, TownModels.cs` | Şehirleri, köyü ve insanları yapar | [TownBuilder.md](TownBuilder.md) |
| `Scripts/Editor/GameBuilder.cs` | Oyunu .exe olarak çıkarır | [GameBuilder.md](GameBuilder.md) |
| `Scripts/Editor/` altındaki diğer 8 dosya | Sahneyi ve modelleri kurar | [SceneBuilder.md](SceneBuilder.md) |
| `Tests/PlayMode/WorldSceneTests.cs` | Oyunu oynatıp treni izleyen test | [WorldSceneTests.md](WorldSceneTests.md) |
| `Tests/EditMode/ArrayStackTests.cs` | ArrayStack'in 9 testi | [ArrayStack.md](ArrayStack.md) |
| `Tests/EditMode/RingQueueTests.cs` | RingQueue'nun 9 testi | [RingQueue.md](RingQueue.md) |
| `Scripts/Collections/Game.Collections.asmdef` | Koleksiyonları ayrı bir derleme yapar | Aşağıda |
| `Tests/EditMode/BannedApiTests.cs` | Yasak hazır koleksiyon ve sıralama var mı diye kodu tarar | [Sorting.md](Sorting.md) |
| `Tests/PlayMode/MenuTests.cs` | Menüyü, ayarları ve hızlanmayı dener | [GameMenu.md](GameMenu.md) |
| `Tests/PlayMode/RewindSceneTests.cs` | Geri sarmayı gerçek sahnede dener | [TimeCompass.md](TimeCompass.md) |
| Diğer `Tests/EditMode/*Tests.cs` dosyaları | Adını taşıdığı sınıfın testleri | O sınıfın dosyasında |
| Diğer `.asmdef` dosyaları | Her klasörü ayrı bir derleme yapar | Aşağıda |

## Oyunu çalıştırmak

`Assets/_Project/Scenes/World.unity` sahnesini aç ve Play'e bas, sonra ana menüde Oyna'ya tıkla. Esc menüyü açar. Tren yoldayken boşluk tuşunu basılı tutunca 2 kat hızlı gider. M tuşu haritayı gösterir. Kamerayı fareyle sürükleyerek ya da A ve D ile sağa sola döndürebilirsin, C eski yerine getirir. T tuşunu basılı tutunca zaman 20 kat hızlı akar ve tren cevap beklemeden boş gider. T yalnızca Unity içinde, test için çalışır. Oyuncular kullanamaz.

**Oyunun amacı:** Saat 21:00 olmadan vagon sayısını ve hızı sona getirmek. Oyun 08:00'de başlar, 21:00'de biter.

Üst üste iki yanlış seçimde 50, üçte 150 lira ceza kesilir, dördüncüde oyun kaybedilir.

Her durakta "Sıradaki durak hangisi?" sorusunu fareyle ya da 1, 2, 3, 4 tuşlarıyla cevapla. Rota yalnızca saat başında, Merkez'de görünür.

Yanlış seçersen tren kalkınca "Geri sar" düğmesi çıkar: 10 saniye içinde para verip (ilk sefer 40 lira) seçimini değiştirebilirsin. Yoldayken L tuşu yolcu listesini açar.

## Neden kendi koleksiyonlarımızı yazıyoruz?

Sunumun 7. sayfasındaki kurala göre C#'ın hazır `Stack`, `Queue`, `LinkedList` ve `PriorityQueue` sınıfları ile `List.Sort` ve `OrderBy` oyun kodunda yasak.

## asmdef dosyaları ne yapar?

Unity'ye hangi kodların birlikte derleneceğini söylerler.

- **Game.Collections**: `noEngineReferences: true` ayarı yüzünden bu klasördeki kod Unity'yi kullanamaz. Böylece çekirdek kod saf C# kalır.
- **Game.Simulation**: Oyunun kuralları. Bu da Unity'yi kullanamaz, yalnızca `Game.Collections`'a erişir.
- **Game.Runtime**: Sahnedeki nesnelere takılan kodlar. Kuralları `Game.Simulation`'dan okur ve ekranda gösterir.
- **Game.Editor**: Sahneyi kuran araçlar, yalnızca editörde vardır.
- **Game.Tests.PlayMode**: Oyunu gerçekten oynatan test.
- **Game.Tests.EditMode**: Yalnızca editörde derlenir, oyunun çıktısına girmez. Oyunun kodlarına ve Unity'nin test araçlarına erişir.

## Sık geçen terimler

- **`T` (generic)**: Sınıfın hangi türü saklayacağını kullanırken seçersin: `ArrayStack<int>` sayı, `ArrayStack<string>` metin saklar.
- **Kapasite**: Dizide ayrılmış yer sayısı. **Count** ise içeride gerçekten kaç öğe olduğudur.
- **O(1)**: Süre öğe sayısından bağımsızdır. **O(n)**: Süre öğe sayısıyla birlikte artar.
- **Amortize O(1)**: İşlem çoğu zaman O(1)'dir. Arada bir büyüme yüzünden O(n) olur, ama ortalaması O(1) kalır.
- **GC (çöp toplayıcı)**: Kullanılmayan belleği temizler. Oyun sırasında çok çalışırsa takılmaya yol açabilir, bu yüzden gereksiz bellek ayırmıyoruz.

## Hız ölçümü

Profiler sonuçları [Performans.md](Performans.md) dosyasında.

## Testleri çalıştırmak

Unity'de Window menüsünden Test Runner'ı aç, EditMode sekmesinde Run All'a bas. PlayMode sekmesindeki test oyunu oynattığı için daha uzun sürer.
