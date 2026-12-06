-- ============================================================================
-- BSM 211 VERİTABANI YÖNETİM SİSTEMLERİ PROJE ÇALIŞMASI
-- PROJE: TATİL SİTESİ YÖNETİM SİSTEMİ (PostgreSQL)
-- 16 Tablo, 2 Kalıtım Grubu, 4 Fonksiyon (Saklı Yordam), 4 Tetikleyici (Trigger)
-- ============================================================================

-- Mevcut şemayı temizle ve yeniden oluştur
DROP SCHEMA public CASCADE;
CREATE SCHEMA public;

-- =========================================================
-- 1. TABLO GRUBU: DAİRE VE AİDAT
-- =========================================================

-- 1. Daire
CREATE TABLE Daire (
    DaireID SERIAL PRIMARY KEY,
    Blok VARCHAR(10) NOT NULL,
    No INTEGER NOT NULL,
    Kat INTEGER DEFAULT 1,
    UNIQUE (Blok, No)
);

-- 2. Aidat
CREATE TABLE Aidat (
    AidatID SERIAL PRIMARY KEY,
    DaireID INTEGER NOT NULL REFERENCES Daire(DaireID) ON DELETE CASCADE,
    Donem VARCHAR(20) NOT NULL,
    Tutar NUMERIC(10,2) NOT NULL CHECK (Tutar >= 0),
    OdenmeDurumu BOOLEAN DEFAULT FALSE,
    OdenmeTarihi TIMESTAMP
);

-- =========================================================
-- 2. KALITIM GRUBU 1: OTURAN (ÜST VARLIK) -> AİLE REİSİ, MİSAFİR (ALT VARLIKLAR)
-- (Crow's Foot & İlişkisel Şema 1:1 Paylaşımlı PK/FK Kalıtımı)
-- =========================================================

-- 3. Oturan (Genel / Üst Varlık)
CREATE TABLE Oturan (
    OturanID SERIAL PRIMARY KEY,
    Ad VARCHAR(50) NOT NULL,
    Soyad VARCHAR(50) NOT NULL,
    Telefon VARCHAR(20),
    Tip VARCHAR(20) NOT NULL CHECK (Tip IN ('AileReisi', 'Misafir')),
    DaireID INTEGER NOT NULL REFERENCES Daire(DaireID) ON DELETE CASCADE
);

-- 4. AileReisi (Oturan'dan Kalıtım Alır: OturanID hem PK hem FK)
CREATE TABLE AileReisi (
    OturanID INTEGER PRIMARY KEY REFERENCES Oturan(OturanID) ON DELETE CASCADE,
    AileNo INTEGER NOT NULL,
    Borc NUMERIC(10,2) DEFAULT 0
);

-- 5. Misafir (Oturan'dan Kalıtım Alır: OturanID hem PK hem FK)
CREATE TABLE Misafir (
    OturanID INTEGER PRIMARY KEY REFERENCES Oturan(OturanID) ON DELETE CASCADE,
    GelisTarihi DATE DEFAULT CURRENT_DATE,
    GidisTarihi DATE
);

-- =========================================================
-- 3. KALITIM GRUBU 2: MEKAN (ÜST VARLIK) -> FİTNESS, HAVUZ (ALT VARLIKLAR)
-- =========================================================

-- 6. Mekan (Genel / Üst Varlık)
CREATE TABLE Mekan (
    MekanID SERIAL PRIMARY KEY,
    Ad VARCHAR(100) NOT NULL,
    Tip VARCHAR(50) NOT NULL CHECK (Tip IN ('Havuz', 'Fitness', 'Restoran'))
);

-- 7. Fitness (Mekan'dan Kalıtım Alır: MekanID hem PK hem FK)
CREATE TABLE Fitness (
    MekanID INTEGER PRIMARY KEY REFERENCES Mekan(MekanID) ON DELETE CASCADE,
    Aciklama TEXT,
    AletSayisi INTEGER DEFAULT 15
);

-- 8. Havuz (Mekan'dan Kalıtım Alır: MekanID hem PK hem FK)
CREATE TABLE Havuz (
    MekanID INTEGER PRIMARY KEY REFERENCES Mekan(MekanID) ON DELETE CASCADE,
    Kapasite INTEGER DEFAULT 50,
    DerinlikCm INTEGER DEFAULT 180
);

-- =========================================================
-- 4. KULLANIM, ÖDEME VE DİĞER İŞLEM TABLOLARI (Toplam 16 Tablo)
-- =========================================================

-- 9. FitnessKullanim
CREATE TABLE FitnessKullanim (
    KullanimID SERIAL PRIMARY KEY,
    MekanID INTEGER NOT NULL REFERENCES Fitness(MekanID) ON DELETE CASCADE,
    OturanID INTEGER NOT NULL REFERENCES Oturan(OturanID) ON DELETE CASCADE,
    Tarih TIMESTAMP DEFAULT NOW(),
    SureDakika INTEGER DEFAULT 60,
    Durum VARCHAR(50) DEFAULT 'Kullandırıldı'
);

-- 10. HavuzKullanim
CREATE TABLE HavuzKullanim (
    KullanimID SERIAL PRIMARY KEY,
    MekanID INTEGER NOT NULL REFERENCES Havuz(MekanID) ON DELETE CASCADE,
    OturanID INTEGER NOT NULL REFERENCES Oturan(OturanID) ON DELETE CASCADE,
    Tarih TIMESTAMP DEFAULT NOW(),
    SureDakika INTEGER DEFAULT 60,
    Durum VARCHAR(50) DEFAULT 'Kullandırıldı'
);

-- 11. Odeme
CREATE TABLE Odeme (
    OdemeID SERIAL PRIMARY KEY,
    OturanID INTEGER REFERENCES Oturan(OturanID) ON DELETE SET NULL,
    Tutar NUMERIC(10,2) NOT NULL CHECK (Tutar > 0),
    Tarih TIMESTAMP DEFAULT NOW(),
    Tip VARCHAR(50) DEFAULT 'Aidat'
);

-- 12. OdemeLog
CREATE TABLE OdemeLog (
    LogID SERIAL PRIMARY KEY,
    OdemeID INTEGER,
    OturanID INTEGER,
    Tutar NUMERIC(10,2),
    Tarih TIMESTAMP DEFAULT NOW(),
    Aciklama TEXT
);

-- 13. Rezervasyon
CREATE TABLE Rezervasyon (
    RezervasyonID SERIAL PRIMARY KEY,
    OturanID INTEGER NOT NULL REFERENCES Oturan(OturanID) ON DELETE CASCADE,
    MekanID INTEGER NOT NULL REFERENCES Mekan(MekanID) ON DELETE CASCADE,
    Baslangic TIMESTAMP DEFAULT NOW(),
    Bitis TIMESTAMP,
    KisiSayisi INTEGER DEFAULT 1 CHECK (KisiSayisi > 0),
    Durum VARCHAR(20) DEFAULT 'Beklemede'
);

-- 14. Personel
CREATE TABLE Personel (
    PersonelID SERIAL PRIMARY KEY,
    Ad VARCHAR(50) NOT NULL,
    Soyad VARCHAR(50) NOT NULL,
    Gorev VARCHAR(50) NOT NULL
);

-- 15. Bakim
CREATE TABLE Bakim (
    BakimID SERIAL PRIMARY KEY,
    MekanID INTEGER NOT NULL REFERENCES Mekan(MekanID) ON DELETE CASCADE,
    Aciklama TEXT,
    Baslangic DATE DEFAULT CURRENT_DATE,
    Bitis DATE
);

-- 16. Servis
CREATE TABLE Servis (
    ServisID SERIAL PRIMARY KEY,
    OturanID INTEGER REFERENCES Oturan(OturanID) ON DELETE SET NULL,
    PersonelID INTEGER REFERENCES Personel(PersonelID) ON DELETE SET NULL,
    Tarih TIMESTAMP DEFAULT NOW(),
    Aciklama TEXT
);

-- =========================================================
-- 4 ADET SAKLI YORDAM / FONKSİYON (Uygulama İçinde Kullanılır)
-- =========================================================

-- 1) fn_ekle_oturan: Üst tabloya (Oturan) ve seçilen tipe göre alt tabloya (AileReisi/Misafir) kayıt ekler
CREATE OR REPLACE FUNCTION fn_ekle_oturan(
    p_ad VARCHAR,
    p_soyad VARCHAR,
    p_telefon VARCHAR,
    p_tip VARCHAR,
    p_daireid INTEGER,
    p_aileno INTEGER DEFAULT NULL,
    p_kalmagun INTEGER DEFAULT 7
) RETURNS INTEGER AS $$
DECLARE
    new_id INTEGER;
    v_borc NUMERIC(10,2);
BEGIN
    INSERT INTO Oturan (Ad, Soyad, Telefon, Tip, DaireID)
    VALUES (p_ad, p_soyad, p_telefon, p_tip, p_daireid)
    RETURNING OturanID INTO new_id;

    IF p_tip = 'AileReisi' THEN
        SELECT COALESCE(SUM(Tutar), 0) INTO v_borc
        FROM Aidat
        WHERE DaireID = p_daireid AND OdenmeDurumu = FALSE;

        INSERT INTO AileReisi (OturanID, AileNo, Borc)
        VALUES (new_id, COALESCE(p_aileno, p_daireid), v_borc);
    ELSE
        INSERT INTO Misafir (OturanID, GelisTarihi, GidisTarihi)
        VALUES (new_id, CURRENT_DATE, CURRENT_DATE + COALESCE(p_kalmagun, 7));
    END IF;

    RETURN new_id;
END;
$$ LANGUAGE plpgsql;

-- 2) fn_hesap_aidat: Bir dairenin ödenmemiş toplam aidat borcunu hesaplar
CREATE OR REPLACE FUNCTION fn_hesap_aidat(p_daireid INTEGER)
RETURNS NUMERIC AS $$
DECLARE
    total NUMERIC;
BEGIN
    SELECT COALESCE(SUM(Tutar), 0) INTO total
    FROM Aidat
    WHERE DaireID = p_daireid AND OdenmeDurumu = FALSE;
    RETURN total;
END;
$$ LANGUAGE plpgsql;

-- 3) fn_ekle_kullanim: Borç kontrolü yaparak Havuz veya Fitness kullanım kaydı ekler
CREATE OR REPLACE FUNCTION fn_ekle_kullanim(
    p_mekanid INTEGER,
    p_oturanid INTEGER,
    p_sure INTEGER DEFAULT 60
) RETURNS VARCHAR AS $$
DECLARE
    v_daireid INTEGER;
    v_oturantip VARCHAR;
    v_borc NUMERIC;
    v_tip VARCHAR;
    v_durum VARCHAR;
BEGIN
    SELECT DaireID, Tip INTO v_daireid, v_oturantip FROM Oturan WHERE OturanID = p_oturanid;
    IF v_daireid IS NULL THEN
        RAISE EXCEPTION 'Oturan bulunamadı (ID: %)', p_oturanid;
    END IF;

    SELECT Tip INTO v_tip FROM Mekan WHERE MekanID = p_mekanid;
    IF v_tip IS NULL THEN
        RAISE EXCEPTION 'Mekan bulunamadı (ID: %)', p_mekanid;
    END IF;

    IF v_oturantip = 'AileReisi' THEN
        SELECT fn_hesap_aidat(v_daireid) INTO v_borc;
        IF v_borc > 0 THEN
            v_durum := 'Borç Nedeniyle Kullandırılmadı';
        ELSE
            v_durum := 'Kullandırıldı';
        END IF;
    ELSE
        v_durum := 'Kullandırıldı (Misafir)';
    END IF;

    IF v_tip = 'Fitness' THEN
        INSERT INTO FitnessKullanim (MekanID, OturanID, SureDakika, Durum)
        VALUES (p_mekanid, p_oturanid, p_sure, v_durum);
    ELSIF v_tip = 'Havuz' THEN
        INSERT INTO HavuzKullanim (MekanID, OturanID, SureDakika, Durum)
        VALUES (p_mekanid, p_oturanid, p_sure, v_durum);
    ELSE
        RAISE EXCEPTION 'Bu mekan tipi (%) için kullanım kaydı desteklenmiyor.', v_tip;
    END IF;

    RETURN v_durum;
END;
$$ LANGUAGE plpgsql;

-- 4) fn_odeme_yap: Ödeme kaydı ekler ve Aidat tipindeyse ilgili dairenin ödenmemiş aidatlarını kapatır
CREATE OR REPLACE FUNCTION fn_odeme_yap(
    p_oturanid INTEGER,
    p_tutar NUMERIC,
    p_tip VARCHAR DEFAULT 'Aidat'
) RETURNS INTEGER AS $$
DECLARE
    new_id INTEGER;
    v_daireid INTEGER;
BEGIN
    INSERT INTO Odeme (OturanID, Tutar, Tip)
    VALUES (p_oturanid, p_tutar, p_tip)
    RETURNING OdemeID INTO new_id;

    IF p_tip = 'Aidat' THEN
        SELECT DaireID INTO v_daireid FROM Oturan WHERE OturanID = p_oturanid;
        UPDATE Aidat
        SET OdenmeDurumu = TRUE, OdenmeTarihi = NOW()
        WHERE DaireID = v_daireid AND OdenmeDurumu = FALSE;
    END IF;

    RETURN new_id;
END;
$$ LANGUAGE plpgsql;

-- =========================================================
-- 4 ADET TETİKLEYİCİ (TRIGGER)
-- =========================================================

-- 1) trg_after_odeme_insert: Ödeme yapıldığında OdemeLog tablosuna otomatik denetim kaydı atar
CREATE OR REPLACE FUNCTION trg_fn_after_odeme_insert()
RETURNS TRIGGER AS $$
BEGIN
    INSERT INTO OdemeLog (OdemeID, OturanID, Tutar, Aciklama)
    VALUES (NEW.OdemeID, NEW.OturanID, NEW.Tutar, 'Trigger ile otomatik loglandı (' || NEW.Tip || ')');
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_after_odeme_insert
AFTER INSERT ON Odeme
FOR EACH ROW EXECUTE FUNCTION trg_fn_after_odeme_insert();

-- 2) trg_before_oturan_delete: Ödenmemiş aidat borcu olan dairedeki kişinin silinmesini engeller
CREATE OR REPLACE FUNCTION trg_fn_before_oturan_delete()
RETURNS TRIGGER AS $$
DECLARE
    unpaid NUMERIC;
BEGIN
    SELECT fn_hesap_aidat(OLD.DaireID) INTO unpaid;
    IF unpaid > 0 THEN
        RAISE EXCEPTION 'Bu oturanın bağlı olduğu dairede % TL ödenmemiş aidat borcu var! Silme işlemine izin verilmiyor.', unpaid;
    END IF;
    RETURN OLD;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_before_oturan_delete
BEFORE DELETE ON Oturan
FOR EACH ROW EXECUTE FUNCTION trg_fn_before_oturan_delete();

-- 3) trg_after_rezervasyon_insert: Havuz kapasite kontrolü yaparak rezervasyonu otomatik onaylar veya reddeder
CREATE OR REPLACE FUNCTION trg_fn_after_rezervasyon_insert()
RETURNS TRIGGER AS $$
DECLARE
    kapasite INTEGER;
    toplamRezervasyon INTEGER;
BEGIN
    SELECT h.Kapasite INTO kapasite FROM Havuz h WHERE h.MekanID = NEW.MekanID;
    IF kapasite IS NOT NULL THEN
        SELECT COALESCE(SUM(KisiSayisi), 0) INTO toplamRezervasyon
        FROM Rezervasyon
        WHERE MekanID = NEW.MekanID AND Durum = 'Onaylandı';

        IF toplamRezervasyon + NEW.KisiSayisi > kapasite THEN
            UPDATE Rezervasyon SET Durum = 'Reddedildi' WHERE RezervasyonID = NEW.RezervasyonID;
        ELSE
            UPDATE Rezervasyon SET Durum = 'Onaylandı' WHERE RezervasyonID = NEW.RezervasyonID;
        END IF;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_after_rezervasyon_insert
AFTER INSERT ON Rezervasyon
FOR EACH ROW EXECUTE FUNCTION trg_fn_after_rezervasyon_insert();

-- 4) trg_after_aidat_change: Aidat eklendiğinde, güncellendiğinde veya silindiğinde ilgili dairedeki AileReisi.Borc alanını otomatik senkronize eder
CREATE OR REPLACE FUNCTION trg_fn_after_aidat_change()
RETURNS TRIGGER AS $$
DECLARE
    v_daireid INTEGER;
    v_toplam_borc NUMERIC(10,2);
BEGIN
    v_daireid := COALESCE(NEW.DaireID, OLD.DaireID);
    SELECT fn_hesap_aidat(v_daireid) INTO v_toplam_borc;

    UPDATE AileReisi ar
    SET Borc = v_toplam_borc
    FROM Oturan o
    WHERE ar.OturanID = o.OturanID AND o.DaireID = v_daireid;

    RETURN COALESCE(NEW, OLD);
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_after_aidat_change
AFTER INSERT OR UPDATE OR DELETE ON Aidat
FOR EACH ROW EXECUTE FUNCTION trg_fn_after_aidat_change();

-- =========================================================
-- ÖRNEK BAŞLANGIÇ VERİLERİ (Tüm 16 Tablo İçin - Madde 6.c)
-- =========================================================

-- 1. Daireler
INSERT INTO Daire (Blok, No, Kat) VALUES
('A', 1, 1),
('A', 2, 1),
('B', 1, 2),
('B', 2, 2);

-- 2. Aidatlar
INSERT INTO Aidat (DaireID, Donem, Tutar, OdenmeDurumu, OdenmeTarihi) VALUES
(1, '2026-10', 1500.00, FALSE, NULL),
(2, '2026-10', 1500.00, TRUE, NOW() - INTERVAL '5 days'),
(3, '2026-10', 1750.00, FALSE, NULL),
(4, '2026-10', 1750.00, TRUE, NOW() - INTERVAL '2 days');

-- 3, 4, 5. Oturan, AileReisi, Misafir (fn_ekle_oturan fonksiyonu ile)
SELECT fn_ekle_oturan('Ahmet', 'Yılmaz', '05551112233', 'AileReisi', 1, 101, NULL);
SELECT fn_ekle_oturan('Mehmet', 'Kaya', '05554445566', 'AileReisi', 2, 102, NULL);
SELECT fn_ekle_oturan('Can', 'Demir', '05557778899', 'Misafir', 1, NULL, 5);
SELECT fn_ekle_oturan('Zeynep', 'Aydın', '05552223344', 'AileReisi', 3, 103, NULL);
SELECT fn_ekle_oturan('Elif', 'Şahin', '05558889900', 'AileReisi', 4, 104, NULL);

-- 6, 7, 8. Mekan, Havuz, Fitness (Kalıtım)
INSERT INTO Mekan (Ad, Tip) VALUES
('Açık Olimpik Havuz', 'Havuz'),
('Kapalı Termal Havuz', 'Havuz'),
('Merkez Fitness Salonu', 'Fitness'),
('Sahil Restoran', 'Restoran');

INSERT INTO Havuz (MekanID, Kapasite, DerinlikCm) VALUES
(1, 50, 200),
(2, 25, 150);

INSERT INTO Fitness (MekanID, Aciklama, AletSayisi) VALUES
(3, 'Kardiyo ve Ağırlık Salonu', 20);

-- 9, 10. FitnessKullanim & HavuzKullanim (fn_ekle_kullanim fonksiyonu ile)
SELECT fn_ekle_kullanim(1, 1, 45); -- Ahmet (Daire 1 borçlu -> Borç Nedeniyle Kullandırılmadı)
SELECT fn_ekle_kullanim(1, 2, 60); -- Mehmet (Daire 2 borçsuz -> Kullandırıldı)
SELECT fn_ekle_kullanim(1, 3, 30); -- Can (Misafir -> Kullandırıldı)
SELECT fn_ekle_kullanim(3, 2, 75); -- Mehmet Fitness -> Kullandırıldı
SELECT fn_ekle_kullanim(3, 4, 45); -- Zeynep (Daire 3 borçlu -> Borç Nedeniyle Kullandırılmadı)

-- 11, 12. Odeme & OdemeLog (fn_odeme_yap fonksiyonu ve trg_after_odeme_insert trigger'ı ile)
SELECT fn_odeme_yap(2, 1500.00, 'Aidat');
SELECT fn_odeme_yap(5, 1750.00, 'Aidat');

-- 13. Rezervasyon (trg_after_rezervasyon_insert trigger'ı ile otomatik onay/red)
INSERT INTO Rezervasyon (OturanID, MekanID, Baslangic, Bitis, KisiSayisi) VALUES
(2, 1, NOW() + INTERVAL '1 day', NOW() + INTERVAL '1 day 2 hours', 4),
(5, 2, NOW() + INTERVAL '2 days', NOW() + INTERVAL '2 days 1 hour', 30); -- Kapasite 25 > Reddedildi olacak

-- 14. Personel
INSERT INTO Personel (Ad, Soyad, Gorev) VALUES
('Hasan', 'Çelik', 'Cankurtaran'),
('Ayşe', 'Yıldız', 'Temizlik Görevlisi'),
('Murat', 'Koç', 'Teknik Bakım');

-- 15. Bakim
INSERT INTO Bakim (MekanID, Aciklama, Baslangic, Bitis) VALUES
(1, 'Haftalık klorlama ve filtre bakımı', CURRENT_DATE, CURRENT_DATE + 1),
(3, 'Koşu bandı periyodik kontrolü', CURRENT_DATE - 3, CURRENT_DATE - 2);

-- 16. Servis
INSERT INTO Servis (OturanID, PersonelID, Aciklama) VALUES
(1, 3, 'Daire A-1 klima bakım talebi'),
(2, 2, 'Daire A-2 genel temizlik hizmeti');
