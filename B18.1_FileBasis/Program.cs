using System.IO;

namespace B18._1_FileBasis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = "input.txt";
            
            // Schrijf naar bestand
            File.WriteAllText(path, "Eerste regel\nTweede regel\n");
            
            // Lees uit bestand
            string inhoud = File.ReadAllText(path);
            Console.WriteLine("Inhoud na WriteAllText:");
            Console.WriteLine(inhoud);
            
            // Voeg toe (append)
            File.AppendAllText(path, "Derde regel (toegevoegd)\n");
            
            // Lees opnieuw
            Console.WriteLine("\nInhoud na AppendAllText:");
            Console.WriteLine(File.ReadAllText(path));
        }
    }
}
