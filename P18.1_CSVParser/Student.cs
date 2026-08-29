namespace P18._1_CSVParser
{
    internal class Student
    {
        public string Naam { get; set; } = "";
        public int Leeftijd { get; set; }
        public string Klas { get; set; } = "";
        
        public static Student? ParseCSV(string line)
        {
            string[] parts = line.Split(',');
            if (parts.Length != 3) return null;
            
            return new Student
            {
                Naam = parts[0].Trim(),
                Leeftijd = int.Parse(parts[1].Trim()),
                Klas = parts[2].Trim()
            };
        }
    }
}
