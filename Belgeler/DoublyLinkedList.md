# DoublyLinkedList ve DLNode

- Kod: `Assets/_Project/Scripts/Collections/DoublyLinkedList.cs` ve `DLNode.cs`
- Testler: `Assets/_Project/Tests/EditMode/DoublyLinkedListTests.cs`

## Ne işe yarar?

Çift yönlü bağlı liste. Her öğe kendinden öncekini ve sonrakini bilir, tren vagonlarının birbirine bağlanması gibi. Oyunda trenin rotasını tutar: Merkez, Orman, Göl, Sahil.

`DLNode` listenin tek bir halkasıdır: bir değer (`Value`), öncesi (`Prev`) ve sonrası (`Next`).

## Örnek

```csharp
var rota = new DoublyLinkedList<string>();
rota.AddLast("Merkez");
rota.AddLast("Orman");
rota.AddLast("Sahil");

string ikinci = rota.Head.Next.Value;   // "Orman"
rota.Reverse();                         // Sahil, Orman, Merkez
```

## Metotlar

| Üye | Ne yapar | Süre |
|---|---|---|
| `Head`, `Tail` | İlk ve son halka. Liste boşsa `null`. | O(1) |
| `Count` | Öğe sayısı. | O(1) |
| `AddLast(value)` | Sona yeni halka ekler. | O(1) |
| `Reverse()` | Listeyi ters çevirir. Yeni bellek ayırmaz. | O(n) |

## Dikkat edilecek satırlar

- `(node.Prev, node.Next) = (node.Next, node.Prev);` Halkanın iki bağını yer değiştirir. Bütün halkalarda yapılınca liste ters döner.
- `node = node.Prev` Döngü ileri gitmek için `Prev` kullanır, çünkü bağlar az önce yer değiştirdi: `Prev` artık eski `Next`'tir.

## Testler neyi kontrol ediyor?

| Test | Kontrol |
|---|---|
| `NewList_IsEmpty` | Yeni liste boş |
| `AddLast_LinksItemsInBothDirections` | Halkalar iki yönde de doğru bağlanıyor |
| `Reverse_TurnsBothDirectionsAround` | Ters çevirince iki yön de doğru |
| `Reverse_OnEmptyList_LeavesItEmpty` | Boş liste ters çevrilince hata çıkmıyor |
