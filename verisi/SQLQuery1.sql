Create database Kutuphane_DB

CREATE TABLE Uyeler (
    UyeID INT PRIMARY KEY IDENTITY,
    AdSoyad NVARCHAR(100),
    TCNo NVARCHAR(11),
    Telefon NVARCHAR(20),
    Email NVARCHAR(100),
    Adres NVARCHAR(255),
    KayitTarihi DATE DEFAULT GETDATE()
);


INSERT INTO Uyeler (AdSoyad, TCNo, Telefon, Email, Adres)
VALUES
('Ali Yýlmaz', '12345678901', '05321234567', 'ali.yilmaz@mail.com', 'Ýstanbul'),
('Ayþe Demir', '10987654321', '05001234567', 'ayse.demir@mail.com', 'Ankara'),
('Mehmet Kaya', '23456789012', '05441234567', 'mehmet.kaya@mail.com', 'Ýzmir'),
('Fatma Þahin', '34567890123', '05551234567', 'fatma.sahin@mail.com', 'Bursa'),
('Ahmet Çelik', '45678901234', '05351234567', 'ahmet.celik@mail.com', 'Antalya'),
('Zeynep Arslan', '56789012345', '05061234567', 'zeynep.arslan@mail.com', 'Adana'),
('Mustafa Öztürk', '67890123456', '05461234567', 'mustafa.ozturk@mail.com', 'Trabzon'),
('Elif Yýldýz', '78901234567', '05561234567', 'elif.yildiz@mail.com', 'Gaziantep'),
('Hüseyin Demirtaþ', '89012345678', '05371234567', 'huseyin.demirtas@mail.com', 'Konya'),
('Seda Polat', '90123456789', '05071234567', 'seda.polat@mail.com', 'Eskiþehir');







CREATE TABLE KitapKonularý (
    KonuID INT PRIMARY KEY IDENTITY,
    KonuAdi NVARCHAR(100) NOT NULL
);
INSERT INTO KitapKonularý (KonuAdi) VALUES
('Roman'),
('Tarih'),
('Bilim'),
('Felsefe'),
('Kiþisel Geliþim'),
('Edebiyat'),
('Çocuk Kitaplarý'),
('Sanat'),
('Psikoloji'),
('Teknoloji');




CREATE TABLE Kitaplar (
    KitapID INT PRIMARY KEY IDENTITY,
    KitapAdi NVARCHAR(150),
    Yazar NVARCHAR(100),
    Yayinevi NVARCHAR(100),
    SayfaSayisi INT,
    ISBN NVARCHAR(20),
    Stok INT,
    KonuID INT,
    CONSTRAINT FK_Kitaplar_KitapKonularý FOREIGN KEY (KonuID) REFERENCES KitapKonularý(KonuID)
);

INSERT INTO Kitaplar (KitapAdi, Yazar, Yayinevi, SayfaSayisi, ISBN, Stok, KonuID) VALUES
('Kürk Mantolu Madonna', 'Sabahattin Ali', 'Yapý Kredi', 160, '9789750800000', 5, 1),
('1984', 'George Orwell', 'Can Yayýnlarý', 320, '9789750710001', 3, 3),
('Simyacý', 'Paulo Coelho', 'Can Yayýnlarý', 184, '9789750720002', 7, 5),
('Suç ve Ceza', 'Fyodor Dostoyevski', 'Ýthaki', 430, '9789750720003', 4, 1),
('Sefiller', 'Victor Hugo', 'Ýthaki', 1200, '9789750720004', 2, 1),
('Sapiens', 'Yuval Noah Harari', 'Kronik', 498, '9786053604590', 6, 3),
('Düþünce Tarihi', 'Bertrand Russell', 'Ýthaki', 350, '9789750720005', 3, 4),
('Bilinçaltýnýn Gücü', 'Joseph Murphy', 'Say', 280, '9789750720006', 10, 5),
('Küçük Prens', 'Antoine de Saint-Exupéry', 'Can Çocuk', 96, '9789750710007', 15, 7),
('Masumiyet Müzesi', 'Orhan Pamuk', 'Yapý Kredi', 290, '9789750800008', 8, 1),
('Ýnsan Neyle Yaþar?', 'Tolstoy', 'Ýthaki', 200, '9789750720009', 5, 4),
('Psikoloji ve Hayat', 'Freud', 'Say', 220, '9789750720010', 7, 9),
('Dijital Devrim', 'Chris Anderson', 'Babil', 250, '9789750720011', 4, 10),
('Yaþamýn Anlamý', 'Viktor Frankl', 'Kuraldýþý', 180, '9789750720012', 6, 5),
('Kendine Hoþgeldin', 'Mel Robbins', 'Okuyan Us', 320, '9789750720013', 9, 5),
('Resim Sanatý Tarihi', 'H.W. Janson', 'Kitap Yayýnevi', 430, '9789750720014', 3, 8),
('Beyaz Geceler', 'Dostoyevski', 'Ýthaki', 120, '9789750720015', 4, 1),
('Yapay Zeka', 'Stuart Russell', 'Babil', 410, '9789750720016', 5, 10),
('Bilim Tarihi', 'Isaac Asimov', 'Can', 360, '9789750720017', 7, 3),
('Mutluluk Sanatý', 'Dalai Lama', 'Say', 250, '9789750720018', 11, 5),
('Modern Felsefe', 'Descartes', 'Kuraldýþý', 300, '9789750720019', 6, 4),
('Çocuklar Ýçin Bilim', 'Jane Goodall', 'Can Çocuk', 90, '9789750720020', 13, 7),
('Sokaklarýn Çocuklarý', 'Victor Hugo', 'Ýthaki', 270, '9789750720021', 5, 1),
('Yaþlýlýk ve Toplum', 'Erik Erikson', 'Say', 320, '9789750720022', 8, 9),
('Python Programlama', 'Mark Lutz', 'O`Reilly', 560, '9780596158101', 4, 10),
('Sanatýn Gücü', 'John Berger', 'Yapý Kredi', 370, '9789750800023', 7, 8),
('Felsefenin Temelleri', 'Kant', 'Ýthaki', 430, '9789750720024', 5, 4),
('Bilim Kurgu Hikayeleri', 'Isaac Asimov', 'Can', 400, '9789750720025', 9, 3),
('Kiþisel Baþarý', 'Napoleon Hill', 'Say', 220, '9789750720026', 12, 5),
('Masallar', 'Grimm Kardeþler', 'Can Çocuk', 150, '9789750720027', 14, 7),
('Dijital Pazarlama', 'Philip Kotler', 'Babil', 290, '9789750720028', 5, 10),
('Ýçsel Yolculuk', 'Eckhart Tolle', 'Kuraldýþý', 230, '9789750720029', 6, 5),
('Tarihsel Romanlar', 'Ken Follett', 'Ýthaki', 520, '9789750720030', 4, 1),
('Çocuk Psikolojisi', 'Jean Piaget', 'Say', 310, '9789750720031', 8, 9),
('Felsefi Düþünceler', 'Nietzsche', 'Kuraldýþý', 350, '9789750720032', 7, 4),
('Teknoloji ve Gelecek', 'Ray Kurzweil', 'Babil', 450, '9789750720033', 6, 10),
('Roman Kahramanlarý', 'Tolstoy', 'Ýthaki', 380, '9789750720034', 5, 1),
('Çocuklarýn Dünyasý', 'Maria Montessori', 'Can Çocuk', 200, '9789750720035', 10, 7),
('Psikolojik Denemeler', 'Carl Jung', 'Say', 290, '9789750720036', 9, 9),
('Sanat ve Tasarým', 'Paul Rand', 'Yapý Kredi', 310, '9789750800037', 7, 8),
('Felsefe Tarihi', 'Bertrand Russell', 'Ýthaki', 430, '9789750720038', 6, 4),
('Bilimsel Yöntem', 'Karl Popper', 'Can', 270, '9789750720039', 8, 3),
('Baþarý Hikayeleri', 'Malcolm Gladwell', 'Say', 320, '9789750720040', 11, 5)








CREATE TABLE Personel (
    PersonelID INT PRIMARY KEY IDENTITY,
    AdSoyad NVARCHAR(100),
    KullaniciAdi NVARCHAR(50),
    Sifre NVARCHAR(50)
);
INSERT INTO Personel (AdSoyad, KullaniciAdi, Sifre)
VALUES
('Bulut Yýldýz', 'castiel', 'leitsac'),
('Ahmet Yýldýrým', 'ahmety', 'ytemta'),
('Merve Demir', 'merved', 'pass2025'),
('Emre Çelik', 'emrec', 'cerme'),
('Selin Özkan', 'selino', 'oniles');








CREATE TABLE OduncIslemleri (
    IslemID INT PRIMARY KEY IDENTITY,
    UyeID INT FOREIGN KEY REFERENCES Uyeler(UyeID),
    KitapID INT FOREIGN KEY REFERENCES Kitaplar(KitapID),
    PersonelID INT FOREIGN KEY REFERENCES Personel(PersonelID),
    AlisTarihi DATE DEFAULT GETDATE(),
    IadeTarihi DATE,
    TeslimEdildi BIT DEFAULT 0  -- 0: Henüz iade edilmedi, 1: Ýade edildi
);



