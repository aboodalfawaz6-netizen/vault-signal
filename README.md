# Vault Signal

Yukarıdan bakışlı, 2D gizlilik-aksiyon oyunu. Yeraltı kasasına sız, çekirdekleri çal, tesis kilitlenmeden kaç.

**Unity 6.3 LTS** (6000.3.30f1) · URP 2D · Input System · C#

**Hazırlayanlar:** abdulatif favaz, Mert Erten

**Oynanış videosu (seslendirmeli, 2:42):** [Videoyu aç](Docs/VaultSignal_Oynanis_Videosu_Seslendirmeli.mp4)

![Ana menü](Docs/menu.jpg)

| Düşman görüşü ve yolu (F1) | Ekip hâlinde saldırı | Drone nişan alıyor |
|---|---|---|
| ![Düşman görüşü](Docs/dusman-gorusu.jpg) | ![Ekip](Docs/ekip.jpg) | ![Drone](Docs/drone.jpg) |

| Sektör 3: Laboratuvar | Sektör 4: Ana Kasa |
|---|---|
| ![Laboratuvar](Docs/sektor-3.jpg) | ![Ana Kasa](Docs/sektor-4.jpg) |

| Sessiz etkisizleştirme | EMP | Zafer |
|---|---|---|
| ![Etkisizleştirme](Docs/etkisizlestirme.jpg) | ![EMP](Docs/emp.jpg) | ![Zafer](Docs/zafer.jpg) |

Sunumda gösterilecek özellikler ve olası sorular: [SUNUM.md](SUNUM.md)

## Çalıştırma

**Oyun:** `Builds/Windows/VaultSignal.exe` dosyasını aç. Klasörün tamamı gereklidir; `.exe` tek başına çalışmaz. Kurulum gerekmez. `Builds/` klasörü GitHub deposunda yoktur, teslim ZIP'inin içindedir.

**Yavaş bilgisayarda:** Ayarlar → Görüntü kalitesi → Düşük. Işık gölgelerini kapatır, en büyük kazancı bu sağlar.

**Unity'de:** Projeyi 6000.3.30f1 ile aç, `Assets/_Project/Scenes/MainMenu` sahnesini aç, Play'e bas. İlk açılışta Unity paketleri indirir, bu yüzden internet gerekir.

**Yeniden build almak için:** File → Build Profiles → Windows → Build.

## Kontroller

| İşlem | Klavye / Fare | Gamepad |
|---|---|---|
| Hareket | WASD / Ok tuşları | Sol çubuk |
| Sız (sessiz yürü) | Shift | LT |
| Dash | Boşluk | A |
| Saldır / arkadan etkisizleştir | J / Sol tık | X |
| Etkileşim | E | Y |
| EMP | Q | RB |
| Ses yemi | F / Sağ tık | LB |
| Duraklat | Esc | Start |
| Yapay zekâ görünümü | F1 | Select |

## Oynanış

1. Muhafızların görüş konisinden ve lamba ışığından uzak dur. Karanlıkta daha yavaş fark edilirsin.
2. Koşarsan ses çıkar. Mavi halka sesin nereye ulaştığını gösterir; Shift ile sızmak sessizdir.
3. Şalteri bul, kapıyı aç, sektördeki bütün çekirdekleri topla. Yerleri her oyunda değişir.
4. Çıkışa ulaş, sıradaki sektör açılır. Sektör 4'te son çekirdek alınınca tesis kilitlenir ve geri sayım başlar.

**Kaybetme:** canın biterse veya geri sayım dolarsa. **Kazanma:** Sektör 4'ün tahliye noktasına ulaşırsan. Sonunda süre, alarm, hasar ve gizli veriye göre puan ve S–D arası derece alırsın.

| Sektör | Düşman | Yeni zorluk |
|---|---:|---|
| 1 – Depo Katı | 4 | Siper, şalter ve kapıyı öğretir |
| 2 – Güvenlik Katı | 5 | Dar koridorlar, kesişen devriyeler, iki lazer |
| 3 – Laboratuvar | 6 | Üç drone, lazerli oda girişleri; her odanın ikinci bir yolu var |
| 4 – Ana Kasa | 7 | İki şalter, iki kapı, üç lazer; sonunda kilitlenme ve kaçış |

| Zorluk | Can | EMP | Ses yemi | Kaçış süresi | Muhafızlar |
|---|---:|---:|---:|---:|---|
| Çaylak | 7 | 3 | 3 | 75 sn | Yavaş fark eder, yavaş koşar |
| Ajan | 5 | 2 | 2 | 55 sn | Dengeli |
| Hayalet | 3 | 1 | 1 | 42 sn | Hızlı fark eder, hızlı koşar |

## Rubrik eşleştirmesi

| Kriter | Puan | Nasıl karşılandı | Nerede |
|---|---:|---|---|
| **NPC yapay zekâsı** | 25 | Warden 5 durumlu, Drone 6 durumlu (uyarı çizgisi, kaçış ve alarm dahil). Menzil, açı ve `Physics2D.Linecast` ile görüş. Kendi yazdığımız ızgara A*. Fark etme göstergesi, duyma, olasılık haritasıyla arama, ekip hâlinde kuşatma. Ayarlar ScriptableObject'te. | [WardenBrain](Assets/_Project/Scripts/AI/Warden/WardenBrain.cs), [SentinelBrain](Assets/_Project/Scripts/AI/Sentinel/SentinelBrain.cs), [VisionSensor](Assets/_Project/Scripts/AI/Perception/VisionSensor.cs), [EnemyAwareness](Assets/_Project/Scripts/AI/Perception/EnemyAwareness.cs), [AStarPathfinder](Assets/_Project/Scripts/AI/Pathfinding/AStarPathfinder.cs), [SuspicionMap](Assets/_Project/Scripts/AI/Squad/SuspicionMap.cs), [SquadCoordinator](Assets/_Project/Scripts/AI/Squad/SquadCoordinator.cs) |
| **Oyuncu hissi** | 15 | Yalnızca yeni Input System. Hızlanma/yavaşlama eğrisi, 0,15 sn dash buffer, hitstop, kamera sarsıntısı, ekranda kontrol ipuçları. | [PlayerInputReader](Assets/_Project/Scripts/Player/PlayerInputReader.cs), [PlayerMotor](Assets/_Project/Scripts/Player/PlayerMotor.cs), [InputBuffer](Assets/_Project/Scripts/Player/InputBuffer.cs), [TimeController](Assets/_Project/Scripts/Core/TimeController.cs), [CameraShake](Assets/_Project/Scripts/Feedback/CameraShake.cs) |
| **Oyun döngüsü** | 10 | MainMenu → Playing ⇄ Paused → Victory / GameOver → anında yeniden başlama. | [GameStateManager](Assets/_Project/Scripts/Core/GameStateManager.cs), [SceneLoader](Assets/_Project/Scripts/Core/SceneLoader.cs), [ExitZone](Assets/_Project/Scripts/Mission/ExitZone.cs), [LockdownDirector](Assets/_Project/Scripts/Mission/LockdownDirector.cs) |
| **Seviye tasarımı** | 10 | Dört Tilemap sektörü (ödev iki istiyor). Sektör 1 siperi yazısız, mimariyle öğretir. Sektör 2 daha dar ve zor: kesişen devriyeler, lazerler. Sektör 3 drone ağırlıklı laboratuvar. Sektör 4 iç içe halkalı kasa ve kilitlenme finali. | [Sector_01](Assets/_Project/Scenes/Sector_01.unity), [Sector_02](Assets/_Project/Scenes/Sector_02.unity), [Sector_03](Assets/_Project/Scenes/Sector_03.unity), [Sector_04](Assets/_Project/Scenes/Sector_04.unity), [BlobTile](Assets/_Project/Scripts/Level/BlobTile.cs) |
| **2D fizik ve etkileşim** | 8 | 7 özel layer ve çarpışma matrisi. Şalter/kapı, çekirdek, lazer, kırılabilir siper, EMP hücresi, gizli veri. | [Interactables](Assets/_Project/Scripts/Interactables), [PlayerInteractor](Assets/_Project/Scripts/Player/PlayerInteractor.cs), Project Settings → Physics 2D |
| **UI / HUD** | 8 | Can, çekirdek, alarm ve görünürlük event ile güncellenir. Zorluk seçimi, ayarlar, nasıl oynanır, duraklatma ve sonuç ekranları klavye ve gamepad ile gezilir. | [UI/Hud](Assets/_Project/Scripts/UI/Hud), [MenuScreens](Assets/_Project/Scripts/UI/MenuScreens.cs), [StatePanel](Assets/_Project/Scripts/UI/StatePanel.cs) |
| **Görsel ve animasyon** | 7 | Tek stilde özgün görseller, dinamik 2D ışık ve gölge, ıslak zemin, sis. Parçalı karakter iskeleti; Animator'da bekleme, yürüme, koşma, dash, saldırı, etkisizleştirme, etkileşim, darbe, sersemleme, zafer, ölüm. | [Animations](Assets/_Project/Art/Animations), [PlayerAnimator](Assets/_Project/Scripts/Animation/PlayerAnimator.cs), [Shaders](Assets/_Project/Art/Shaders) |
| **Ses** | 5 | Alarma göre katmanları değişen müzik, ortam sesi, yöne ve uzaklığa göre efektler. Müzik ve efekt düzeyi AudioMixer ile ayrı ayarlanır ve saklanır. | [AdaptiveMusic](Assets/_Project/Scripts/Audio/AdaptiveMusic.cs), [AudioManager](Assets/_Project/Scripts/Audio/AudioManager.cs), [VolumeSettings](Assets/_Project/Scripts/Audio/VolumeSettings.cs) |
| **Mimari** | 7 | Tek sorumluluklu 135 küçük script (en uzunu 144 satır), event'ler, arayüzler, ScriptableObject verisi. `Update` içinde `Find` / `GetComponent` yok. | [GameEvents](Assets/_Project/Scripts/Core/GameEvents.cs), [IDamageable](Assets/_Project/Scripts/Core/IDamageable.cs), [IDisruptable](Assets/_Project/Scripts/Core/IDisruptable.cs), [Data](Assets/_Project/Scripts/Data) |
| **Build ve README** | 5 | Windows build'i hata ve uyarı vermeden alındı ve çalıştırıldı. | `Builds/Windows/`, bu dosya |

## Algoritmalar

**Görüş** üç adımda kontrol edilir, ucuzdan pahalıya: menzil → açı → görüş hattı (ışın).

**Fark etme göstergesi** oyuncu görüldükçe dolar. Yakında ve ışıkta hızlı, uzakta, karanlıkta ve sızarken yavaş dolar. Yarısını geçince muhafız bakmaya gelir, dolunca kovalar.

**A\*** en ucuz kareyi seçerek ilerler (`f = g + h`). Çapraz adımda duvar köşesinden geçmez. Kapı açılınca veya siper kırılınca yalnızca o bölge yeniden taranır.

**Olasılık haritası** muhafızların "oyuncu nerede olabilir?" tahminidir:
1. İpucu gelen kare 1 olur.
2. Olasılık zamanla komşu karelere yayılır, çünkü oyuncu yürümüş olabilir.
3. Bakılıp boş bulunan kare 0 olur, kalanlar toplamı 1 yapacak kadar büyür (Bayes).

Her muhafız en olası boş bölgeyi kendine ayırır; böylece ekip alanı paylaşarak tarar.

**Kuşatma:** İlk muhafız doğrudan koşar, diğerleri 60° yandan dolaşır. Ayrılma kuralı (boids) üst üste binmelerini önler.

### Patrol Warden

```mermaid
stateDiagram-v2
    [*] --> Patrol
    Patrol --> Chase: oyuncuyu gördü
    Patrol --> Search: ses, alarm veya darbe
    Chase --> Attack: saldırı menzilinde
    Chase --> Search: gözden kaybetti
    Attack --> Chase: menzilden çıktı
    Search --> Chase: tekrar gördü
    Search --> Patrol: arama bitti
    Stunned --> Search: EMP bitti
    note right of Stunned: EMP her durumdan buraya geçirir
```

### Scanner Drone

```mermaid
stateDiagram-v2
    [*] --> Patrol
    Patrol --> Engage: oyuncuyu gördü
    Patrol --> Search: ses, alarm veya darbe
    Engage --> Telegraph: ateşe hazır
    Telegraph --> Engage: ateş etti
    Engage --> Search: gözden kaybetti
    Search --> Engage: tekrar gördü
    Search --> Patrol: arama bitti
    Flee --> Engage: kaçış bitti
    Stunned --> Search: EMP bitti
    note right of Flee
        Canı yarıya inince her durumdan
        geçilir (bir kez): alarm verir, kaçar
    end note
```

## Mimari

```mermaid
flowchart LR
    Input[PlayerInputReader] --> Player[Motor / Dash / Attack / Interactor]
    Player --> Events{{GameEvents}}
    AI[Warden / Drone] --> Events
    Mission[MissionTracker / ExitZone] --> Events
    Events --> State[GameStateManager]
    State --> Events
    Events --> UI[Hud / StatePanel]
    Events --> Audio[AudioManager / AdaptiveMusic]
    Events --> Feel[TimeController / CameraShake / PostFx]
```

Olayı üreten script, onu kimin dinlediğini bilmez. Her değerin de tek sahibi vardır:

| Değer | Yazan tek sınıf |
|---|---|
| Oyuncunun hızı | `PlayerMotor` |
| Düşmanın hızı | `PathFollower` |
| `Time.timeScale` | `TimeController` |
| Oyun durumu | `GameStateManager` |

### Klasörler

```text
Assets/
├── Settings/        Üç kalite düzeyinin URP ayarları
└── _Project/
    ├── Art/         Görsel, tile, animasyon, materyal, shader, yazı tipi
    ├── Audio/       Müzik, ortam, efektler, AudioMixer
    ├── Data/        ScriptableObject ayarları
    ├── Input/       GameControls.inputactions
    ├── Prefabs/     Player, Enemies, Combat, Interactables, Environment, Effects, Systems, UI
    ├── Scenes/      MainMenu, Sector_01 … Sector_04
    └── Scripts/     AI, Animation, Audio, Combat, Core, Data, Feedback, Interactables, Level, Mission, Player, UI
```

### Ayarlar nerede?

| Değiştirmek istediğin | Dosya (`Assets/_Project/Data/`) |
|---|---|
| Hız, dash, sızma, saldırı | `PlayerStats` |
| Warden görüşü, hızı, saldırısı, bağırması | `WardenStats` |
| Drone mesafesi, ateşi, kaçışı, alarmı | `SentinelStats` |
| EMP, ses yemi, etkisizleştirme | `GadgetStats` |
| Zorluk düzeyleri | `Difficulty_1`, `_2`, `_3` |
| Hitstop ve sarsıntı | `FeedbackSettings` |
| Ses dosyaları ve düzeyleri | `SoundLibrary` |

## Testler ve ölçümler

Test bilgisayarı: RTX 2060, 12 iş parçacığı, Windows 11. Ölçüm yeri Sektör 2'nin ortası, dikey eşitleme kapalı.

| Kalite (1920×1080) | Ortalama FPS |
|---|---:|
| Düşük | 287 |
| Orta | 180 |
| Yüksek | 164 |

2560×1440 kadar piksel işlenince (Yüksek) hız yaklaşık 140 FPS oldu. Bellek kullanımı yaklaşık 100 MB.

- [x] Windows build'i 0 hata, 0 uyarı
- [x] Build'de ana menüden zafere tam geçiş, kayıtta hata yok
- [x] 18 otomatik senaryo: fark edilme, ölüm, etkisizleştirme, EMP, ses yemi, sızma, arama, drone, dört sektörlük tam oyun, geri sayımla kaybetme, yeni sektörlerin devriyeleri, kapı ipucu, menüler, ekip, lazer ve siper, müzik, ekran oranları
- [x] 4:3, 16:10, 16:9 ve 21:9 ekran görüntüleri incelendi
- [x] Denge: gizlenmeden koşan bir bot Ajan zorluğunda Sektör 1 ve 2'de 3/3, Sektör 3'te 5/6, Sektör 4'te 6/6 kaybetti
- [x] Eski `Input` sınıfı kullanılmıyor
- [ ] Gerçek gamepad ile denendi (yalnızca sanal gamepad kullanıldı)
- [ ] Oynanış süresi bir insanla ölçüldü (hedef 5–10 dakika)
- [ ] Ses dengesi kulakla kontrol edildi (dosyalarda patlama olmadığı ölçüldü)
- [ ] Başka bir bilgisayarda denendi

## Bilinen sınırlar

- Oyun ortasında kayıt yok. Ayarlar ve en iyi puanlar saklanır.
- Can her sektörün başında yenilenir.
- macOS build'i alınmadı.

## Kaynaklar

- Görseller, animasyonlar, ses efektleri ve müzik bu proje için kodla üretildi.
- Yazı tipleri: Oswald (SIL Open Font License), Roboto (Apache License 2.0). Lisans metinleri `Assets/_Project/Art/Fonts/` klasöründe.
- Unity paketleri: URP, Input System, 2D Tilemap, 2D Tilemap Extras, uGUI / TextMesh Pro.
