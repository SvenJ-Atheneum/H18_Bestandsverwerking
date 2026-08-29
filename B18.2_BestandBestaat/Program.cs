using System.IO;

namespace B18._2_BestandBestaat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string mapPad = "data";
            string bestandsPad = Path.Combine(mapPad, "test.txt");
            
            // Map aanmaken indien niet bestaat
            if (!Directory.Exists(mapPad))
            {
                Directory.CreateDirectory(mapPad);
                Console.WriteLine($"Map '{mapPad}' aangemaakt.");
            }
            
            // Bestand aanmaken indien niet bestaat
            if (!File.Exists(bestandsPad))
            {
                File.WriteAllText(bestandsPad, "Hallo wereld!");
                Console.WriteLine($"Bestand '{bestandsPad}' aangemaakt.");
            }
            else
            {
                Console.WriteLine($"Bestand '{bestandsPad}' bestaat al.");
            }
            
            // Toon alle bestanden in de map
            Console.WriteLine($"\nBestanden in '{mapPad}':");
            foreach (string file in Directory.GetFiles(mapPad))
            {
                Console.WriteLine($"  - {file}");
            }
        }
    }
}
