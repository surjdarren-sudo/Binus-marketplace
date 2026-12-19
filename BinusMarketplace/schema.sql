IF DB_ID(N'BinusMarketplaceDb') IS NULL CREATE DATABASE BinusMarketplaceDb;
GO
USE BinusMarketplaceDb;
GO

IF OBJECT_ID(N'dbo.Notifications') IS NOT NULL DROP TABLE dbo.Notifications;
IF OBJECT_ID(N'dbo.Comments')      IS NOT NULL DROP TABLE dbo.Comments;
IF OBJECT_ID(N'dbo.ProductImages') IS NOT NULL DROP TABLE dbo.ProductImages;
IF OBJECT_ID(N'dbo.Products')      IS NOT NULL DROP TABLE dbo.Products;
IF OBJECT_ID(N'dbo.Users')         IS NOT NULL DROP TABLE dbo.Users;
GO


CREATE TABLE dbo.Users (
    Id           INT IDENTITY(1,1) CONSTRAINT PK_Users PRIMARY KEY,
    Username     NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
    PasswordHash NVARCHAR(100) NOT NULL,
    FirstName    NVARCHAR(50)  NOT NULL,
    LastName     NVARCHAR(50)  NOT NULL,
    BirthDate    DATE          NOT NULL,
    Gender       NVARCHAR(10)  NOT NULL,
    Phone        NVARCHAR(20)  NOT NULL,
    Address      NVARCHAR(200) NOT NULL,
    PhotoPath    NVARCHAR(200) NULL,
    LastActiveAt DATETIME2     NOT NULL CONSTRAINT DF_Users_LastActive DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.Products (
    Id          INT IDENTITY(1,1) CONSTRAINT PK_Products PRIMARY KEY,
    SellerId    INT            NOT NULL CONSTRAINT FK_Products_Users REFERENCES dbo.Users(Id),
    Name        NVARCHAR(100)  NOT NULL,
    Price       DECIMAL(18,2)  NOT NULL CONSTRAINT CK_Products_Price CHECK (Price > 0),
    Description NVARCHAR(2000) NOT NULL,
    IsSold      BIT            NOT NULL CONSTRAINT DF_Products_IsSold DEFAULT 0,
    CreatedAt   DATETIME2      NOT NULL CONSTRAINT DF_Products_Created DEFAULT SYSUTCDATETIME()
);
CREATE INDEX IX_Products_IsSold_CreatedAt ON dbo.Products(IsSold, CreatedAt DESC);
CREATE INDEX IX_Products_SellerId ON dbo.Products(SellerId);

CREATE TABLE dbo.ProductImages (
    Id        INT IDENTITY(1,1) CONSTRAINT PK_ProductImages PRIMARY KEY,
    ProductId INT           NOT NULL CONSTRAINT FK_ProductImages_Products REFERENCES dbo.Products(Id),
    Path      NVARCHAR(200) NOT NULL,
    SortOrder INT           NOT NULL CONSTRAINT DF_ProductImages_Sort DEFAULT 0
);
CREATE INDEX IX_ProductImages_ProductId ON dbo.ProductImages(ProductId);

CREATE TABLE dbo.Comments (
    Id        INT IDENTITY(1,1) CONSTRAINT PK_Comments PRIMARY KEY,
    ProductId INT           NOT NULL CONSTRAINT FK_Comments_Products REFERENCES dbo.Products(Id),
    UserId    INT           NOT NULL CONSTRAINT FK_Comments_Users REFERENCES dbo.Users(Id),
    Text      NVARCHAR(500) NOT NULL,
    CreatedAt DATETIME2     NOT NULL CONSTRAINT DF_Comments_Created DEFAULT SYSUTCDATETIME()
);
CREATE INDEX IX_Comments_ProductId ON dbo.Comments(ProductId, CreatedAt);

CREATE TABLE dbo.Notifications (
    Id             INT IDENTITY(1,1) CONSTRAINT PK_Notifications PRIMARY KEY,
    RecipientId    INT           NOT NULL CONSTRAINT FK_Notif_Recipient REFERENCES dbo.Users(Id),
    SenderId       INT           NOT NULL CONSTRAINT FK_Notif_Sender    REFERENCES dbo.Users(Id),
    ProductId      INT           NOT NULL CONSTRAINT FK_Notif_Product   REFERENCES dbo.Products(Id),
    MessagePreview NVARCHAR(100) NOT NULL,
    IsRead         BIT           NOT NULL CONSTRAINT DF_Notif_IsRead DEFAULT 0,
    CreatedAt      DATETIME2     NOT NULL CONSTRAINT DF_Notif_Created DEFAULT SYSUTCDATETIME()
);
CREATE INDEX IX_Notifications_Recipient ON dbo.Notifications(RecipientId, IsRead, CreatedAt DESC);
GO


DECLARE @pw NVARCHAR(100) = N'$2b$11$b2m7oT/e3DpZhEjmcF2kV.KbEWPi4qJGePgNNI1fP4PqPcmyvIPEm';

INSERT INTO dbo.Users (Username, PasswordHash, FirstName, LastName, BirthDate, Gender, Phone, Address, PhotoPath) VALUES
(N'budi',  @pw, N'Budi',  N'Santoso', '2000-05-14', N'Male',   N'081234567890', N'Jl. Kemanggisan Raya No. 10, Jakarta Barat', NULL),
(N'sari',  @pw, N'Sari',  N'Wijaya',  '2001-09-03', N'Female', N'081298765432', N'Jl. Syahdan No. 5, Jakarta Barat',           NULL),
(N'andi',  @pw, N'Andi',  N'Pratama', '1999-12-21', N'Male',   N'085711223344', N'Jl. Anggrek Neli Murni No. 2, Jakarta Barat', NULL);

INSERT INTO dbo.Products (SellerId, Name, Price, Description, IsSold, CreatedAt) VALUES
(1, N'Raket Padel Metalbone CTRL',      2500000, N'Raket padel kondisi baru, belum pernah dipakai, lengkap dengan cover.', 0, DATEADD(DAY,-6,SYSUTCDATETIME())),
(1, N'Sepatu Lari Nike Pegasus 40',     1200000, N'Ukuran 42, dipakai 3 bulan, kondisi masih sangat bagus.',               0, DATEADD(DAY,-5,SYSUTCDATETIME())),
(1, N'Kamera Mirrorless Sony A6000',    6500000, N'Include lensa kit 16-50mm, tas, dan 2 baterai.',                        1, DATEADD(DAY,-9,SYSUTCDATETIME())),
(2, N'Laptop Asus Vivobook 14',         7800000, N'RAM 16GB, SSD 512GB, baterai awet, mulus tanpa lecet.',                 0, DATEADD(DAY,-4,SYSUTCDATETIME())),
(2, N'Buku Algoritma dan Struktur Data', 150000, N'Buku kuliah semester 3, ada sedikit coretan pensil.',                     0, DATEADD(DAY,-3,SYSUTCDATETIME())),
(2, N'Headphone Sony WH-1000XM4',       2900000, N'Noise cancelling, fullset dengan box asli.',                            0, DATEADD(DAY,-2,SYSUTCDATETIME())),
(3, N'Sepeda Lipat Pacific 16 inch',    1800000, N'Jarang dipakai, rem dan gear normal.',                                  0, DATEADD(DAY,-8,SYSUTCDATETIME())),
(3, N'Jaket Almamater Binus Size L',     175000, N'Bersih, tidak ada noda.',                                               0, DATEADD(DAY,-1,SYSUTCDATETIME()));

/* Path gambar: samakan dengan folder wwwroot/uploads di API kamu */
INSERT INTO dbo.ProductImages (ProductId, Path, SortOrder) VALUES
(1, N'/uploads/seed/raket-1.jpg', 0), (1, N'/uploads/seed/raket-2.jpg', 1),
(2, N'/uploads/seed/sepatu-1.jpg', 0),
(3, N'/uploads/seed/kamera-1.jpg', 0), (3, N'/uploads/seed/kamera-2.jpg', 1),
(4, N'/uploads/seed/laptop-1.jpg', 0),
(5, N'/uploads/seed/buku-1.jpg', 0),
(6, N'/uploads/seed/headphone-1.jpg', 0),
(7, N'/uploads/seed/sepeda-1.jpg', 0),
(8, N'/uploads/seed/jaket-1.jpg', 0);

INSERT INTO dbo.Comments (ProductId, UserId, Text, CreatedAt) VALUES
(1, 2, N'Apakah harga masih bisa nego?',               DATEADD(MINUTE,-120,SYSUTCDATETIME())),
(1, 3, N'Bisa COD di area Kemanggisan?',               DATEADD(MINUTE,-45,SYSUTCDATETIME())),
(4, 1, N'Masih ada garansi resmi?',                    DATEADD(MINUTE,-30,SYSUTCDATETIME())),
(6, 3, N'Baterainya masih tahan berapa jam?',          DATEADD(MINUTE,-10,SYSUTCDATETIME()));

INSERT INTO dbo.Notifications (RecipientId, SenderId, ProductId, MessagePreview, IsRead, CreatedAt) VALUES
(1, 2, 1, N'Apakah harga masih bisa nego?',            0, DATEADD(MINUTE,-120,SYSUTCDATETIME())),
(1, 3, 1, N'Bisa COD di area Kemanggisan?',            0, DATEADD(MINUTE,-45,SYSUTCDATETIME())),
(2, 1, 4, N'Masih ada garansi resmi?',                 0, DATEADD(MINUTE,-30,SYSUTCDATETIME())),
(2, 3, 6, N'Baterainya masih tahan berapa jam?',       0, DATEADD(MINUTE,-10,SYSUTCDATETIME()));
GO
