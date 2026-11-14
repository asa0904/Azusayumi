using Azusayumi.Core.GameLogic;
using Azusayumi.Core.Search;

namespace Azusayumi.Core.Tests.Search
{
    public class StaticExchangeEvaluationTests
    {
        private const int Infinity = short.MaxValue;
        private const int P = 100, N = 300, B = 300, R = 500, Q = 900, K = 10000;

        [Theory]
        [InlineData("q2rk3/1b1r4/1n3n2/3p4/1N3N2/8/3R2B1/3RK2Q w - - 0 1", "b4d5", P - N)]
        [InlineData("3rk3/q7/1b6/8/3P4/4KN2/5B2/8 b - - 0 1",              "b6d4", P - B + N)]
        [InlineData("4k3/5b2/8/3Pp3/2B5/8/8/4K3 w - e6 0 1",               "d5e6", P - B + B)]
        [InlineData("8/8/8/5b2/3k4/3p4/3KP3/3R4 w - - 0 1",                "e2d3", P - P)]
        [InlineData("4k3/8/5n2/4p3/1b2P3/2N5/8/4K3 b - - 0 1",             "f6e4", P)]
        [InlineData("3qk3/8/2n5/1N6/B2P4/8/8/4K3 b - - 0 1",               "d8d4", P - Q)]
        public void CalculateSee_ReturnsExpectedValue(string fen, string stringMove, int expected)
        {
            Board board = new(fen, historyCapacity: 2);
            Move  move  = board.ToMove(stringMove);

            int actual = board.IsWhiteToMove ? board.CalculateSee<White>(move, -Infinity, Infinity)
                                             : board.CalculateSee<Black>(move, -Infinity, Infinity);

            Assert.Equal(expected, actual);
        }
    }
}
