namespace Azusayumi.Tuning.Spsa
{
    internal class Tuner(int iterations, FastchessRunner runner)
    {
        private readonly int _iterations = iterations;
        private readonly Optimizer _optimizer = new(iterations);
        private readonly FastchessRunner _runner = runner;
        
        internal bool IsComplete { get; private set; }
        internal int CurrentIteration { get; private set; }

        internal TunableParameter[] CreateParameters(TunableParameterSpec[] specs)
        {
            return _optimizer.CreateParameters(specs);
        }

        internal async Task TuneAsync(TunableParameter[] parameters, int currentIteration)
        {
            using CancellationTokenSource cancellationTokenSource = new();
            Console.CancelKeyPress += (sender, e) =>
            {
                e.Cancel = true;
                cancellationTokenSource.Cancel();
            };

            try
            {
                Console.WriteLine();

                for (int k = currentIteration - 1; k < _iterations; k++)
                {
                    CurrentIteration = k + 1;

                    Console.WriteLine($"--- Iteration {CurrentIteration}/{_iterations} ---");
                    
                    _optimizer.SetPerturbations(parameters, k);
                    
                    Console.WriteLine();
                    double score = await _runner.RunMatchAsync(parameters, cancellationTokenSource.Token);
                    Console.WriteLine();

                    cancellationTokenSource.Token.ThrowIfCancellationRequested();

                    _optimizer.Update(parameters, score, k);
                    Console.WriteLine();
                }

                IsComplete = true;

                Console.WriteLine("Tuning complete.");
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Tuning was aborted by the user.");
            }
        }
    }
}
