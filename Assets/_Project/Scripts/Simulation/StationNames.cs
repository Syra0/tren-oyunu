namespace TrenOyunu.Simulation
{
    /// <summary>Station names as the player reads them, with Turkish letters.</summary>
    public static class StationNames
    {
        public static string Of(Station station)
        {
            switch (station)
            {
                case Station.Dag: return "Dağ";
                case Station.Gol: return "Göl";
                case Station.Merkez: return "Merkez";
                case Station.Orman: return "Orman";
                case Station.Liman: return "Liman";
                default: return "Sahil";
            }
        }
    }
}
