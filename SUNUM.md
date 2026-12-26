# Sunum rehberi

## Gösterilecek özellikler

| # | Özellik | Nasıl gösterilir | Kod |
|---:|---|---|---|
| 1 | **Yapay zekânın içini gör (F1)** | Bir muhafızı şüphelendir, F1'e bas. Durum adı, A* yolu ve kırmızı olasılık haritası görünür. | `AiDebugView`, `SuspicionHeatView` |
| 2 | **Olasılık haritasıyla arama** | F1 açıkken saklan. Kırmızı alan yayılır, muhafızın baktığı kareler silinir. | `SuspicionMap`, `SearchState` |
| 3 | **Işık ve gölge oynanışı etkiler** | Lamba altına gir, HUD'daki "Görünürlük" dolar. Gölgeye geç, azalır. | `PlayerVisibility`, `EnemyAwareness` |
| 4 | **Ses oynanışı etkiler** | Koş, mavi halkaları göster. Shift ile sız, halkalar kaybolur. | `PlayerNoise`, `NoiseRings` |
| 5 | **Ekip hâlinde saldırı** | Sektör 2'de görün. Muhafız bağırır, yakındakiler gelir, ikincisi yandan dolaşır. | `ChaseState`, `SquadCoordinator`, `CrowdSpacing` |
| 6 | **Sessiz etkisizleştirme** | Arkadan yaklaş, işaret çıkınca J. Yerdeki muhafızı gören arkadaşı şüphelenir. | `StealthTakedown`, `FallenBody` |
| 7 | **EMP** | Q'ya bas. Lambalar, lazerler ve vizörler kapanır, ekran dalgalanır. | `EmpGadget`, `IDisruptable` |
| 8 | **Ses yemi** | F ile at. Muhafız rotasını bırakıp sese gider. | `DecoyLauncher`, `Decoy` |
| 9 | **Uyarlanan müzik** | Yakalan. Ritim bozulmadan davul katmanı girer, kurtulunca çıkar. | `AdaptiveMusic` |
| 10 | **Kilitlenme finali** | Sektör 4'te son çekirdeği al. Siren, kırmızı ışık ve geri sayım başlar. | `LockdownDirector` |
| 11 | **Dört farklı sektör** | Her sektör yeni bir zorluk getirir: siper, dar koridor, drone, iki kapılı kasa. | `ExitZone`, `Door`, `Switch` |
| 12 | **Tekrar oynanabilirlik** | Çekirdek yerleri değişir, üç zorluk, S–D derece ve rekor var. | `RandomSpot`, `DifficultySO`, `ScoreCalculator` |

## Beş dakikalık akış

1. Ana menüyü göster: arkada gerçek yapay zekâ devriye geziyor. Çaylak zorluğunu seç.
2. Sektör 1'de sızarak ilerle, ışık ve ses kuralını göster (3, 4).
3. Bir muhafızı arkadan etkisizleştir, başka birini ses yemiyle çek (6, 8).
4. F1'i aç, bir muhafızı şüphelendir ve haritayı anlat (1, 2). En etkileyici bölüm budur.
5. Bilerek yakalan: müzik, kovalama, EMP ile kaçış (5, 7, 9).
6. Unity'de `WardenStats` dosyasını aç, görüş açısını değiştir, Play'e bas. Kod değişmeden davranış değişir.

## Sorulabilecek sorular

**Neden NavMesh değil de kendi A\*'ınız?** Ödev bunu istiyor; harita da zaten karelerden oluşuyor. Her adımda `f = g + h` değeri en küçük kare seçilir. `g` buraya kadarki yol, `h` hedefe kalan tahmindir.

**Muhafız oyuncuyu nasıl görüyor?** Önce mesafe, sonra açı, en son ışın. Işın en pahalısı olduğu için sona bırakıldı.

**Neden hemen saldırmıyor?** Fark etme göstergesi dolmalı. Mesafe, ışık ve sızma bu hızı değiştirir.

**Olasılık haritası ne işe yarıyor?** Muhafız oyuncunun yerini bilmeden mantıklı arar. Bakılan yer sıfırlanır, geri kalan yerlerin ihtimali artar.

**Muhafızlar hile yapıyor mu?** Hayır, son gördükleri veya duydukları yeri bilirler. Tek istisna finaldir: kilitlenme sırasında oyuncunun yeri 9 saniyede bir bildirilir.

**Neden event kullandınız?** Canı değişen oyuncu, HUD'ın varlığını bilmez. HUD silinse oyun yine çalışır.

**ScriptableObject neden?** Sayılar kodun dışında durur. Denge ayarı için kod değişmez, iki düşman türü aynı kodu farklı veriyle kullanır.

**Aynı değeri iki script yazarsa?** Yazamaz; her değerin tek sahibi var. Örneğin duraklatma ve hitstop, zamanı yalnızca `TimeController` üzerinden değiştirir.

**Müzik geçişte neden bozulmuyor?** Üç katman aynı anda başlar ve hep çalar. Yalnızca ses yükseklikleri değişir.

## Sunumdan önce

- EXE'yi sunum yapacağın bilgisayarda bir kez aç. Yavaşsa kaliteyi Düşük yap.
- Ses düzeyini Ayarlar'dan dene.
- En az bir kez baştan sona oyna.
- `WardenBrain`, `SearchState`, `SuspicionMap`, `EnemyAwareness` ve `AStarPathfinder` dosyalarını oku. Sorular en çok buradan gelir.
