using System.IO;

namespace B18._3_StreamReaderUsing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = "regels.txt";
            
            // Schrijf eerst 5 regels
            string[] regels = { "Eerste regel", "Tweede regel", "Derde regel", "Vierde regel", "Vijfde regel" };
            File.WriteAllLines(path, regels);
            
            // Lees regel voor regel met using-block
            Console.WriteLine("Inhoud regel-per-regel:");
            using (StreamReader sr = new StreamReader(path))
            {
                string? regel;
                int nr = 1;
                while ((regel = sr.ReadLine()) != null)
                {
                    Console.WriteLine($"Regel {nr}: {regel}");
                    nr++;
                }
            }  // <-- Dispose() automatisch
            
            Console.WriteLine("\nBestand vrijgegeven door using-block!");
        }
    }
}
