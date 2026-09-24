namespace Azusayumi.Core.Search
{
    public static class SearchParameters
    {
#if TUNING
        public static ushort TTAgingIncrement   { get; set; } = 4;
        public static short  HistoryDecayFactor { get; set; } = 8;
        public static int    LmrDepth           { get; set; } = 4;
        public static int    LmrMoveCount       { get; set; } = 4;
        public static double LmrScale
        {
            get; set { field = value; SetLmrReductions(_lmrReductions); }
        } = 0.30;
        public static double LmrOffset
        {
            get; set { field = value; SetLmrReductions(_lmrReductions); }
        } = 1.0;
#else
        internal const ushort TTAgingIncrement   = 4;
        internal const short  HistoryDecayFactor = 8;
        internal const int    LmrDepth           = 4;
        internal const int    LmrMoveCount       = 4;
        private  const double LmrScale           = 0.30;
        private  const double LmrOffset          = 1.0;
#endif

        private static readonly int[] _lmrReductions = GenerateLmrReductions();

        internal static int GetLmrReduction(int depth, int moveCount)
        {
            return _lmrReductions[(moveCount << 6) | depth];
        }

        private static int[] GenerateLmrReductions()
        {
            int[] table = new int[SearchWorker.MaxPly * 256];
            SetLmrReductions(table);
            return table;
        }

        private static void SetLmrReductions(int[] table)
        {
            for (int depth = 1; depth < SearchWorker.MaxPly; depth++)
            {
                for (int moveCount = 1; moveCount < 256; moveCount++)
                {
                    double reduction = (LmrScale * Math.Log(depth) * Math.Log(moveCount)) + LmrOffset;
                    table[(moveCount << 6) | depth] = (int)Math.Round(reduction, MidpointRounding.AwayFromZero);
                }
            }
        }
    }
}
