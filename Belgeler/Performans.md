# Hız ölçümü (Profiler)

Unity'nin Profiler penceresi, oyunun her karede ne kadar süre harcadığını ve ne kadar yeni bellek ayırdığını gösterir. Kare, ekranın bir kez çizilmesidir.

![Profiler penceresi](Resimler/profiler.png)

Ölçüm, Unity düzenleyicisinde tren iki durak arasında giderken art arda 315 karede yapıldı.

| Ölçülen | Sonuç |
|---|---|
| Oyunun bir karedeki süresi (PlayerLoop) | Ortalama 4,7 ms, en uzun 12,5 ms |
| 60 kare/saniye için sınır | 16,7 ms |
| Oyun kodunun `Update` metotlarında ayrılan bellek | 0 bayt |
| Oyun kodunun `LateUpdate` metotlarında ayrılan bellek | 315 karede toplam 74 bayt |

74 baytın tamamı `JourneyHud`'dan geliyor. Tren yeni bir durağı geçince "Merkez'e en az ... durak" yazısı bir kez yeniden yazılıyor. Diğer karelerde oyun kodu hiç bellek ayırmıyor.

Unity'nin kendisi ve ölçümü yapan test aracı da bellek ayırıyor. Bunlar tabloda yok. Resimdeki sayılara düzenleyicinin kendi işi de dahildir, bu yüzden tablodakinden büyüktür. .exe olarak çalışan oyun ayrıca ölçülmedi.
