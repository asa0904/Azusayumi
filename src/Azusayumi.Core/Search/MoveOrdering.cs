using Azusayumi.Core.GameLogic;
using System.Runtime.CompilerServices;

namespace Azusayumi.Core.Search
{
    internal record struct ScoredMove(Move Move, short Score);

    internal static class MoveOrdering
    {
        private const int Quiet        = 0;
        private const int BadCapture   = HistoryTable.Max + 1;
        private const int SecondKiller = BadCapture + Px + Q + 1;
        private const int FirstKiller  = SecondKiller + 1;
        private const int GoodCapture  = FirstKiller  + 1;
        private const int TT           = GoodCapture + Px + Q + 1;

        private const int Kx = Quiet;
        private const int Qx = Kx + 1;
        private const int Rx = Kx + 2;
        private const int Bx = Kx + 3;
        private const int Nx = Kx + 4;
        private const int Px = Kx + 5;

        private const int P = 0;
        private const int N = 1 * PieceType.Length;
        private const int B = 2 * PieceType.Length;
        private const int R = 3 * PieceType.Length;
        private const int Q = 4 * PieceType.Length;

        private static readonly short[] _mvvLvaScores = GenerateMvvLvaScores();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void ScoreCaptures(this Span<ScoredMove> scoredMoves, Board board)
        {
            for (int i = 0; i < scoredMoves.Length; i++)
            {
                Move move = scoredMoves[i].Move;
                
                int moveType = move.Type;
                if (moveType == MoveType.EnPassant)
                {
                    scoredMoves[i].Score = Px + P + GoodCapture;
                }
                else if (moveType == MoveType.Castling)
                {
                    scoredMoves[i].Score = Quiet;
                }
                else
                {
                    int victim   = board.GetPieceType(move.TargetIndex);
                    int attacker = board.GetPieceType(move.OriginIndex);
                    scoredMoves[i].Score = _mvvLvaScores[(attacker << 3) | victim];
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void Score<TColor>(this Span<ScoredMove> scoredMoves,
            Move ttMove, Move firstKiller, Move secondKiller, HistoryTable historyTable, Board board)
            where TColor : struct, IColor
        {
            for (int i = 0; i < scoredMoves.Length; i++)
            {
                Move move = scoredMoves[i].Move;

                int victim;
                if (move == ttMove)
                {
                    scoredMoves[i].Score = TT;
                }
                else if ((victim = board.GetPieceType(move.TargetIndex)) != PieceType.None
                      && move.Type != MoveType.Castling)
                {
                    int attacker = board.GetPieceType(move.OriginIndex);
                    scoredMoves[i].Score = _mvvLvaScores[(attacker << 3) | victim];

                    if (board.CalculateSee<TColor>(move, alpha: -1, beta: 0) < 0)
                    {
                        scoredMoves[i].Score += BadCapture - GoodCapture;
                    }
                }
                else if (move.Type == MoveType.EnPassant)
                {
                    scoredMoves[i].Score = Px + P + GoodCapture;
                }
                else if (move == firstKiller)
                {
                    scoredMoves[i].Score = FirstKiller;
                }
                else if (move == secondKiller)
                {
                    scoredMoves[i].Score = SecondKiller;
                }
                else
                {
                    scoredMoves[i].Score = historyTable.Read<TColor>(move.Key);
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Move Select(this Span<ScoredMove> scoredMoves, int index)
        {
            int bestIndex = index;
            for (int i = index + 1; i < scoredMoves.Length; i++)
            {
                if (scoredMoves[i].Score > scoredMoves[bestIndex].Score)
                {
                    bestIndex = i;
                }
            }

            if (bestIndex != index)
            {
                ScoredMove bestMove = scoredMoves[bestIndex];
                scoredMoves[bestIndex] = scoredMoves[index];
                scoredMoves[index] = bestMove;
            }

            return scoredMoves[index].Move;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void InsertBefore(this Span<RootMove> rootMoves, int from, int to)
        {
            RootMove tmp = rootMoves[from];
            for (int i = from; i > to; i--)
            {
                rootMoves[i] = rootMoves[i - 1];
            }
            rootMoves[to] = tmp;
        }

        private static short[] GenerateMvvLvaScores()
        {
            short[] scores =
            [
                Px+P, Px+N, Px+B, Px+R, Px+Q, Quiet, Quiet, Quiet,
                Nx+P, Nx+N, Nx+B, Nx+R, Nx+Q, Quiet, Quiet, Quiet,
                Bx+P, Bx+N, Bx+B, Bx+R, Bx+Q, Quiet, Quiet, Quiet,
                Rx+P, Rx+N, Rx+B, Rx+R, Rx+Q, Quiet, Quiet, Quiet,
                Qx+P, Qx+N, Qx+B, Qx+R, Qx+Q, Quiet, Quiet, Quiet,
                Kx+P, Kx+N, Kx+B, Kx+R, Kx+Q, Quiet, Quiet, Quiet,
            ];

            for (int i = 0; i < scores.Length; i++)
            {
                scores[i] += GoodCapture;
            }

            return scores;
        }
    }
}
