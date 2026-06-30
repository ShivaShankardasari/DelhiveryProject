IF DB_ID('DelhiveryDSIP') IS NULL
BEGIN
    CREATE DATABASE DelhiveryDSIP;
END
GO

USE DelhiveryDSIP;
GO

IF NOT EXISTS
(
    SELECT *
    FROM sys.tables
    WHERE name='Shipments'
)
BEGIN

CREATE TABLE Shipments
(
    ShipmentId INT IDENTITY(1,1) PRIMARY KEY,

    AWBNumber NVARCHAR(20) NOT NULL UNIQUE,

    SenderName NVARCHAR(100) NOT NULL,

    ReceiverName NVARCHAR(100) NOT NULL,

    Origin NVARCHAR(100) NOT NULL,

    Destination NVARCHAR(100) NOT NULL,

    WeightKg DECIMAL(8,2) NOT NULL
    CHECK(WeightKg>0),

    Status NVARCHAR(30)
    DEFAULT 'Booked',

    BookedAt DATETIME
    DEFAULT GETDATE(),

    DeliveredAt DATETIME NULL
);

END
GO


----------------STORED PROCUDURE FOR  GETALLSHIPMENTS---


CREATE OR ALTER PROCEDURE usp_GetAllShipments
AS
BEGIN

SELECT *
FROM Shipments
ORDER BY BookedAt DESC;

END
GO


--STORED PROCUDURE FOR GETTOING BY AWB NUMBER


CREATE OR ALTER PROCEDURE usp_GetShipmentByAWB

@AWBNumber NVARCHAR(20)

AS
BEGIN

SELECT *

FROM Shipments

WHERE AWBNumber=@AWBNumber;

END
GO



--UPDATE THE STATUS
CREATE OR ALTER PROCEDURE usp_UpdateShipmentStatus

@AWBNumber NVARCHAR(20),

@NewStatus NVARCHAR(30)

AS

BEGIN

UPDATE Shipments

SET

Status=@NewStatus,

DeliveredAt=
CASE

WHEN @NewStatus='Delivered'

THEN GETDATE()

ELSE DeliveredAt

END

WHERE AWBNumber=@AWBNumber;

END

GO

select * from Shipments