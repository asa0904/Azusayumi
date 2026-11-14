using Azusayumi.Core.GameLogic;
using System.Runtime.CompilerServices;

namespace Azusayumi.Core.Search
{
    internal static class StaticExchangeEvaluation
    {
        private const int Pawn = 100, Knight = 300, Bishop = 300, Rook = 500, Queen = 900, King = 10000;
        private static readonly int[] _materials = [Pawn, Knight, Bishop, Rook, Queen, King, Pawn];

        internal static int CalculateSee<TColor>(this Board board, Move captureMove, int alpha, int beta)
            where TColor : struct, IColor
        {
            int originIndex   = captureMove.OriginIndex;
            int targetIndex   = captureMove.TargetIndex;
            int attackedValue = GetValue(board.GetPieceType(targetIndex));

            // Minimizing Player
            int score = attackedValue;
            if (score <= alpha) { return alpha; }
            beta = Math.Min(beta, score);

            // Maxmizing Player
            attackedValue = GetValue(board.GetPieceType(originIndex));
            if (score - attackedValue >= beta) { return beta; }
            
            ulong occupancy = board.Occupancy ^ (1UL << originIndex);

            ulong friendKing    = board.GetFriends<TColor>(PieceType.King);
            ulong friendQueens  = board.GetFriends<TColor>(PieceType.Queen);
            ulong friendRooks   = board.GetFriends<TColor>(PieceType.Rook);
            ulong friendBishops = board.GetFriends<TColor>(PieceType.Bishop);
            ulong friendKnights = board.GetFriends<TColor>(PieceType.Knight);
            ulong friendPawns   = board.GetFriends<TColor>(PieceType.Pawn);

            ulong enemyKing    = board.GetEnemies<TColor>(PieceType.King);
            ulong enemyQueens  = board.GetEnemies<TColor>(PieceType.Queen);
            ulong enemyRooks   = board.GetEnemies<TColor>(PieceType.Rook);
            ulong enemyBishops = board.GetEnemies<TColor>(PieceType.Bishop);
            ulong enemyKnights = board.GetEnemies<TColor>(PieceType.Knight);
            ulong enemyPawns   = board.GetEnemies<TColor>(PieceType.Pawn);

            friendPawns   &= TColor.IsWhite ? Attacks.GetPawnAttacks<Black>(targetIndex) : Attacks.GetPawnAttacks<White>(targetIndex);
            enemyPawns    &= TColor.IsWhite ? Attacks.GetPawnAttacks<White>(targetIndex) : Attacks.GetPawnAttacks<Black>(targetIndex);
            friendKnights &= Attacks.GetKnightAttacks(targetIndex);
            enemyKnights  &= Attacks.GetKnightAttacks(targetIndex);
            friendKing    &= Attacks.GetKingAttacks(targetIndex);
            enemyKing     &= Attacks.GetKingAttacks(targetIndex);

            while (true)
            {
                ulong pieces, bishopAttacks, rookAttacks;

                // Maxmizing Player
                ulong movablePieces = occupancy & ~CalculateEnemyPinnedPieces<TColor>(board, occupancy, friendBishops, friendRooks, friendQueens);
                if ((pieces = enemyPawns & movablePieces) != 0)
                {
                    score -= attackedValue;
                    attackedValue = Pawn;
                }
                else if ((pieces = enemyKnights & movablePieces) != 0)
                {
                    score -= attackedValue;
                    attackedValue = Knight;
                }
                else if ((pieces = enemyBishops & movablePieces & (bishopAttacks = Attacks.GetBishopAttacks(targetIndex, occupancy))) != 0)
                {
                    score -= attackedValue;
                    attackedValue = Bishop;
                }
                else if ((pieces = enemyRooks & movablePieces & (rookAttacks = Attacks.GetRookAttacks(targetIndex, occupancy))) != 0)
                {
                    score -= attackedValue;
                    attackedValue = Rook;
                }
                else if ((pieces = enemyQueens & movablePieces & (bishopAttacks | rookAttacks)) != 0)
                {
                    score -= attackedValue;
                    attackedValue = Queen;
                }
                else if (enemyKing != 0)
                {
                    score -= attackedValue;
                    attackedValue = King;
                    enemyKing = 0UL;
                }
                else
                {
                    return Math.Min(beta, score);
                }

                if (score >= beta) { return beta; }
                alpha = Math.Max(alpha, score);

                // Minimizing Player
                if (score + attackedValue <= alpha) { return alpha; }
                occupancy ^= pieces & (~pieces + 1);

                // Minimizing Player
                movablePieces = occupancy & ~CalculateFriendPinnedPieces<TColor>(board, occupancy, enemyBishops, enemyRooks, enemyQueens);
                if ((pieces = friendPawns & movablePieces) != 0)
                {
                    score += attackedValue;
                    attackedValue = Pawn;
                }
                else if ((pieces = friendKnights & movablePieces) != 0)
                {
                    score += attackedValue;
                    attackedValue = Knight;
                }
                else if ((pieces = friendBishops & movablePieces & (bishopAttacks = Attacks.GetBishopAttacks(targetIndex, occupancy))) != 0)
                {
                    score += attackedValue;
                    attackedValue = Bishop;
                }
                else if ((pieces = friendRooks & movablePieces & (rookAttacks = Attacks.GetRookAttacks(targetIndex, occupancy))) != 0)
                {
                    score += attackedValue;
                    attackedValue = Rook;
                }
                else if ((pieces = friendQueens & movablePieces & (bishopAttacks | rookAttacks)) != 0)
                {
                    score += attackedValue;
                    attackedValue = Queen;
                }
                else if (friendKing != 0)
                {
                    score += attackedValue;
                    attackedValue = King;
                    friendKing = 0UL;
                }
                else
                {
                    return Math.Max(alpha, score);
                }

                if (score <= alpha) { return alpha; }
                beta = Math.Min(beta, score);

                // Maxmizing Player
                if (score - attackedValue >= beta) { return beta; }
                occupancy ^= pieces & (~pieces + 1);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static ulong CalculateFriendPinnedPieces<TColor>(Board board, ulong occupancy, ulong enemyBishops, ulong enemyRooks, ulong enemyQueens)
            where TColor : struct, IColor
        {
            int   kingIndex    = board.GetKingIndex<TColor>();
            ulong friendPieces = board.GetFriends<TColor>() & occupancy;
            ulong enemyPieces  = board.GetEnemies<TColor>() & occupancy;
            ulong pinnedPieces = 0UL;

            ulong ray = Attacks.GetBishopAttacks(kingIndex, enemyPieces);
            ulong pinners = ray & (enemyBishops | enemyQueens) & occupancy;
            while (pinners != 0)
            {
                ulong pinnedLine = ray & Bitboard.GetBetweenSquares(included: Bitboard.PopLsb(ref pinners), excluded: kingIndex);
                ulong blockers   = friendPieces & pinnedLine;
                if (Bitboard.HasSingleBit(blockers))
                {
                    pinnedPieces |= blockers;
                }
            }

            ray = Attacks.GetRookAttacks(kingIndex, enemyPieces);
            pinners = ray & (enemyRooks | enemyQueens) & occupancy;
            while (pinners != 0)
            {
                ulong pinnedLine = ray & Bitboard.GetBetweenSquares(included: Bitboard.PopLsb(ref pinners), excluded: kingIndex);
                ulong blockers   = friendPieces & pinnedLine;
                if (Bitboard.HasSingleBit(blockers))
                {
                    pinnedPieces |= blockers;
                }
            }

            return pinnedPieces;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static ulong CalculateEnemyPinnedPieces<TColor>(Board board, ulong occupancy, ulong enemyBishops, ulong enemyRooks, ulong enemyQueens)
            where TColor : struct, IColor
        {
            return TColor.IsWhite ? CalculateFriendPinnedPieces<Black>(board, occupancy, enemyBishops, enemyRooks, enemyQueens)
                                  : CalculateFriendPinnedPieces<White>(board, occupancy, enemyBishops, enemyRooks, enemyQueens);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int GetValue(int pieceType)
        {
            return _materials[pieceType];
        }
    }
}
