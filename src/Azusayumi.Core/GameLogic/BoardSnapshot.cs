namespace Azusayumi.Core.GameLogic
{
    public readonly record struct BoardSnapshot(
            ulong Pawns,
            ulong Knights,
            ulong Bishops,
            ulong Rooks,
            ulong Queens,
            ulong Kings,
            ulong WhitePieces,
            ulong BlackPieces,
            byte CastlingRights,
            byte EnPassantIndex,
            byte HalfmoveClock,
            bool IsWhiteToMove)
    {
        public static readonly BoardSnapshot InitialPosition = new(
            Pawns:   Bitboard.Rank2 | Bitboard.Rank7,
            Knights: Bitboard.B1 | Bitboard.G1 | Bitboard.B8 | Bitboard.G8,
            Bishops: Bitboard.C1 | Bitboard.F1 | Bitboard.C8 | Bitboard.F8,
            Rooks:   Bitboard.A1 | Bitboard.H1 | Bitboard.A8 | Bitboard.H8,
            Queens:  Bitboard.D1 | Bitboard.D8,
            Kings:   Bitboard.E1 | Bitboard.E8,
            WhitePieces:    Bitboard.Rank1 | Bitboard.Rank2,
            BlackPieces:    Bitboard.Rank7 | Bitboard.Rank8,
            CastlingRights: Castling.WhiteO_O | Castling.WhiteO_O_O | Castling.BlackO_O | Castling.BlackO_O_O,
            EnPassantIndex: Square.None,
            HalfmoveClock:  0,
            IsWhiteToMove:  true);
    }
}
