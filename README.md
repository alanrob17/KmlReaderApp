# KML Reader application

After you run this program you need to update the GeoLocation field:

```bash
    UPDATE Location
        SET GeoLocation = geography::Point(Latitude, Longitude, 4326)
        WHERE Latitude IS NOT NULL AND Longitude IS NOT NULL
```

**Note:** 4326 is a SRID (Spatial Reference ID). 4326 = WGS84 (standard GPS coordinate system - most common)

Check that the operation completed successfully:

```bash
-- Check if GeoLocation was populated correctly
    SELECT 
        LocationId,
        Latitude,
        Longitude,
        GeoLocation.ToString() AS GeoLocation_WKT,
        GeoLocation.Lat AS GeoLat,
        GeoLocation.Long AS GeoLong
    FROM Location
    WHERE GeoLocation IS NOT NULL
```

Create a spatial index on GeoLocation:

```bash
CREATE SPATIAL INDEX SIndx_Location_GeoLocation ON Location(GeoLocation)
```

## Database scripts

```bash
USE [LocationDB]
GO
/****** Object:  User [alanr]    Script Date: 25/04/2026 1:22:42 PM ******/
CREATE USER [alanr] FOR LOGIN [alanr] WITH DEFAULT_SCHEMA=[dbo]
GO
/****** Object:  UserDefinedTableType [dbo].[LocationTableType]    Script Date: 25/04/2026 1:22:42 PM ******/
CREATE TYPE [dbo].[LocationTableType] AS TABLE(
	[LocationId] [int] NOT NULL,
	[Name] [nvarchar](50) NULL,
	[PDate] [nvarchar](50) NOT NULL,
	[Coord] [nvarchar](50) NOT NULL,
	[Latitude] [float] NULL,
	[Longitude] [float] NULL,
	[Altitude] [int] NULL,
	[Description] [nvarchar](max) NULL,
	[StyleUrl] [nvarchar](100) NULL,
	[RealTime] [datetime] NULL,
	[Country] [nvarchar](100) NULL,
	[GeoLocation] [geography] NULL
)
GO
/****** Object:  Table [dbo].[Location]    Script Date: 25/04/2026 1:22:42 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Location](
	[LocationId] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](50) NULL,
	[PDate] [nvarchar](50) NOT NULL,
	[Coord] [nvarchar](50) NOT NULL,
	[Latitude] [float] NULL,
	[Longitude] [float] NULL,
	[Altitude] [int] NULL,
	[Description] [nvarchar](max) NULL,
	[StyleUrl] [nvarchar](100) NULL,
	[RealTime] [datetime] NULL,
	[Country] [nvarchar](100) NULL,
	[GeoLocation] [geography] NULL,
 CONSTRAINT [PK_Location3] PRIMARY KEY CLUSTERED 
(
	[LocationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  StoredProcedure [dbo].[adm_InsertLocations]    Script Date: 25/04/2026 1:22:42 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[adm_InsertLocations]
        @locations dbo.LocationTableType READONLY
    AS
    BEGIN
        SET NOCOUNT ON;

        INSERT INTO Location (LocationId, Name, PDate, Coord, Latitude, Longitude, Altitude, Description, StyleUrl, RealTime, Country, GeoLocation)
        SELECT t.LocationId, t.Name, t.PDate, t.Coord, t.Latitude, t.Longitude, t.Altitude, t.Description, t.StyleUrl, t.RealTime, t.Country, t.GeoLocation
        FROM @locations t;
    END
GO
```
