using Dapper;
using FastMember;
using KmlReader.Models;
using KmlReader.Components;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace KmlReader.Data
{
    public class Bulk
    {
        public static void BulkInsert(List<Location> locations)
        {
            using (SqlConnection cn = new SqlConnection(AppSettings.Instance.ConnectString))
            {
                cn.Open();

                // Create a SqlBulkCopy object
                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(cn))
                {
                    bulkCopy.DestinationTableName = "Location";

                    // Use FastMember to create an ObjectReader from the list of Location objects
                    // Install-Package FastMember
                    using (ObjectReader reader = ObjectReader.Create(locations))
                    {
                        // Set up the column mappings between the ObjectReader and the SQL Server table
                        bulkCopy.ColumnMappings.Add("LocationId", "LocationId");
                        bulkCopy.ColumnMappings.Add("Name", "Name");
                        bulkCopy.ColumnMappings.Add("PDate", "PDate");
                        bulkCopy.ColumnMappings.Add("Coord", "Coord");
                        bulkCopy.ColumnMappings.Add("Latitude", "Latitude");
                        bulkCopy.ColumnMappings.Add("Longitude", "Longitude");
                        bulkCopy.ColumnMappings.Add("Altitude", "Altitude");
                        bulkCopy.ColumnMappings.Add("Description", "Description");
                        bulkCopy.ColumnMappings.Add("StyleUrl", "StyleUrl");
                        bulkCopy.ColumnMappings.Add("RealTime", "RealTime");
                        bulkCopy.ColumnMappings.Add("Country", "Country");
                        bulkCopy.ColumnMappings.Add("GeoLocation", "GeoLocation");
                        // Write the data to the SQL Server table
                        bulkCopy.WriteToServer(reader);
                    }
                }
            }
        }
    }
}
