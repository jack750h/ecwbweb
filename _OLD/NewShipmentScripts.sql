USE BerryTrack_ECWB;
GO
CREATE OR ALTER PROCEDURE spGetTrailerNumbers
AS
BEGIN
	BEGIN TRY
		SELECT DISTINCT UPPER(TrailerNumber)TrailerNumber FROM ShipmentInformation;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
USE BerryTrack_ECWB;
GO
CREATE OR ALTER PROCEDURE spGetShipmentInformation
	@TrailerNumber VARCHAR(50)
AS
BEGIN
	BEGIN TRY
		SELECT 
			ShipmentInformation.InfoID, 
			ShipmentInformation.TrailerNumber, 
			ShipmentInformation.CustomerID, 
			Customer.Name,
			ShipmentInformation.ContainerTareWeight, 
			ShipmentInformation.SealNumber, 
			ShipmentInformation.TemperatureMonitorNumber, 
			ShipmentInformation.BolNumber, 
			ShipmentInformation.CreatedAt, 
			ShipmentInformation.Completed,
			ShipmentScans.ScanID,
			ShipmentScans.Scan,
			ShipmentScans.ScannedAt
		FROM 
			ShipmentInformation
			INNER JOIN
			ShipmentScans
			ON ShipmentInformation.TrailerNumber = ShipmentScans.TrailerNumber
			INNER JOIN
			Customer
			ON ShipmentInformation.CustomerID = Customer.CustomerID
		WHERE
			ShipmentInformation.TrailerNumber = @TrailerNumber
		GROUP BY
			ShipmentInformation.InfoID, 
			ShipmentInformation.CustomerID, 
			ShipmentInformation.TrailerNumber, 
			ShipmentInformation.ContainerTareWeight, 
			ShipmentInformation.SealNumber, 
			ShipmentInformation.BolNumber, 
			ShipmentInformation.TemperatureMonitorNumber, 
			ShipmentInformation.CreatedAt, 
			ShipmentInformation.Completed, 
			ShipmentScans.ScanID, 
			ShipmentScans.Scan, 
			ShipmentScans.ScannedAt,
			Customer.Name
		ORDER BY
			ShipmentInformation.InfoID, 
			ShipmentScans.ScanID, 
			ShipmentInformation.CreatedAt, 
			ShipmentScans.ScannedAt;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
USE BerryTrack_ECWB;
GO
CREATE OR ALTER PROCEDURE spAddItemToShipment
	@Scan VARCHAR(10),
	@TrailerNumber VARCHAR(50),
	@BOLNo VARCHAR(50)
AS
BEGIN
	BEGIN TRY
		BEGIN TRANSACTION
			INSERT INTO ShipmentScans(Scan, ScannedAt, TrailerNumber, BolNumber) VALUES (@Scan, GETDATE(), @TrailerNumber, @BOLNo);

			INSERT INTO PrintItems2(ReadyToPrint, TransNo, PalletNo, TrailerNo, CustomerID, insDateTime)
			VALUES ('Y', @TrailerNumber, @Scan, @TrailerNumber, 0, GETDATE());
		COMMIT TRANSACTION
	END TRY
	BEGIN CATCH
		ROLLBACK TRANSACTION
		THROW;
	END CATCH
END
GO
USE BerryTrack_ECWB;
GO
CREATE OR ALTER PROCEDURE spCreateShipmentWithScan
	@TrailerNumber VARCHAR(50),
	@CustomerID INT,
	@ContainerTareWeight DECIMAL(10,5),
	@SealNumber VARCHAR(50),
	@TempuratureMonitorNumber VARCHAR(50),
	@BOLNo VARCHAR(50),
	@Scan VARCHAR(50)
AS
BEGIN
	BEGIN TRY
		BEGIN TRANSACTION;
			INSERT INTO ShipmentInformation(TrailerNumber, CustomerID, ContainerTareWeight, SealNumber, TemperatureMonitorNumber, BolNumber, CreatedAt, Completed)
			VALUES (@TrailerNumber, @CustomerID, @ContainerTareWeight, @SealNumber, @TempuratureMonitorNumber, @BOLNo, GETDATE(), 1);

			INSERT INTO ShipmentScans(Scan, ScannedAt, TrailerNumber, BolNumber) VALUES (@Scan, GETDATE(), @TrailerNumber, @BOLNo);

			INSERT INTO PrintItems2(ReadyToPrint, TransNo, PalletNo, TrailerNo, CustomerID, insDateTime)
			VALUES ('Y', @TrailerNumber, @Scan, @TrailerNumber, @CustomerID, GETDATE());

			INSERT INTO PrintTable2 VALUES ('N', @TrailerNumber, 6, GETDATE());
		COMMIT TRANSACTION;
	END TRY
	BEGIN CATCH
		ROLLBACK TRANSACTION;
		THROW;
	END CATCH
END
GO
USE BerryTrack_ECWB;
GO
CREATE PROCEDURE spGetBarcodeCount
	@Barcode VARCHAR(10)
AS
BEGIN
	BEGIN TRY
		SELECT COUNT(*) FROM ShipmentScans WHERE Scan = @Barcode;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
USE BerryTrack_ECWB;
GO
CREATE PROCEDURE spGetBinPalletCount
	@Barcode VARCHAR(10)
AS
BEGIN
	BEGIN TRY
		DECLARE @Count INT = 0;

		IF(LEN(@Barcode) = 8)
		BEGIN
			SELECT @Count += COUNT(*) FROM Production WHERE BinId = @Barcode AND Flag = 0;
		END
		ELSE
		BEGIN
			SELECT @Count += COUNT(*) FROM Production30Pound WHERE PalletNo = @Barcode AND Flag = 0;
		END

		SELECT @Count;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
USE BerryTrack_ECWB;
GO
CREATE PROCEDURE spQueueForReprint
	@TrailerNo VARCHAR(50)
AS
BEGIN
	BEGIN TRY
		DECLARE @TransNo VARCHAR(50);

		SELECT @TransNo = TransNo FROM PrintItems2 WHERE TrailerNo = @TrailerNo;

		UPDATE PrintTable2 SET ReadyToPrint = 'Y' WHERE TransNo = @TransNo;
	END TRY
	BEGIN CATCH
		THROW;
	END CATCH
END
GO
