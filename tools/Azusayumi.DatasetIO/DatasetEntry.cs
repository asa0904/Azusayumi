using Azusayumi.Core.GameLogic;

namespace Azusayumi.DatasetIO
{
    public readonly record struct DatasetEntry(BoardSnapshot BoardSnapshot, float Result)
    {
        public const int Size = 69;
    }
}
