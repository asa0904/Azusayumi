namespace Azusayumi.Core.Search
{
    public class SearchSettings
    {
        public int Threads { get; init; } = 1;

        public int HashSizeMB { get; init; } = 32;

        public bool PonderEnabled { get; set; }

        public int PVCount { get; set; } = 1;
    }
}
