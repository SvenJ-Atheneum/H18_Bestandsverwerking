using System.IO;

namespace E18._1_DagboekApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string dagboekPath = "dagboek.txt";
            
            try
            {
                // 1. Controleer of bestand bestaat
                if (!File.Exists(dagboekPath))
                {
                    File.Create(dagboekPath).Close();
                    Console.WriteLine("Nieuw dagboek aangemaakt!");
                }
                
                // 2. Toon huidige dagboek
                Console.WriteLine("=== Dagboek ===");
                int totaalEntries = 0;
                using (StreamReader reader = new StreamReader(dagboekPath))
                {
                    string? regel;
                    while ((regel = reader.ReadLine()) != null)
                    {
                        Console.WriteLine(regel);
                        if (regel.StartsWith("[")) totaalEntries++;
                    }
                }
                
                // 3. Vraag nieuwe entry
                Console.Write("\nGeef je nieuwe dagboek-schrijfsel: ");
                string entry = Console.ReadLine() ?? "";
                
                // 4. Voeg toe met timestamp
                using (StreamWriter writer = new StreamWriter(dagboekPath, append: true))
                {
                    writer.WriteLine($"\n[{DateTime.Now:dd/MM/yyyy HH:mm}]");
                    writer.WriteLine(entry);
                }
                
                Console.WriteLine($"\nEntry toegevoegd! Totaal entries: {totaalEntries + 1}");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Dagboek niet gevonden!");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"I/O Fout: {ex.Message}");
            }
        }
    }
}
