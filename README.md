# IMDB Listesi - Pratik

Bu uygulama, **C#** dilinde `List<T>` ve LINQ kullanarak bir film listesi oluşturur, kullanıcıdan sınırsız sayıda film adı ve IMDB puanı alır ve belirli filtrelere göre listeler.

---

## 🎯 Amaç

* OOP mantığında `Film` sınıfı ile veri modellemek.
* `List<Film>` ile dinamik veri saklamak.
* Döngü ile kullanıcıdan veri almak.
* LINQ ile filtreleme yapmak.

---

## 🧠 Mantık Özeti

1. **Film Sınıfı**: `Isim` (string) ve `ImdbPuani` (double) property’leri içerir.
2. Kullanıcıdan film adı ve puanı alınır.
3. Kullanıcı yeni film eklemek isterse döngü başa döner.
4. Döngü bitince:

   * Tüm filmler listelenir.
   * IMDB puanı 4 ile 9 arasında olan filmler listelenir.
   * İsmi **'A'** harfi ile başlayan filmler listelenir.

---

## 🖨️ Örnek Konsol Diyaloğu

```
Film Adı: Avatar
IMDB Puanı: 7.8
Yeni bir film eklemek ister misiniz? (E/H): E
Film Adı: Titanic
IMDB Puanı: 7.9
Yeni bir film eklemek ister misiniz? (E/H): H

=== Tüm Filmler ===
Avatar - IMDB: 7.8
Titanic - IMDB: 7.9

=== IMDB Puanı 4 ile 9 Arasında Olanlar ===
Avatar - IMDB: 7.8
Titanic - IMDB: 7.9

=== İsmi 'A' ile Başlayan Filmler ===
Avatar - IMDB: 7.8
```

---

## 📌 Notlar

* LINQ sorguları (`Where`) ile kolayca filtreleme yapılır.
* `StartsWith` metodu ile isimlerin baş harfi kontrol edilir.
* Döngü kullanıcı "hayır" yanıtı verene kadar çalışır.

---

## 🔧 Genişletme Fikirleri

* Filmleri IMDB puanına göre sıralamak.
* Kullanıcıdan kaç film ekleyeceğini önceden sormak.
* Filmleri dosyaya kaydedip tekrar yüklemek.
