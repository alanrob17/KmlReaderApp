using KmlReader.Models;
using System.Text.Json;
using System.Xml;
using KmlReader.Data;
using System.Globalization;

namespace KmlReader
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string kmlFilePath = Environment.CurrentDirectory + @"\LocationHistory.kml";

            try
            {
                List<Location> locations = ReadKmlFileStreaming(kmlFilePath);

                Console.WriteLine($"Loaded {locations.Count} locations\n");

                SetupLocations(locations);

                Bulk.BulkInsert(locations);
                
                Console.WriteLine("Data loading finished.");

                var outputFile = Path.GetFileNameWithoutExtension(kmlFilePath) + ".json";
                string jsonString = JsonSerializer.Serialize(locations, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(outputFile, jsonString);
 
                Console.WriteLine($"Locations saved to: {outputFile}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private static List<Location> SetupLocations(List<Location> locations)
        {
            foreach(var l in locations)
            {
                var (longitude, latitude, altitude) = ParseCoord(l.Coord);
                l.Latitude = latitude;
                l.Longitude = longitude;
                l.Altitude = (int)(altitude ?? 0);
                l.Description = string.Empty;
                l.StyleUrl = string.Empty;
                l.RealTime = DateTime.Now;
                l.Country = string.Empty;
                l.RealTime = GetDate(l.PDate);
                //l.GeoLocation = string.Empty;
            }

            return locations;
        }

        private static DateTime GetDate(string pDate)
        {
            // 2019-03-12T05:31:43Z
            // The 'Z' at the end indicates UTC time
            return DateTime.Parse(pDate, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
        }

        static (float longitude, float latitude, float? altitude) ParseCoord(string coordString)
        {
            string[] parts = coordString.Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            float longitude = 0;
            float latitude = 0;
            float? altitude = null;

            if (parts.Length >= 2)
            {
                float.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out longitude);
                float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out latitude);

                if (parts.Length >= 3)
                {
                    float alt;
                    if (float.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out alt))
                        altitude = alt;
                }
            }

            return (longitude, latitude, altitude);
        }
        static List<Location> ReadKmlFileStreaming(string filePath)
        {
            var locations = new List<Location>();
            int locationId = 1;

            using (XmlReader reader = XmlReader.Create(filePath))
            {
                string pDate = null;
                string currentCoord = null;
                bool insideTrack = false;

                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element)
                    {
                        // Check if we're inside a Track element
                        if (reader.Name == "gx:Track")
                        {
                            insideTrack = true;
                        }
                        // Read when elements
                        else if (insideTrack && reader.Name == "when")
                        {
                            pDate = reader.ReadElementContentAsString();
                        }
                        // Read coord elements
                        else if (insideTrack && reader.Name == "gx:coord")
                        {
                            currentCoord = reader.ReadElementContentAsString();

                            // When we have both when and coord, create a Location
                            if (pDate != null && currentCoord != null)
                            {
                                locations.Add(new Location
                                {
                                    LocationId = locationId++,
                                    PDate = pDate,
                                    Coord = currentCoord
                                });

                                // Reset for next pair
                                pDate = null;
                                currentCoord = null;
                            }
                        }
                    }
                    else if (reader.NodeType == XmlNodeType.EndElement && reader.Name == "gx:Track")
                    {
                        insideTrack = false;
                    }
                }
            }

            return locations;
        }
    }
}
