using Azusayumi.Core.Evaluation;
using Azusayumi.Core.GameLogic;
using Azusayumi.Core.Search;
using System.Reflection;

namespace Azusayumi.Cli
{
    internal class UciEngine
    {
        private readonly Board            _board;
        private readonly SearchSettings   _settings;
        private readonly SearchManager    _searchManager;
        private readonly List<IUciOption> _uciOptions;
        private readonly TraceContext     _traceContext;

        internal UciEngine()
        {
            _settings = new SearchSettings()
            {
                Threads       = 1,
                HashSizeMB    = 32,
                PonderEnabled = false,
                PVCount       = 1,
            };

            _board         = new Board();
            _searchManager = new SearchManager(_settings);
            _uciOptions    = [];
            _traceContext  = new TraceContext();

            _uciOptions.Add(new SpinOption("Threads", defaultValue: _settings.Threads, minValue: 1, maxValue: 128,
                action: threads => _searchManager.SetThreads<UciLogger>(threads)));
            
            _uciOptions.Add(new SpinOption("Hash", defaultValue: _settings.HashSizeMB, minValue: 1, maxValue: 262144,
                action: sizeMB => _searchManager.SetHash(sizeMB)));

            _uciOptions.Add(new ButtonOption("Clear Hash", action: () => _searchManager.ClearHash()));

            _uciOptions.Add(new CheckOption("Ponder", defaultValue: _settings.PonderEnabled,
                action: ponderEnabled => _settings.PonderEnabled = ponderEnabled));
            
            _uciOptions.Add(new SpinOption("MultiPV", defaultValue: _settings.PVCount, minValue: 1, maxValue: 256,
                action: multiPV => _settings.PVCount = multiPV));
#if TUNING
            _uciOptions.Add(new TuningOption<ushort>("TTAgingIncrement", defaultValue: SearchParameters.TTAgingIncrement,
                action: static increment => SearchParameters.TTAgingIncrement = increment));

            _uciOptions.Add(new TuningOption<short>("HistoryDecayFactor", defaultValue: SearchParameters.HistoryDecayFactor,
                action: static factor => SearchParameters.HistoryDecayFactor = factor));

            _uciOptions.Add(new TuningOption<int>("LmrDepth", defaultValue: SearchParameters.LmrDepth,
                action: static depth => SearchParameters.LmrDepth = depth));

            _uciOptions.Add(new TuningOption<int>("LmrMoveCount", defaultValue: SearchParameters.LmrMoveCount,
                action: static count => SearchParameters.LmrMoveCount = count));

            _uciOptions.Add(new TuningOption<double>("LmrScale", defaultValue: SearchParameters.LmrScale,
                action: static scale => SearchParameters.LmrScale = scale));

            _uciOptions.Add(new TuningOption<double>("LmrOffset", defaultValue: SearchParameters.LmrOffset,
                action: static offset => SearchParameters.LmrOffset = offset));

            _uciOptions.Add(new TuningOption<int>("NmpDepth", defaultValue: SearchParameters.NmpDepth,
                action: static depth => SearchParameters.LmrDepth = depth));

            _uciOptions.Add(new TuningOption<int>("NmpDivisor", defaultValue: SearchParameters.NmpDivisor,
                action: static divisor => SearchParameters.NmpDivisor = divisor));

            _uciOptions.Add(new TuningOption<int>("NmpOffset", defaultValue: SearchParameters.NmpOffset,
                action: static offset => SearchParameters.NmpOffset = offset));

            _uciOptions.Add(new TuningOption<int>("FutilityDepth", defaultValue: SearchParameters.FutilityDepth,
                action: static depth => SearchParameters.FutilityDepth = depth));

            _uciOptions.Add(new TuningOption<int>("FutilityMargin", defaultValue: SearchParameters.FutilityMargin,
                action: static margin => SearchParameters.FutilityMargin = margin));
#endif

            _searchManager.Start<UciLogger>();
        }

        internal void PrintUciInfo()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            string? version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

            Console.WriteLine($"id name Azusayumi {version}");
            Console.WriteLine("id author Asato Kamamoto");

            foreach (IUciOption option in _uciOptions) { option.Print(); }
        }

        internal void Clear()
        {
            Stop();
            _board.Set("rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1");
            _searchManager.CopyPosition(_board);
            _searchManager.ClearHash();
        }

        internal void SetOption(ReadOnlySpan<char> name, ReadOnlySpan<char> value)
        {
            bool isFound = false;
            foreach (IUciOption option in _uciOptions)
            {
                if (name.SequenceEqual(option.Name))
                {
                    option.Apply(value);
                    isFound = true;
                }
            }

            if (!isFound)
            {
                Console.WriteLine($"Unknown option: {name}");
            }
        }

        internal void SetPosition(ReadOnlySpan<char> fen, ReadOnlySpan<char> uciMoves)
        {
            _board.Set(fen);

            MoveBuffer buffer = new(stackalloc Move[256]);
            while (!uciMoves.IsEmpty)
            {
                Move move = Move.Null;
                uciMoves = uciMoves.ConsumeTo(' ', out ReadOnlySpan<char> uciMove);

                buffer.Clear();
                MoveGenerator.GenerateLegalMoves(ref buffer, _board);
                Span<Move> legalMoves = buffer.AsSpan();

                for (int i = 0; i < legalMoves.Length; i++)
                {
                    if (legalMoves[i].Equals(uciMove)) { move = legalMoves[i]; break; }
                }

                if (move != Move.Null)
                {
                    _board.MakeMove(move);
                }
                else
                {
                    Console.WriteLine($"Invalid move sequence: '{uciMove}' is illegal. Ignoring subsequent moves.");
                    break;
                }
            }

            _searchManager.CopyPosition(_board);
        }

        internal void Search(UciGoOptions options)
        {
            _searchManager.StartSearch(new SearchConditions()
            {
                Depth      = options.Depth,
                Time       = _board.IsWhiteToMove ? options.Wtime : options.Btime,
                Inc        = _board.IsWhiteToMove ? options.Winc  : options.Binc,
                MoveTime   = options.MoveTime,
                Nodes      = options.Nodes,
                IsInfinite = options.IsInfinite,
            });
        }

        internal void Stop()
        {
            _searchManager.Stop();
        }

        internal void StartPondering()
        {
            _searchManager.StartPondering();
        }

        internal void StopPondering()
        {
            _searchManager.StopPondering();
        }

        internal void Quit()
        {
            _searchManager.Quit();
        }

        internal void PrintPosition()
        {
            _board.Print();
        }

        internal void PrintEvaluation()
        {
            _traceContext.Clear();
            _ = Evaluator<TraceContext>.EvaluatePst(_board, _traceContext);
            _ = Evaluator<TraceContext>.Evaluate(_board, _traceContext);

            double phase = 100.0 * _board.Phase / GamePhase.Max;
            int evaluation = Evaluator.Evaluate(_board);
            Console.WriteLine($"Total evaluation: {evaluation / 100.0:0.00} (MG: {phase:0}%, EG: {100.0 - phase:0}%)");
            _traceContext.Print();
        }

        internal void PrintTTEntry()
        {
            TTEntry entry = _searchManager.GetTTEntry(_board);

            if (entry == default)
            {
                Console.WriteLine("null");
                return;
            }

            string fen = _board.ToString();

            System.Text.StringBuilder info = new();

            info.Append($"depth {entry.Depth} ");
            info.Append($"type {entry.NodeType} ");
            info.Append($"value {entry.Value} ");
            info.Append($"age {entry.Age} ");
            info.Append("moves");

            while (entry != default)
            {
                Move move = entry.Move;

                info.Append($" {move.ToUciString()}");

                _board.MakeMove(move);
                entry = _searchManager.GetTTEntry(_board);
            }

            Console.WriteLine(info);

            _board.Set(fen);
        }

        internal void RunBenchmark(IEnumerable<string> fens, int depth)
        {
            int count = fens.Count();

            long totalNodes = 0L;
            long totalTime  = 0L;

            int i = 1;
            foreach (string fen in fens)
            {
                Console.WriteLine($"Position: {i++}/{count} ({fen})");
                
                _board.Set(fen);
                _searchManager.CopyPosition(_board);

                (long nodes, long time) = _searchManager.RunBenchmark(depth);
                totalNodes += nodes;
                totalTime  += time;
            }

            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"Nodes : {totalNodes:N0}");
            Console.WriteLine($"Time  : {totalTime:N0} ms");
            Console.WriteLine($"NPS   : {totalNodes / totalTime:N0} kn/s\n");
        }
    }
}
