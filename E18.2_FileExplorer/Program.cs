using System.IO;

namespace E18._2_FileExplorer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef een map-path: ");
            string mapPad = Console.ReadLine() ?? "";
            
            if (string.IsNullOrWhiteSpace(mapPad))
                mapPad = Directory.GetCurrentDirectory();
            
            try
            {
                if (!Directory.Exists(mapPad))
                {
                    Console.WriteLine($"Map '{mapPad}' niet gevonden!");
                    return;
                }
                
                Console.WriteLine($"\n=== Inhoud van {mapPad} ===\n");
                
                long totaleGrootte = 0;
                int aantalBestanden = 0;
                
                foreach (string file in Directory.GetFiles(mapPad))
                {
                    FileInfo info = new FileInfo(file);
                    double kb = info.Length / 1024.0;
                    
                    Console.WriteLine($"  {info.Name}");
                    Console.WriteLine($"    Grootte: {kb:F2} KB");
                    Console.WriteLine($"    Extensie: {info.Extension}");
                    Console.WriteLine($"    Aangemaakt: {info.CreationTime:dd/MM/yyyy HH:mm}");
                    Console.WriteLine();
                    
                    totaleGrootte += info.Length;
                    aantalBestanden++;
                }
                
                Console.WriteLine($"=== TOTAAL ===");
                Console.WriteLine($"Bestanden: {aantalBestanden}");
                Console.WriteLine($"Totale grootte: {totaleGrootte / 1024.0:F2} KB");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Map niet gevonden!");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Geen toegangsrechten!");
            }
        }
    }
}
