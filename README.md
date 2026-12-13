<p align="center">
  <img src="docs/TemplateData/logo_renkalemun.png" alt="Renkalemun" width="520">
</p>

<h3 align="center">Renklerle saklambaç: Faber-Castell kalemleriyle boyan, ünlü tabloların içinde saklan!</h3>

<p align="center">
  <a href="https://mertdmrr.github.io/renkalemun/"><b>▶ Tarayıcıda oyna</b></a> · <a href="https://mertdmr.itch.io/renkalemun"><b>itch.io sayfası</b></a>
</p>

---

**Renkalemun**, Faber-Castell markası için hazırlanmış 2D bir Unity oyunlaştırma projesidir.
Oyuncu, bembeyaz bir manken olan **Renk**'i bir tablonun üzerine yerleştirir ve Faber-Castell
kuru boya, pastel boya, keçeli kalem ve sulu boyalarıyla tablonun renklerine boyar.
Süre bitince ya da "Hazırım!" denince müze bekçisi **Baykuş Bilge** büyüteciyle tabloyu arar.
Kamuflaj yeterince iyiyse Renk saklanmış olur ve bir sonraki tabloya geçilir; değilse
"Ebe seni yakaladı!"

Oyunlaştırma Final Projesi · **Mert Demir** · 2506127004

## Ekran görüntüleri

| Ana menü | Galeri (bölüm seçimi) |
|---|---|
| ![Ana menü](Gorseller/1_ana_menu.jpg) | ![Galeri](Gorseller/2_galeri_bolum_secimi.jpg) |
| **Yeni rozet kutlaması** | **Sonuç ekranı** |
| ![Rozet](Gorseller/5_yeni_rozet_kutlamasi.jpg) | ![Sonuç](Gorseller/6_sonuc_ekrani_6_rozet.jpg) |

## Nasıl oynanır?

1. **Saklan:** Renk'i tablodaki bir renk alanına sürükle. 1-6 tuşlarıyla poz seç, Q / E ile döndür, F ile aynala.
2. **Boya:** 1-6 ile araç seç (kuru boya, pastel, keçeli kalem, sulu boya, silgi, damlalık). Faber-Castell kutusundan rengini al, Boşluk tuşu ile tablodan renk örnekle. Z geri al, Y ileri al, fare tekerleği büyüteç.
3. **Gizlen:** "Hazırım!" de. Baykuş Bilge renk uyumuna, uzaktan görünüme ve kenarlara bakar. Hedef yüzdeyi geçersen saklandın!

## Oyunlaştırma öğeleri

- **Puan:** kamuflaj puanı + bölüm zorluk bonusu + süre bonusu + zor bölgede saklanma bonusu
- **9 rozet:** İlk Fırça, Usta Ressam, Hızlı Fırça, Damlalıksız, Göz Önünde, Üç Yıldız, Galeri Gezgini, Müze Şampiyonu, Görev Avcısı
- **Liderlik tablosu:** en iyi 5 oyuncu (Ziyaretçi Defteri), birden fazla oyuncu profili
- **10 bölüm:** kolaydan zora, Renkli Köy ısınma turu + Mondrian, Monet, Van Gogh, Hokusai, Osman Hamdi Bey, Seurat, Klimt, Kandinsky
- **Günün görevi**, yıldızlar (1-3), ısı haritasıyla geri bildirim
- **Hikaye:** 3 sekans (Renksiz Manken, Ünlü Tablolar Galerisi, Renk Ustası)
- Ana menü, bölüm seçimi, oyun, duraklatma ve sonuç ekranları; müzik ve ses efektleri, ses aç/kapa ve ses seviyesi

## Belgeler

- Oyun Tasarım Belgesi (GDD): [PDF](Belgeler/Renkalemun_GDD.pdf) · [Word](Belgeler/Renkalemun_GDD.docx)
- Tanıtım videosu: [Renkalemun_Tanitim_Videosu.mp4](Belgeler/Renkalemun_Tanitim_Videosu.mp4)
- Kullanılan kaynakların listesi: [Kaynak_Listesi.txt](Belgeler/Kaynak_Listesi.txt)

## Projeyi açmak

- Unity **6000.2.11f1** (Unity 6.2), 2D, Input System
- `Assets/_Renkalemun/Scenes/MainMenu.unity` sahnesini aç ve Play'e bas
- Her bölümün kendi sahnesi var: `Assets/_Renkalemun/Scenes/Bolumler/`
- Proje rehberi (klasörler, sahneler, ayarlar): `Assets/_Renkalemun/BENIOKU.txt`
- Oyun ayarları: `Resources/OyunAyarlari`, görseller ve sesler: `Resources/VarlikKutuphanesi`

## Klasörler

```
Assets/_Renkalemun/
  Art/        tablolar, karakter, menü ve arayüz görselleri, yazı tipleri
  Audio/      müzikler ve ses efektleri
  Data/       bölüm verileri (LevelData) ve hikaye sekansları
  Prefabs/UI/ yükleme ekranı, hikaye oynatıcı, bölüm/rozet kartları
  Resources/  oyun ayarları, varlık kütüphanesi, bölüm listesi
  Scenes/     MainMenu, Game (şablon), Bolumler/Bolum01..Bolum10
  Scripts/    Core, Data, Gameplay, UI, Editor, Tools (tanıtım videosu kayıt aracı)
Assets/WebGLTemplates/Renkalemun/  oynanabilir web sayfasının tasarımı
docs/         WebGL build (GitHub Pages bu klasörden yayınlanır)
Belgeler/     GDD (PDF, Word), tanıtım videosu ve kaynak listesi
```

## Kaynaklar

- Tablolar: Wikimedia Commons (kamu malı, telif süresi dolmuş eserler)
- Müzikler bu proje için bestelendi; çalgı sesleri: GeneralUser GS SoundFont (S. Christian Collins)
- Yazı tipleri: Nunito, Baloo 2, Playfair Display (SIL Open Font License)
- Karakter, menü, hikaye çizimleri ve ses efektleri bu proje için kodla üretildi
- Faber-Castell adı ve logosu yalnızca eğitim amaçlı kullanılmıştır
- Oyun fikri Meccha Chameleon'dan esinlenmiştir
