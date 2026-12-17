using Azusayumi.Core.GameLogic;

namespace Azusayumi.DatasetIO
{
    public sealed class DatasetReader(string path) : IDisposable
    {
        private readonly BinaryReader _reader = new(File.OpenRead(path));

        public long PositionCount => _reader.BaseStream.Length / DatasetEntry.Size;

        public bool TryReadPosition(out DatasetEntry entry)
        {
            if (_reader.BaseStream.Position == _reader.BaseStream.Length)
            {
                entry = default;
                return false;
            }

            BoardSnapshot snapshot = new(
                Pawns:   _reader.ReadUInt64(),
                Knights: _reader.ReadUInt64(),
                Bishops: _reader.ReadUInt64(),
                Rooks:   _reader.ReadUInt64(),
                Queens:  _reader.ReadUInt64(),
                Kings:   _reader.ReadUInt64(),
                WhitePieces: _reader.ReadUInt64(),
                BlackPieces: _reader.ReadUInt64(),
                CastlingRights: _reader.ReadByte(),
                EnPassantIndex: _reader.ReadByte(),
                HalfmoveClock:  _reader.ReadByte(),
                IsWhiteToMove:  _reader.ReadBoolean());
            float result = _reader.ReadByte() / 2.0F;

            entry = new DatasetEntry(snapshot, result);
            return true;
        }

        public void Dispose() { _reader.Dispose(); }
    }
}
