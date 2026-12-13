
CREATE TABLE Personeller
(
    PersonelID INT IDENTITY(1,1) PRIMARY KEY,
    AdSoyad NVARCHAR(100),
    TC NVARCHAR(11),
    Unvan NVARCHAR(50),
    BrutMaas DECIMAL(18,2),
    NetMaas DECIMAL(18,2)
);
