using Azusayumi.Core.GameLogic;

namespace Azusayumi.DatasetIO
{
    public sealed class DatasetWriter(string path, bool append) : IDisposable
    {
        private readonly BinaryWriter _writer = new(File.Open(path, append ? FileMode.Append : FileMode.Create, FileAccess.Write));

        public void Write(Board board, ReadOnlySpan<char> result)
        {
            BoardSnapshot snapshot = board.ToSnapshot();
            _writer.Write(snapshot.Pawns);
            _writer.Write(snapshot.Knights);
            _writer.Write(snapshot.Bishops);
            _writer.Write(snapshot.Rooks);
            _writer.Write(snapshot.Queens);
            _writer.Write(snapshot.Kings);
            _writer.Write(snapshot.WhitePieces);
            _writer.Write(snapshot.BlackPieces);
            _writer.Write(snapshot.CastlingRights);
            _writer.Write(snapshot.EnPassantIndex);
            _writer.Write(snapshot.HalfmoveClock);
            _writer.Write(snapshot.IsWhiteToMove);

            byte resultByte = result switch
            {
                "1-0"     => 2,
                "1/2-1/2" => 1,
                "0-1"     => 0,
                _ => throw new ArgumentException($"Unknown PGN result: {result}")
            };
            _writer.Write(resultByte);
        }

        public void Dispose() { _writer.Dispose(); }
    }
}
