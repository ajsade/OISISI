namespace Core.Utils
{
    // Pomocne metode za CSV: lista Id-jeva <-> jedan tekst "1;5;7"
    public static class Ids
    {
        // [1,5,7] -> "1;5;7"
        public static string Spoji(IEnumerable<int> ids)
        {
            return string.Join(";", ids);
        }

        // "1;5;7" -> [1,5,7]; prazan tekst -> prazna lista
        public static List<int> Razdvoji(string tekst)
        {
            if (string.IsNullOrWhiteSpace(tekst))
            {
                return new List<int>();
            }

            return tekst.Split(';').Select(int.Parse).ToList();
        }
    }
}