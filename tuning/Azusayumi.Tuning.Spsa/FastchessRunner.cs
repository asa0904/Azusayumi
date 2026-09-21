using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Azusayumi.Tuning.Spsa
{
    internal record FastchessOptions(
        string FastchessPath,
        string EnginePath,
        string MatchArguments,
        int    Rounds);

    internal partial class FastchessRunner(FastchessOptions options)
    {
        private readonly FastchessOptions _options = options;

        internal async Task<double> RunMatchAsync(TunableParameter[] parameters, CancellationToken token)
        {
            string plusOptions  = string.Join(" ", parameters.Select(static p => $"option.{p.Name}={Math.Round(p.Plus,  MidpointRounding.AwayFromZero)}"));
            string minusOptions = string.Join(" ", parameters.Select(static p => $"option.{p.Name}={Math.Round(p.Minus, MidpointRounding.AwayFromZero)}"));

            string engine1 = $"-engine cmd={_options.EnginePath} name=theta+ {plusOptions}";
            string engine2 = $"-engine cmd={_options.EnginePath} name=theta- {minusOptions}";

            ProcessStartInfo processInfo = new()
            {
                FileName               = _options.FastchessPath,
                Arguments              = $"{engine1} {engine2} {_options.MatchArguments} -rounds {_options.Rounds}",
                RedirectStandardOutput = true,
                UseShellExecute        = false,
                CreateNoWindow         = true,
            };

            using Process process = new() { StartInfo = processInfo };
            TaskCompletionSource<double> taskCompletionSource = new();

            double latestScore = 0.0;

            process.OutputDataReceived += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(e.Data)) { return; }

                if (e.Data.Contains("Finished game")) { Console.WriteLine(e.Data); }

                Match match = GamesRegex().Match(e.Data);
                if (match.Success)
                {
                    if (int.TryParse(match.Groups[2].Value, out int wins)
                     && int.TryParse(match.Groups[3].Value, out int losses))
                    {
                        latestScore = (double)(wins - losses) / _options.Rounds;
                        Console.WriteLine($"Wins: {wins}, Losses: {losses}, Score: {latestScore:0.00}");
                    }
                }
            };

            process.Exited += (sender, e) =>
            {
                taskCompletionSource.TrySetResult(latestScore);
            };

            process.EnableRaisingEvents = true;
            process.Start();
            process.BeginOutputReadLine();

            using CancellationTokenRegistration registration = token.Register(() =>
            {
                if (!process.HasExited)
                {
                    process.Kill(entireProcessTree: true);
                    taskCompletionSource.TrySetCanceled(token);
                }
            });

            return await taskCompletionSource.Task;
        }

        [GeneratedRegex(@"Games:\s*(\d+),\s*Wins:\s*(\d+),\s*Losses:\s*(\d+),\s*Draws:\s*(\d+),\s*Points:\s*[\d\.]+\s*\(([\d\.]+)\s*%\)", RegexOptions.Compiled)]
        private static partial Regex GamesRegex();
    }
}
