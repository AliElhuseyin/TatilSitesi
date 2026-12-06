# SAKARYA ÜNİVERSİTESİ
## BİLGİSAYAR VE BİLİŞİM BİLİMLERİ FAKÜLTESİ
## BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ

### BSM 211 VERİTABANI YÖNETİM SİSTEMLERİ PROJE RAPORU
**Proje Konusu:** Tatil Sitesi Yönetim Sistemi

- **Öğrenci Numarası:** B201210555
- **Öğrenci Adı Soyadı:** Ali Elhüseyin
- **E-Posta:** [ogrenci_mail@sakarya.edu.tr buraya yazılacak]
- **Şube:** 1A
- **Dönem:** 2026-2027 Güz Dönemi

---

## a) Uygulamanın Kısa Tanıtımı ve İş Kuralları

### Uygulamanın Kısa Tanıtımı
**Tatil Sitesi Yönetim Sistemi**, bir tatil sitesindeki dairelerin, aidatların, site sakinlerinin (aile reisleri ve misafirler), sosyal tesislerin (havuz, fitness, restoran), ödemelerin, tesis kullanımlarının, rezervasyonların, personel ve bakım/servis süreçlerinin **PostgreSQL** veritabanı üzerinde yönetilmesini sağlayan bir C# Windows Forms masaüstü uygulamasıdır. Proje **Database-First** yaklaşımıyla tasarlanmış olup `Npgsql` sürücüsü üzerinden veritabanı ile doğrudan haberleşmektedir.

### İş Kuralları
1. Bir sitede birden fazla **Daire** bulunur; aynı blokta aynı daire numarası tekrar edemez (`UNIQUE (Blok, No)`).
2. Her daireye dönemlik birden fazla **Aidat** borcu tanımlanabilir; bir aidat yalnızca bir daireye aittir (`1:N`).
3. Bir dairede birden fazla **Oturan** bulunabilir; her oturan bir daireye bağlıdır (`1:N`).
4. **Oturan** üst varlığından **AileReisi** ve **Misafir** alt varlıkları **kalıtım (genelleme)** ile türetilmiştir (paylaşımlı PK/FK `1:1`).
5. **Mekan** üst varlığından **Havuz** ve **Fitness** alt varlıkları **kalıtım (genelleme)** ile türetilmiştir (paylaşımlı PK/FK `1:1`).
6. Ödenmemiş aidat borcu bulunan bir dairenin aile reisi **Havuz** veya **Fitness** kullanımında borç uyarısı alır ve kullanım kaydı `"Borç Nedeniyle Kullandırılmadı"` olarak işlenir; misafirler tesisleri kullanabilir.
7. Bir oturan birden fazla **Ödeme** yapabilir (`1:N`). Aidat tipinde ödeme yapıldığında ilgili dairenin ödenmemiş aidatları otomatik kapatılır ve her ödeme **OdemeLog** tablosuna tetikleyici ile kaydedilir.
8. Ödenmemiş aidat borcu bulunan bir daireye bağlı oturanın silinmesine tetikleyici tarafından izin verilmez.
9. Bir **Havuz** için yapılan **Rezervasyon** taleplerinde toplam kişi sayısı havuz kapasitesini aşarsa rezervasyon otomatik `'Reddedildi'`, aşmazsa `'Onaylandı'` durumuna getirilir.
10. Aidat eklendiğinde, güncellendiğinde veya silindiğinde ilgili dairedeki aile reisinin toplam `Borc` tutarı tetikleyici ile otomatik güncellenir.
11. Her mekan için birden fazla **Bakım** kaydı (`1:N`), her **Personel** ve **Oturan** için birden fazla **Servis** kaydı (`1:N`) oluşturulabilir.

---

## b) Varlık Bağıntı Modeli (Crow's Foot, Kalıtım) ve İlişkisel Şema

### Varlık Bağıntı Diyagramı
> **Not:** `Diyagram/ER_Diyagrami_CrowsFoot.drawio` dosyasını [https://app.diagrams.net](https://app.diagrams.net) adresinde açıp **File -> Export as -> PNG** diyerek dışa aktar ve görüntüyü raporun bu bölümüne ekle.

### İlişkisel Şema (Metinsel Gösterim — 16 Tablo)
*(Altı çizili / **PK** birincil anahtar, **FK** yabancı anahtardır.)*

1. **Daire** (**PK** `DaireID`, `Blok`, `No`, `Kat`)
2. **Aidat** (**PK** `AidatID`, **FK** `DaireID` → `Daire.DaireID`, `Donem`, `Tutar`, `OdenmeDurumu`, `OdenmeTarihi`)
3. **Oturan** (**PK** `OturanID`, `Ad`, `Soyad`, `Telefon`, `Tip`, **FK** `DaireID` → `Daire.DaireID`)
4. **AileReisi** (**PK, FK** `OturanID` → `Oturan.OturanID`, `AileNo`, `Borc`)  *(Oturan'dan Kalıtım)*
5. **Misafir** (**PK, FK** `OturanID` → `Oturan.OturanID`, `GelisTarihi`, `GidisTarihi`)  *(Oturan'dan Kalıtım)*
6. **Mekan** (**PK** `MekanID`, `Ad`, `Tip`)
7. **Fitness** (**PK, FK** `MekanID` → `Mekan.MekanID`, `Aciklama`, `AletSayisi`)  *(Mekan'dan Kalıtım)*
8. **Havuz** (**PK, FK** `MekanID` → `Mekan.MekanID`, `Kapasite`, `DerinlikCm`)  *(Mekan'dan Kalıtım)*
9. **FitnessKullanim** (**PK** `KullanimID`, **FK** `MekanID` → `Fitness.MekanID`, **FK** `OturanID` → `Oturan.OturanID`, `Tarih`, `SureDakika`, `Durum`)
10. **HavuzKullanim** (**PK** `KullanimID`, **FK** `MekanID` → `Havuz.MekanID`, **FK** `OturanID` → `Oturan.OturanID`, `Tarih`, `SureDakika`, `Durum`)
11. **Odeme** (**PK** `OdemeID`, **FK** `OturanID` → `Oturan.OturanID`, `Tutar`, `Tarih`, `Tip`)
12. **OdemeLog** (**PK** `LogID`, `OdemeID`, `OturanID`, `Tutar`, `Tarih`, `Aciklama`)
13. **Rezervasyon** (**PK** `RezervasyonID`, **FK** `OturanID` → `Oturan.OturanID`, **FK** `MekanID` → `Mekan.MekanID`, `Baslangic`, `Bitis`, `KisiSayisi`, `Durum`)
14. **Personel** (**PK** `PersonelID`, `Ad`, `Soyad`, `Gorev`)
15. **Bakim** (**PK** `BakimID`, **FK** `MekanID` → `Mekan.MekanID`, `Aciklama`, `Baslangic`, `Bitis`)
16. **Servis** (**PK** `ServisID`, **FK** `OturanID` → `Oturan.OturanID`, **FK** `PersonelID` → `Personel.PersonelID`, `Tarih`, `Aciklama`)

---

## c) Veritabanını Verilerle Birlikte Oluşturan SQL İfadeleri
> `Veritabani/tatil_sitesi_db.sql` dosyasının tam içeriğini bu bölüme yapıştırınız.

---

## d) Saklı Yordamlar / Fonksiyonlar (4 Adet) ve Tetikleyiciler (4 Adet)

### Saklı Yordamlar / Fonksiyonlar (Tetikleyiciler Hariç)
1. **`fn_ekle_oturan(p_ad, p_soyad, p_telefon, p_tip, p_daireid, p_aileno, p_kalmagun)`**
   - **Ne yapar:** Üst tablo olan `Oturan` tablosuna yeni kişi ekler ve seçilen tipe göre kalıtım alt tablosuna (`AileReisi` veya `Misafir`) ilgili ek bilgileri otomatik kaydedip yeni `OturanID` değerini döndürür.
   - **Uygulamada kullanımı:** `OturanForm` içindeki `Ekle` butonunda çağrılır.
2. **`fn_hesap_aidat(p_daireid)`**
   - **Ne yapar:** Verilen dairenin `Aidat` tablosundaki ödenmemiş (`OdenmeDurumu = FALSE`) aidatlarının toplam tutarını hesaplayarak döndürür.
   - **Uygulamada kullanımı:** `HavuzForm` ve `FitnessForm` ekranlarındaki `Borç Kontrolü` butonunda ve `DaireAidatForm` listeleme sorgusunda çağrılır.
3. **`fn_ekle_kullanim(p_mekanid, p_oturanid, p_sure)`**
   - **Ne yapar:** Kullanıcının tipine ve daire borcuna (`fn_hesap_aidat` üzerinden) bakarak tesis kullanım durumunu belirler (`Kullandırıldı` / `Borç Nedeniyle Kullandırılmadı`) ve mekan tipine göre `HavuzKullanim` veya `FitnessKullanim` tablosuna kayıt ekler.
   - **Uygulamada kullanımı:** `HavuzForm` ve `FitnessForm` ekranlarındaki `Ekle` butonunda çağrılır.
4. **`fn_odeme_yap(p_oturanid, p_tutar, p_tip)`**
   - **Ne yapar:** `Odeme` tablosuna yeni ödeme kaydı ekler; ödeme tipi `'Aidat'` ise ilgili oturanın bağlı olduğu dairenin tüm ödenmemiş aidatlarını ödendi (`TRUE`) olarak günceller.
   - **Uygulamada kullanımı:** `OdemeForm` ekranındaki `Ödeme Yap` butonunda çağrılır.

### Tetikleyiciler (Trigger)
1. **`trg_after_odeme_insert` (`AFTER INSERT ON Odeme`)**
   - **Ne yapar:** `Odeme` tablosuna yeni bir ödeme eklendiğinde, denetim/izleme amacıyla `OdemeLog` tablosuna otomatik olarak log kaydı atar.
2. **`trg_before_oturan_delete` (`BEFORE DELETE ON Oturan`)**
   - **Ne yapar:** Bir oturan silinmek istendiğinde bağlı olduğu dairenin ödenmemiş aidat borcunu kontrol eder; borç varsa `RAISE EXCEPTION` ile silme işlemini engeller.
3. **`trg_after_rezervasyon_insert` (`AFTER INSERT ON Rezervasyon`)**
   - **Ne yapar:** Havuz için yeni bir rezervasyon eklendiğinde mevcut onaylı rezervasyonlardaki kişi sayısı ile havuz kapasitesini karşılaştırır; kapasite aşılıyorsa durumu `'Reddedildi'`, uygunsa `'Onaylandı'` yapar.
4. **`trg_after_aidat_change` (`AFTER INSERT OR UPDATE OR DELETE ON Aidat`)**
   - **Ne yapar:** `Aidat` tablosunda ekleme, güncelleme veya silme olduğunda ilgili dairedeki `AileReisi.Borc` alanını `fn_hesap_aidat` ile otomatik yeniden hesaplayıp senkronize tutar.

---

## e) Arama, Ekleme, Silme ve Güncelleme Ekran Görüntüleri
> Uygulamayı çalıştırıp PostgreSQL'e bağlı haldeyken aşağıdaki ekran görüntülerini ekleyiniz:
1. Ana Menü (`Form1`)
2. **Arama** işlemi ekran görüntüsü (ör. `OturanForm` veya `MekanForm` üzerinde arama yapılmış hali)
3. **Ekleme** işlemi ekran görüntüsü (ör. `OturanForm`'da `fn_ekle_oturan` veya `OdemeForm`'da `fn_odeme_yap` sonrası mesaj + tablo)
4. **Güncelleme** işlemi ekran görüntüsü (ör. `MekanForm` veya `DaireAidatForm` güncelleme sonucu)
5. **Silme** işlemi ekran görüntüsü (hem başarılı silme hem de borçlu oturan silinmeye çalışıldığında `trg_before_oturan_delete` uyarı penceresi)

---

## f) Uygulamanın Kaynak Kodları
> Uygulamanın kaynak kodlarını GitHub/Bitbucket reposuna yükleyip bağlantı adresini buraya ekleyebilir veya `.cs` dosyalarını doğrudan raporun sonuna yapıştırabilirsiniz.
- **GitHub Depo Bağlantısı:** `[https://github.com/kullanici_adin/TatilSitesiYonetimi]`
