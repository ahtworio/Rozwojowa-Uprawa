namespace Rozwojowa_Uprawa.src.Game
{
    // The game counts soil in its own simple numbers. Everything the player reads goes through here first,
    // so it comes out in the units a real gardener would measure. For loam; sources: docs/DESIGN.md, appendix.
    public static class SoilUnits
    {
        public static double Moisture(double water) => 12 + 2 * water;                  // % of the soil's volume
        public static double Density(double compactness) => 0.95 + 0.01 * compactness;  // g/cm³ of dry soil
        public static double Nitrogen(double fertility) => 0.2 * fertility;             // g/m²
    }
}
