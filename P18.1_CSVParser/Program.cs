using System.IO;

namespace P18._1_CSVParser
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string csvPad = "students.csv";
            
            // Schrijf voorbeeld CSV
            string[] csvLines = {
                "Naam,Leeftijd,Klas",
                "Alice,18,6APD",
                "Bob,17,5APD",
                "Charlie,19,6APD",
                "Diana,16,4APD",
                "Eva,18,6APD"
            };
            File.WriteAllLines(csvPad, csvLines);
            
            List<Student> students = new List<Student>();
            
            try
            {
                using (StreamReader reader = new StreamReader(csvPad))
                {
                    string? headerLine = reader.ReadLine();  // Skip header
                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        Student? student = Student.ParseCSV(line);
                        if (student != null) students.Add(student);
                    }
                }
                
                // Sorteer op leeftijd
                students.Sort((a, b) => a.Leeftijd.CompareTo(b.Leeftijd));
                
                Console.WriteLine("=== Students (gesorteerd op leeftijd) ===");
                foreach (Student s in students)
                {
                    Console.WriteLine($"  {s.Naam} ({s.Leeftijd}) - {s.Klas}");
                }
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Format fout: {ex.Message}");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("CSV bestand niet gevonden!");
            }
        }
    }
}
