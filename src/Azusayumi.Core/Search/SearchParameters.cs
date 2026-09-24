namespace Azusayumi.Core.Search
{
    public static class SearchParameters
    {
#if TUNING
        public static ushort TTAgingIncrement   { get; set; } = 4;
        public static short  HistoryDecayFactor { get; set; } = 8;
#else
        internal const ushort TTAgingIncrement   = 4;
        internal const short  HistoryDecayFactor = 8;
#endif
    }
}
