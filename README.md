# Vault Signal

Yukarıdan bakışlı, 2D gizlilik-aksiyon oyunu. Güvenlik tesisine sız, çekirdekleri çal, muhafızlara yakalanmadan tahliye noktasına ulaş.

**Unity 6.3 LTS** (6000.3.30f1) · URP 2D · Input System · C#

| Ana menü | Patrol Warden | Scanner Drone |
|---|---|---|
| ![Ana menü](Docs/menu.png) | ![Warden saldırısı](Docs/warden.png) | ![Drone görüş konisi](Docs/drone.png) |

## Çalıştırma

**Build:** `Builds/Windows/VaultSignal.exe` dosyasını aç. Klasörün tamamı gereklidir; `.exe` tek başına çalışmaz.

**Unity'de:** Projeyi 6000.3.30f1 ile aç, `Assets/_Project/Scenes/MainMenu` sahnesini aç, Play'e bas.

**Yeniden build almak için:** File → Build Profiles → Windows → Build. `Builds/` klasörü git'e eklenmez.

## Kontroller

| İşlem | Klavye / Fare | Gamepad |
|---|---|---|
| Hareket | WASD / Ok tuşları | Sol çubuk |
| Dash | Space | A |
| Saldırı | J / Sol tık | X |
| Etkileşim | E | Y |
| Duraklat | Esc | Start |
| Menüde gezinme / seçme | Ok tuşları / Enter | Sol çubuk / A |

## Oynanış

1. Muhafızların görüş konisinden kaç. Duvarlar ve siperler görüşü keser.
2. Şalteri bul (E), kilitli kapıyı aç.
3. Sektördeki tüm çekirdekleri topla. Çıkış karesi kırmızıdan yeşile döner.
4. Çıkışa ulaş. Sektör 1'den sonra Sektör 2 gelir, orası bitince kazanırsın.

Düşman rengi durumunu gösterir: kendi rengi = devriyede, sarı = arıyor, kırmızı = saldırıyor.

## Rubrik eşleştirmesi

| Kriter | Puan | Nasıl karşılandı | Nerede |
|---|---:|---|---|
| **NPC yapay zekâsı** | 25 | Warden 4 durumlu: Patrol, Chase, Attack, Search. Drone 5 durumlu: Patrol, Engage, Telegraph, Flee, Search. Menzil, açı ve `Physics2D.Linecast` ile görüş. Kendi yazdığımız ızgara A*. Tüm ayarlar ScriptableObject'te. | [WardenBrain](Assets/_Project/Scripts/AI/Warden/WardenBrain.cs), [SentinelBrain](Assets/_Project/Scripts/AI/Sentinel/SentinelBrain.cs), [VisionSensor](Assets/_Project/Scripts/AI/Perception/VisionSensor.cs), [AStarPathfinder](Assets/_Project/Scripts/AI/Pathfinding/AStarPathfinder.cs), [WardenStats](Assets/_Project/Data/WardenStats.asset), [SentinelStats](Assets/_Project/Data/SentinelStats.asset) |
| **Oyuncu hissi** | 15 | Yalnızca yeni Input System. Hızlanma/yavaşlama eğrisi, 0,15 sn dash buffer, hitstop, kamera sarsıntısı, ekranda kontrol ipuçları. | [PlayerInputReader](Assets/_Project/Scripts/Player/PlayerInputReader.cs), [PlayerMotor](Assets/_Project/Scripts/Player/PlayerMotor.cs), [InputBuffer](Assets/_Project/Scripts/Player/InputBuffer.cs), [TimeController](Assets/_Project/Scripts/Core/TimeController.cs), [CameraShake](Assets/_Project/Scripts/Feedback/CameraShake.cs) |
| **Oyun döngüsü** | 10 | MainMenu → Playing ⇄ Paused → Victory / GameOver → anında yeniden başlama. | [GameStateManager](Assets/_Project/Scripts/Core/GameStateManager.cs), [SceneLoader](Assets/_Project/Scripts/Core/SceneLoader.cs), [ExitZone](Assets/_Project/Scripts/Mission/ExitZone.cs) |
| **Seviye tasarımı** | 10 | İki Tilemap sektörü. Sektör 1 siperi yazısız, mimariyle öğretir. Sektör 2'de dar koridorlar, kesişen devriyeler, daha çok düşman ve lazer var. | [Sector_01](Assets/_Project/Scenes/Sector_01.unity), [Sector_02](Assets/_Project/Scenes/Sector_02.unity), [Rule Tile](Assets/_Project/Art/Tiles/Wall.asset) |
| **2D fizik ve etkileşim** | 8 | 7 özel layer ve çarpışma matrisi. Kapı/şalter, çekirdek, lazer ve kırılabilir siper. | [Interactables](Assets/_Project/Scripts/Interactables), [PlayerInteractor](Assets/_Project/Scripts/Player/PlayerInteractor.cs), Project Settings → Physics 2D |
| **UI / HUD** | 8 | Can, çekirdek, alarm ve etkileşim ipucu event ile güncellenir, `Update` kullanılmaz. Menüler klavye ve gamepad ile gezilir. | [HudView](Assets/_Project/Scripts/UI/HudView.cs), [StatePanel](Assets/_Project/Scripts/UI/StatePanel.cs), [AlertTracker](Assets/_Project/Scripts/AI/AlertTracker.cs) |
| **Görsel ve animasyon** | 7 | Tek stilde özgün görseller. Animator'da Idle, Run, Dash, Attack, Hit. Vuruş, ölüm, kırılma, toplama ve dash parçacıkları. | [Animations](Assets/_Project/Art/Animations), [PlayerAnimator](Assets/_Project/Scripts/Animation/PlayerAnimator.cs), [HitEffects](Assets/_Project/Scripts/Feedback/HitEffects.cs) |
| **Ses** | 5 | Döngülü müzik, 14 efekt. Müzik ve efekt düzeyi AudioMixer ile ayrı ayarlanır ve kaydedilir. | [AudioManager](Assets/_Project/Scripts/Audio/AudioManager.cs), [VolumeSettings](Assets/_Project/Scripts/Audio/VolumeSettings.cs), [VaultMixer](Assets/_Project/Audio/VaultMixer.mixer) |
| **Mimari** | 7 | Tek sorumluluklu küçük scriptler (en uzunu 139 satır), event'ler, arayüzler, ScriptableObject verisi. `Update` içinde `Find` / `GetComponent` yok. | [GameEvents](Assets/_Project/Scripts/Core/GameEvents.cs), [IDamageable](Assets/_Project/Scripts/Core/IDamageable.cs), [IInteractable](Assets/_Project/Scripts/Core/IInteractable.cs), [Data](Assets/_Project/Scripts/Data) |
| **Build ve README** | 5 | Windows build'i hata ve uyarı vermeden alındı ve çalıştırıldı. | `Builds/Windows/`, bu dosya |

## Yapay zekâ

### Patrol Warden

```mermaid
stateDiagram-v2
    [*] --> Patrol
    Patrol --> Chase: oyuncuyu gördü
    Patrol --> Search: alarm aldı veya vuruldu
    Chase --> Attack: saldırı menzilinde
    Chase --> Search: gözden kaybetti
    Attack --> Chase: menzilden çıktı
    Search --> Chase: tekrar gördü
    Search --> Patrol: arama bitti
```

### Scanner Drone

```mermaid
stateDiagram-v2
    [*] --> Patrol
    Patrol --> Engage: oyuncuyu gördü
    Patrol --> Search: alarm aldı veya vuruldu
    Engage --> Telegraph: ateşe hazır
    Telegraph --> Engage: ateş etti
    Engage --> Search: gözden kaybetti
    Search --> Engage: tekrar gördü
    Search --> Patrol: arama bitti
    Flee --> Engage: kaçış bitti
    note right of Flee
        Canı yarıya inince her durumdan
        geçilir (bir kez): alarm verir, kaçar
    end note
```

**Görüş** üç adımda kontrol edilir, ucuzdan pahalıya: menzil → açı → görüş hattı.

**A\*** en ucuz kareyi seçerek ilerler (`f = g + h`). Çapraz adımda duvar köşesinden geçmez. Kapı açılınca veya siper kırılınca yalnızca o bölge yeniden taranır.

## Mimari

```mermaid
flowchart LR
    Input[PlayerInputReader] --> Player[Motor / Dash / Attack / Interactor]
    Player --> Events{{GameEvents}}
    AI[Warden / Drone] --> Events
    Mission[MissionTracker / ExitZone] --> Events
    Events --> State[GameStateManager]
    State --> Events
    Events --> UI[HudView / StatePanel]
    Events --> Audio[AudioManager]
    Events --> Feel[TimeController / CameraShake]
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
Assets/_Project/
├── Art/         Sprite, tile, animasyon, materyal, yazı tipi
├── Audio/       Müzik, efektler, AudioMixer
├── Data/        ScriptableObject ayarları
├── Input/       GameControls.inputactions
├── Prefabs/     Player, Enemies, Combat, Interactables, Effects, Systems, UI
├── Scenes/      MainMenu, Sector_01, Sector_02, Sandbox (deneme sahnesi, build'de yok)
└── Scripts/     AI, Animation, Audio, Combat, Core, Data, Feedback, Interactables, Mission, Player, UI
```

### Ayarlar nerede?

| Değiştirmek istediğin | Dosya (`Assets/_Project/Data/`) |
|---|---|
| Hız, dash, buffer, can, saldırı | `PlayerStats` |
| Warden görüşü, hızı, saldırısı | `WardenStats` |
| Drone mesafesi, ateşi, kaçışı, alarmı | `SentinelStats` |
| Hitstop ve sarsıntı | `FeedbackSettings` |
| Ses dosyaları ve düzeyleri | `SoundLibrary` |

## Teslim kontrol listesi

- [x] Windows build'i 0 hata, 0 uyarı
- [x] Build'de ana menüden zafere tam geçiş, oyun kaydında hata yok
- [x] Ölünce yeniden başlama: can, zaman ve durum sıfırlanıyor
- [x] Menüler klavye ile ve sanal gamepad ile gezildi
- [x] Ses ayarı mixer'ı değiştiriyor ve kaydediliyor
- [x] Eski `Input` sınıfı kullanılmıyor
- [ ] Gerçek gamepad ile denendi
- [ ] Oynanış süresi ölçüldü (hedef 5–10 dakika)
- [ ] Ses düzeyleri kulakla kontrol edildi

## Bilinen sınırlar

- Kayıt sistemi yok; oyun kapanınca baştan başlanır. Yalnızca ses ayarı saklanır.
- Can her sektörün başında yenilenir.
- Müzik sahne değişince baştan başlar.
- macOS build'i alınmadı.

## Kaynaklar

- Görseller, ses efektleri ve müzik bu proje için kodla üretildi.
- Yazı tipi: Liberation Sans, SIL Open Font License ([lisans](Assets/TextMesh%20Pro/Fonts/LiberationSans%20-%20OFL.txt)).
- Unity paketleri: URP, Input System, 2D Tilemap, 2D Tilemap Extras, uGUI / TextMesh Pro.
