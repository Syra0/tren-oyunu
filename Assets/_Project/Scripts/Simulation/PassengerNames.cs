namespace TrenOyunu.Simulation
{
    /// <summary>First names for the passengers.</summary>
    public static class PassengerNames
    {
        private static readonly string[] Names =
        {
            "Ada", "Ahmet", "Asya", "Ayşe", "Barış", "Burak", "Can", "Cem", "Çağla", "Defne", "Deniz", "Ece", "Elif", "Emre",
            "Fatma", "Gizem", "Hakan", "İpek", "Kerem", "Leyla", "Mehmet", "Merve", "Murat", "Nehir", "Onur", "Özge", "Pelin",
            "Selin", "Şule", "Umut", "Yasemin", "Zeynep"
        };

        /// <summary>Steps of 11 use every name once before one comes again.</summary>
        public static string Of(int number) => Names[number * 11 % Names.Length];
    }
}
