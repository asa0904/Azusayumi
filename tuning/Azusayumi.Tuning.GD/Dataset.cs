using Azusayumi.DatasetIO;

namespace Azusayumi.Tuning.GD
{
    internal class Dataset
    {
        private readonly DatasetEntry[] _dataset;

        internal Dataset(string filePath)
        {
            if (!File.Exists(filePath)) { throw new FileNotFoundException("Dataset file was not found.", filePath); }

            using DatasetReader reader = new(filePath);
            _dataset = new DatasetEntry[reader.PositionCount];

            int count = 0;
            while (reader.TryReadPosition(out DatasetEntry entry))
            {
                _dataset[count++] = entry;

                if ((count & 0b111111) == 0) { Console.Write($"\rLoading dataset... {100 * count / _dataset.Length}%"); }
            }

            Console.WriteLine($"\rLoading complete. (Samples: {_dataset.Length})");
        }

        internal ReadOnlySpan<DatasetEntry> TrainData => _dataset.AsSpan();
    }
}
