USE BinusMarketplaceDb;
GO

SET NOCOUNT ON;

DECLARE @MyUsername nvarchar(50) = N'tester01';
DECLARE @hash nvarchar(100) = N'$2a$11$oNWfWYEtfzKLgivmyBmvqOnf6vvvy5VK8.elWATsEwzcv1inl3L/a';
DECLARE @now datetime2 = SYSUTCDATETIME();


INSERT INTO Users (Username, PasswordHash, FirstName, LastName, BirthDate, Gender, Phone, Address, PhotoPath, LastActiveAt, FailedLoginCount, LockedUntil)
SELECT v.Username, @hash, v.FirstName, v.LastName, v.BirthDate, v.Gender, v.Phone, v.Address, NULL,
       DATEADD(MINUTE, -v.ActiveMinsAgo, @now), 0, NULL
FROM (VALUES
    (N'alexb', N'Alex', N'B', CAST('1998-05-12' AS datetime2), N'Male',   N'081200000001', N'Jl. Kebon Jeruk No. 1, Jakarta',  25),
    (N'janes', N'Jane', N'S', CAST('2000-09-30' AS datetime2), N'Female', N'081200000002', N'Jl. Sudirman No. 22, Jakarta',    180),
    (N'rinap', N'Rina', N'P', CAST('1999-01-18' AS datetime2), N'Female', N'081200000003', N'Jl. Diponegoro No. 7, Bandung',   2880)
) AS v(Username, FirstName, LastName, BirthDate, Gender, Phone, Address, ActiveMinsAgo)
WHERE NOT EXISTS (SELECT 1 FROM Users u WHERE u.Username = v.Username);


DECLARE @seed TABLE (
    Seller nvarchar(50), Name nvarchar(200), Price decimal(18,2), Descr nvarchar(max),
    IsSold bit, MinsAgo int, Img1 nvarchar(100), Img2 nvarchar(100), Img3 nvarchar(100));

INSERT INTO @seed (Seller, Name, Price, Descr, IsSold, MinsAgo, Img1, Img2, Img3) VALUES
(@MyUsername, N'Raket Padel Hirostar Alien Pro',       2500000, N'Raket padel kondisi 95 persen, baru dipakai 5 kali. Grip sudah diganti baru.', 0, 4300, 'uploads/seed-05.png', 'uploads/seed-04.png', NULL),
(@MyUsername, N'Raket Padel Metalbone CTRL 3.4 2025',  3500000, N'Raket padel keluaran 2025, masih bergaransi. Bonus cover raket.',               0, 2900, 'uploads/seed-05.png', NULL, NULL),
(@MyUsername, N'Tas Raket Adidas',                      750000, N'Tas raket padel muat 2 raket. Barang ini sudah terjual.',                        1, 7000, 'uploads/seed-11.png', NULL, NULL),
(N'alexb', N'Crocs Classic Clog',                       300000, N'Crocs Classic Clog ukuran 42, kondisi seperti baru.',                            0, 1440, 'uploads/seed-01.png', 'uploads/seed-04.png', NULL),
(N'alexb', N'iPhone 15 1TB',                          18000000, N'iPhone 15 1TB warna biru, fullset, battery health 98 persen.',                   0,  600, 'uploads/seed-02.png', 'uploads/seed-07.png', 'uploads/seed-06.png'),
(N'alexb', N'Yamaha R6 2012',                        100000000, N'Yamaha R6 tahun 2012, pajak hidup, service rutin, surat lengkap.',               0, 5000, 'uploads/seed-03.png', 'uploads/seed-08.png', NULL),
(N'alexb', N'Sepatu tennis Lotto',                     1500000, N'Sepatu tennis Lotto ukuran 43, dipakai dua kali.',                               0,  900, 'uploads/seed-04.png', NULL, NULL),
(N'alexb', N'Raket Padel Metalbone CTRL 3.4 2025 Edisi Spesial Warna Hitam Original', 3600000, N'Judul sangat panjang untuk menguji pemotongan teks dengan elipsis di kartu produk.', 0, 3000, 'uploads/seed-05.png', NULL, NULL),
(N'alexb', N'Meja Belajar Kayu',                         600000, N'Meja belajar kayu jati. Sudah terjual.',                                         1, 9000, 'uploads/seed-10.png', NULL, NULL),
(N'janes', N'Keyboard Mechanical Keychron K2',         1200000, N'Keyboard mechanical wireless, switch brown, layout 75 persen.',                  0,  300, 'uploads/seed-06.png', 'uploads/seed-02.png', NULL),
(N'janes', N'Kamera Mirrorless Sony A6000',            6500000, N'Kamera Sony A6000 dengan lensa kit 16-50mm, shutter count rendah.',              0, 2000, 'uploads/seed-07.png', 'uploads/seed-09.png', 'uploads/seed-12.png'),
(N'janes', N'Sepeda Lipat Pacific',                    2800000, N'Sepeda lipat 16 inci, ban baru, rem berfungsi baik.',                            0, 3500, 'uploads/seed-08.png', NULL, NULL),
(N'janes', N'Jam Tangan Casio G-Shock',                1100000, N'Casio G-Shock original, kaca tanpa baret.',                                      0,  120, 'uploads/seed-09.png', NULL, NULL),
(N'janes', N'Headphone Sony WH-1000XM4',               2900000, N'Headphone noise cancelling. Sudah terjual.',                                     1, 8000, 'uploads/seed-12.png', NULL, NULL),
(N'rinap', N'Buku Novel Laskar Pelangi',                 45000, N'Novel Laskar Pelangi, halaman lengkap, tidak ada coretan.',                      0, 4000, 'uploads/seed-10.png', NULL, NULL),
(N'rinap', N'Tas Ransel Eiger',                         450000, N'Tas ransel Eiger 30 liter, ada rain cover.',                                     0, 1800, 'uploads/seed-11.png', 'uploads/seed-04.png', NULL);
DECLARE @i int = 1;
WHILE @i <= 20
BEGIN
    INSERT INTO @seed (Seller, Name, Price, Descr, IsSold, MinsAgo, Img1, Img2, Img3)
    VALUES (
        CASE WHEN @i % 2 = 0 THEN N'alexb' ELSE N'janes' END,
        CONCAT(N'Barang Contoh ', RIGHT('0' + CAST(@i AS varchar(2)), 2)),
        50000 * @i,
        CONCAT(N'Barang contoh nomor ', @i, N' untuk uji paginasi dan pencarian.'),
        0,
        120 + @i,
        CONCAT('uploads/seed-', RIGHT('0' + CAST((@i % 12) + 1 AS varchar(2)), 2), '.png'),
        NULL, NULL);
    SET @i += 1;
END
INSERT INTO Products (SellerId, Name, Price, Description, IsSold, CreatedAt)
SELECT u.Id, s.Name, s.Price, s.Descr, s.IsSold, DATEADD(MINUTE, -s.MinsAgo, @now)
FROM @seed s
JOIN Users u ON u.Username = s.Seller
WHERE NOT EXISTS (SELECT 1 FROM Products p WHERE p.SellerId = u.Id AND p.Name = s.Name);
INSERT INTO ProductImages (ProductId, Path, SortOrder)
SELECT p.Id, v.Path, v.SortOrder
FROM @seed s
JOIN Users u ON u.Username = s.Seller
JOIN Products p ON p.SellerId = u.Id AND p.Name = s.Name
CROSS APPLY (VALUES (s.Img1, 0), (s.Img2, 1), (s.Img3, 2)) AS v(Path, SortOrder)
WHERE v.Path IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM ProductImages i WHERE i.ProductId = p.Id);
DECLARE @me    int = (SELECT Id FROM Users WHERE Username = @MyUsername);
DECLARE @alex  int = (SELECT Id FROM Users WHERE Username = N'alexb');
DECLARE @jane  int = (SELECT Id FROM Users WHERE Username = N'janes');
DECLARE @myP1  int = (SELECT TOP 1 Id FROM Products WHERE SellerId = @me   AND Name = N'Raket Padel Hirostar Alien Pro');
DECLARE @myP2  int = (SELECT TOP 1 Id FROM Products WHERE SellerId = @me   AND Name = N'Raket Padel Metalbone CTRL 3.4 2025');
DECLARE @alexP int = (SELECT TOP 1 Id FROM Products WHERE SellerId = @alex AND Name = N'iPhone 15 1TB');

IF @me IS NOT NULL AND @myP1 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM Comments WHERE ProductId = @myP1 AND UserId = @alex)
BEGIN
    INSERT INTO Comments (ProductId, UserId, Text, CreatedAt)
    VALUES (@myP1, @alex, N'Can the price be negotiated to 2000k? I want to buy the racket.', DATEADD(MINUTE, -2, @now));

    INSERT INTO Notifications (RecipientId, SenderId, ProductId, MessagePreview, CreatedAt, IsRead)
    VALUES (@me, @alex, @myP1, N'Can the price be negotiated to 2000k? I want to buy the racket.', DATEADD(MINUTE, -2, @now), 0);
END

IF @me IS NOT NULL AND @myP2 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM Comments WHERE ProductId = @myP2 AND UserId = @jane)
BEGIN
    INSERT INTO Comments (ProductId, UserId, Text, CreatedAt)
    VALUES (@myP2, @jane, N'Halo, apakah barang ini masih ada? Saya butuh secepatnya. Tolong kabari ya, terima kasih banyak!', DATEADD(HOUR, -1, @now));

    INSERT INTO Notifications (RecipientId, SenderId, ProductId, MessagePreview, CreatedAt, IsRead)
    VALUES (@me, @jane, @myP2, N'Halo, apakah barang ini masih ada? Saya butuh secepatnya. Tolong kabari ya, terima kasih banyak!', DATEADD(HOUR, -1, @now), 0);
END

IF @me IS NOT NULL AND @alexP IS NOT NULL AND NOT EXISTS (SELECT 1 FROM Comments WHERE ProductId = @alexP AND UserId = @me)
BEGIN
    INSERT INTO Comments (ProductId, UserId, Text, CreatedAt)
    VALUES (@alexP, @me, N'Apakah masih ada garansi resmi?', DATEADD(DAY, -1, @now));

    INSERT INTO Notifications (RecipientId, SenderId, ProductId, MessagePreview, CreatedAt, IsRead)
    VALUES (@alex, @me, @alexP, N'Apakah masih ada garansi resmi?', DATEADD(DAY, -1, @now), 0);
END
SELECT 'Users' AS Tabel, COUNT(*) AS Jumlah FROM Users
UNION ALL SELECT 'Products', COUNT(*) FROM Products
UNION ALL SELECT 'ProductImages', COUNT(*) FROM ProductImages
UNION ALL SELECT 'Comments', COUNT(*) FROM Comments
UNION ALL SELECT 'Notifications', COUNT(*) FROM Notifications;
GO
