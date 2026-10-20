using System.Runtime.CompilerServices;

namespace Azusayumi.Core.Search
{
    public static class SearchParameters
    {
#if TUNING
        public static ushort TTAgingIncrement   { get; set; } = 3;
        public static short  HistoryDecayFactor { get; set; } = 11;
        public static int    LmrDepth           { get; set; } = 2;
        public static int    LmrMoveCount       { get; set; } = 2;
        public static int    NmpDepth           { get; set; } = 4;
        public static int    NmpDivisor         { get; set; } = 4;
        public static int    NmpOffset          { get; set; } = 2;
        public static int    FutilityDepth      { get; set; } = 3;
        public static int    FutilityMargin     { get; set; } = 300;
        public static double LmrScale
        {
            get; set { field = value; SetLmrReductions(_lmrReductions); }
        } = 0.37025872997033804;
        public static double LmrOffset
        {
            get; set { field = value; SetLmrReductions(_lmrReductions); }
        } = 1.097383164412364;
#else
        internal const ushort TTAgingIncrement   = 3;
        internal const short  HistoryDecayFactor = 11;
        internal const int    LmrDepth           = 2;
        internal const int    LmrMoveCount       = 2;
        internal const int    NmpDepth           = 4;
        internal const int    NmpDivisor         = 4;
        internal const int    NmpOffset          = 2;
        internal const int    FutilityDepth      = 3;
        internal const int    FutilityMargin     = 300;
        private  const double LmrScale           = 0.37025872997033804;
        private  const double LmrOffset          = 1.097383164412364;
#endif

        private static readonly int[] _lmrReductions = GenerateLmrReductions();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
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
