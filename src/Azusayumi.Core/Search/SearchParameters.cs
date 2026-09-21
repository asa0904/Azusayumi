namespace Azusayumi.Core.Search
{
#if TUNING
    public static class SearchParameters
    {
        public static ushort TTAgingIncrement   { get; set; } = 4;
        public static short  HistoryDecayFactor { get; set; } = 8;
    }
#else
    internal static class SearchParameters
    {
        internal const ushort TTAgingIncrement   = 4;
        internal const short  HistoryDecayFactor = 8;
    }
#endif
}
