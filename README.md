# Tren Oyunu

Unity ile yapılmış bir tren oyunu. Altı istasyon arasında yolcu taşır, her kilometreden para kazanır, treni yeni vagonlarla ve hızla geliştirirsin. Oyundaki veri yapıları ve sıralama yöntemleri hazır sınıflarla değil, elle yazılmıştır.

![Oyundan bir görüntü](Belgeler/Resimler/oyun.png)

**Amaç:** Oyun 08.00'de başlar. Saat 21.00 olmadan vagon sayısını ve hızı sona getir.

## Projeyi açmak

1. [Git LFS](https://git-lfs.com) kurulu olsun. Resimler ve sesler LFS'te durur, bu yüzden "Download ZIP" yerine `git clone` kullan.
2. Unity Hub'da **Add** ile bu klasörü seç. Unity sürümü: **6000.7.0f1**.
3. `Assets/_Project/Scenes/World.unity` sahnesini aç, Play'e bas ve ana menüde Oyna'ya tıkla.

Oyunu .exe olarak çıkarmak için Unity'de **Tren Oyunu > Oyunu Çıkar (.exe)** menüsü kullanılır.

## Tuşlar

| Tuş | Ne yapar |
|---|---|
| 1, 2, 3, 4 ya da fare | Sıradaki durağı seçer |
| Boşluk (basılı tut) | Yolda 2 kat hızlı gider |
| A, D ya da fareyle sürükleme | Kamerayı döndürür, C eski yerine getirir |
| M | Haritayı gösterir |
| L | Yoldayken yolcu listesini açar |
| Esc | Menüyü açar |

## Veri yapıları oyunda nerede?

| Oyunda görünen | Kod | Big-O |
|---|---|---|
| Dükkânda "Geri al" | [ArrayStack](Belgeler/ArrayStack.md) (yığın) | Ekleme amortize O(1), çıkarma O(1) |
| Peronda bekleyen yolcular | [RingQueue](Belgeler/RingQueue.md) (kuyruk) | Ekleme amortize O(1), çıkarma O(1) |
| Trenin rotası ve dönüşü | [DoublyLinkedList](Belgeler/DoublyLinkedList.md) (çift yönlü bağlı liste) | Sona ekleme O(1), ters çevirme O(n) |
| VIP yolcuların önce binmesi | [MinHeap](Belgeler/MinHeap.md) (öncelikli kuyruk) | Ekleme ve çıkarma O(log n) |
| 10 saniye geri sarma | [RingBuffer](Belgeler/RingBuffer.md) (halka tampon) | Kaydetme ve geri alma O(1) |
| Yolcu listesini sıralama | [Insertion, Merge ve Quick Sort](Belgeler/Sorting.md) | Neredeyse sıralıda O(n), O(n log n), ortalama O(n log n) |
| Bilet ücreti için en kısa yol | [Dijkstra](Belgeler/ShortestPath.md) | O(durak²) |
| Merkez'e en az kaç durak | [BFS](Belgeler/StopCounter.md) | O(durak²) |

## Klasörler

- `Assets/_Project/Scripts/Collections`: veri yapıları ve sıralama, saf C#
- `Assets/_Project/Scripts/Simulation`: oyunun kuralları, saf C#
- `Assets/_Project/Scripts/Runtime`: sahnedeki nesnelere takılan kodlar
- `Assets/_Project/Scripts/Editor`: sahneyi, modelleri ve sesleri kuran araçlar
- `Assets/_Project/Tests`: EditMode ve PlayMode testleri
- `Belgeler`: her sınıfın Türkçe açıklaması. Buradan başla: [kod rehberi](Belgeler/00-Genel-Bakis.md)

Hazır `Stack`, `Queue`, `LinkedList`, `PriorityQueue`, `List.Sort` ve `OrderBy` oyun kodunda yasaktır. `BannedApiTests` bunu denetler.

Testleri çalıştırmak için Unity'de **Window > General > Test Runner** penceresini aç. Hız ölçümü: [Performans.md](Belgeler/Performans.md)

## Git kuralları

- `main` dalına doğrudan gönderilmez. Her iş kendi dalında yapılır (`feature/...` ya da `fix/...`) ve pull request ile birleşir.
- Pull request'te test sonucu, Big-O notu ve Profiler görüntüsü olur.
- Bir dosyayı taşırken ya da silerken `.meta` dosyası da onunla gider.
- Sahne ve prefab birleştirmeleri için projeyi indirdikten sonra bir kez şunları çalıştır (yol Windows'taki varsayılan kuruluma göredir):

```
git lfs install
git config merge.unityyamlmerge.name "Unity SmartMerge"
git config merge.unityyamlmerge.driver "'C:/Program Files/Unity/Hub/Editor/6000.7.0f1/Editor/Data/Tools/UnityYAMLMerge.exe' merge -h -p --force --fallback none %O %B %A %A"
```
