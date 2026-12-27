# DestinationSign

- Kod: `Assets/_Project/Scripts/Runtime/DestinationSign.cs`
- Test: `Assets/_Project/Tests/PlayMode/WorldSceneTests.cs`

## Ne işe yarar?

Her yolcu vagonunun iki dış yanında durak adını yazar. Sen seçene kadar "?" görünür, seçince seçtiğin durak yazılır ve yolcular ona göre biner. Tren yola çıkınca gerçekten gittiği durak yazılır.

## Dikkat edilecek satır

- `if (_isWritten && _shown == stop) return;` Durak değişmediyse yazıya dokunmaz. Her karede yeniden yazmak boşuna iş olurdu.
