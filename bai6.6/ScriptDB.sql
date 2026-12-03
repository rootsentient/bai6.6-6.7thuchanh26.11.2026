IF DB_ID(N'BankAtmDemo') IS NULL CREATE DATABASE BankAtmDemo;
GO
USE BankAtmDemo;
GO
IF OBJECT_ID(N'dbo.AtmStations', N'U') IS NULL
BEGIN
 CREATE TABLE dbo.AtmStations (
  StationId NVARCHAR(30) PRIMARY KEY,
  Address NVARCHAR(250) NOT NULL,
  CashBalance DECIMAL(18,2) NOT NULL CHECK (CashBalance >= 0),
  Status NVARCHAR(50) NOT NULL,
  ImagePath NVARCHAR(1000) NOT NULL DEFAULT N''
 );
 INSERT dbo.AtmStations VALUES (N'ATM001',N'Cầu Giấy, Hà Nội',450000000,N'Hoạt động',N''), (N'ATM002',N'Hà Đông, Hà Nội',120000000,N'Bảo trì',N''), (N'ATM003',N'Đống Đa, Hà Nội',320000000,N'Hoạt động',N'');
END;
GO
