using System.IO;

namespace P18._2_BinaireGameSave
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string savePad = "save.dat";
            
            // Maak 3 spelers
            Speler[] spelers = {
                new Speler("Hero", 15, 100.5, true),
                new Speler("Mage", 12, 75.0, true),
                new Speler("Rogue", 18, 0.0, false)  // Dood :(
            };
            
            // BINAIR SCHRIJVEN
            var fs = File.Open(savePad, FileMode.Create);
            using (BinaryWriter writer = new BinaryWriter(fs))
            {
                writer.Write(spelers.Length);  // Aantal eerst
                foreach (Speler s in spelers)
                {
                    writer.Write(s.Naam);    // string
                    writer.Write(s.Level);   // int
                    writer.Write(s.HP);      // double
                    writer.Write(s.Alive);   // bool
                }
            }
            Console.WriteLine($"Save geschreven naar {savePad}");
            Console.WriteLine($"Grootte: {new FileInfo(savePad).Length} bytes\n");
            
            // BINAIR LEZEN (EXACT zelfde volgorde!)
            var fs2 = File.Open(savePad, FileMode.Open);
            using (BinaryReader reader = new BinaryReader(fs2))
            {
                int aantal = reader.ReadInt32();
                Console.WriteLine($"=== {aantal} Spelers geladen ===");
                
                for (int i = 0; i < aantal; i++)
                {
                    string naam = reader.ReadString();
                    int level = reader.ReadInt32();
                    double hp = reader.ReadDouble();
                    bool alive = reader.ReadBoolean();
                    
                    string status = alive ? "Alive" : "Dead";
                    Console.WriteLine($"  {naam}: Lvl {level}, HP {hp}, {status}");
                }
            }
            
            // WAARSCHUWING: ALS JE VOLGORDE WISSELT -> EndOfStreamException!
            // Probeer eens ReadInt32 voor ReadString te plaatsen -> CRASH!
        }
    }
}
