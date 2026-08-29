namespace P18._2_BinaireGameSave
{
    internal class Speler
    {
        public string Naam { get; set; }
        public int Level { get; set; }
        public double HP { get; set; }
        public bool Alive { get; set; }
        
        public Speler(string naam, int level, double hp, bool alive)
        {
            Naam = naam;
            Level = level;
            HP = hp;
            Alive = alive;
        }
    }
}
