using System.Text.Json;

namespace Azusayumi.Tuning.Spsa
{
    internal record SpsaCheckpoint(
        TunableParameterSpec[] ParameterSpecs,
        FastchessOptions       FastchessOptions,
        string                 OutputPath,
        int                    Iterations,
        int                    CurrentIteration);

    internal class Program
    {
        private static readonly JsonSerializerOptions _writeOptions = new() { WriteIndented = true };

        internal static async Task Main(string[] args)
        {
            if (args.Length == 0)
            {
                ShowGlobalHelp();
                return;
            }

            string command = args[0];
            string[] subArgs = args[1..];

            switch (command)
            {
                case "tune":
                    await ProcessSpsaTuning(subArgs);
                    break;

                default:
                    ShowGlobalHelp();
                    break;
            }
        }

        private static async Task ProcessSpsaTuning(string[] args)
        {
            string currentDirectory    = Environment.CurrentDirectory;
            string parameterSpecPath   = Path.Combine(currentDirectory, "param-specs.json");
            string fastchessOptionPath = Path.Combine(currentDirectory, "fastchess-options.json");
            string outputPath          = Path.Combine(currentDirectory, "tuned-params.txt");
            int    iterations          = 10000;
            int    currentIteration    = 1;
            
            string? checkpointPath = null;

            for (int k = 0; k < args.Length; k++)
            {
                switch (args[k])
                {
                    case "-p":
                    case "--parameters":
                        if (k + 1 < args.Length) { parameterSpecPath = args[++k]; }
                        break;

                    case "-f":
                    case "--fastchess-options":
                        if (k + 1 < args.Length) { fastchessOptionPath = args[++k]; }
                        break;

                    case "-o":
                    case "--output":
                        if (k + 1 < args.Length) { outputPath = args[++k]; }
                        break;
                    
                    case "-i":
                    case "--iterations":
                        if (k + 1 < args.Length && int.TryParse(args[++k], out int i)) { iterations = i; }
                        break;

                    case "-c":
                    case "--checkpoint":
                        if (k + 1 < args.Length) { checkpointPath = args[++k]; }
                        break;

                    case "-?":
                    case "-h":
                    case "--help":
                        ShowHelp();
                        return;

                    default:
                        Console.WriteLine($"Unknown option: {args[k]}");
                        Console.WriteLine("Help of tuning command: Azusayumi.Tuning.Spsa tune --help");
                        return;
                }
            }

            TunableParameterSpec[] parameterSpecs; FastchessOptions fastchessOptions;
            if (checkpointPath == null)
            {
                parameterSpecs   = JsonSerializer.Deserialize<TunableParameterSpec[]>(File.ReadAllText(parameterSpecPath))!;
                fastchessOptions = JsonSerializer.Deserialize<FastchessOptions>(File.ReadAllText(fastchessOptionPath))!;
            }
            else
            {
                SpsaCheckpoint checkpoint = JsonSerializer.Deserialize<SpsaCheckpoint>(File.ReadAllText(checkpointPath))!;
                parameterSpecs   = checkpoint.ParameterSpecs;
                fastchessOptions = checkpoint.FastchessOptions;
                outputPath       = checkpoint.OutputPath;
                iterations       = checkpoint.Iterations;
                currentIteration = checkpoint.CurrentIteration;

                Console.WriteLine($"Loaded SPSA checkpoint from '{checkpointPath}'.");
            }

            Tuner tuner = new(iterations, new FastchessRunner(fastchessOptions));
            TunableParameter[] parameters = tuner.CreateParameters(parameterSpecs);
            await tuner.TuneAsync(parameters, currentIteration);

            if (tuner.IsComplete)
            {
                File.WriteAllText(outputPath, string.Join('\n', parameters.Select(static p => $"{p.Name}={p.Value}")));
                Console.WriteLine($"Tuned parameters saved to '{outputPath}'.");
            }
            else
            {
                TunableParameterSpec[] abortedParameters = new TunableParameterSpec[parameterSpecs.Length];
                for (int i = 0; i < abortedParameters.Length; i++)
                {
                    TunableParameterSpec spec = parameterSpecs[i];

                    abortedParameters[i] = new TunableParameterSpec(
                        spec.Name,
                        parameters[i].Value,
                        spec.MinValue,
                        spec.MaxValue,
                        spec.FinalPerturbation,
                        spec.FinalStepSizeRatio,
                        spec.IsInteger);
                }

                SpsaCheckpoint checkpoint = new(
                    abortedParameters,
                    fastchessOptions,
                    outputPath,
                    iterations,
                    tuner.CurrentIteration);

                checkpointPath = Path.Combine(currentDirectory, "checkpoint.json");
                File.WriteAllText(checkpointPath, JsonSerializer.Serialize(checkpoint, _writeOptions));
                Console.WriteLine($"SPSA checkpoint saved to '{checkpointPath}'.");
            }

            static void ShowHelp()
            {
                Console.WriteLine(@"Usage:
  Azusayumi.Tuning.Spsa tune [options]

Options:
  -p, --parameters <PATH>           Path to the initial parameter specifications.
                                    Default: ./param-specs.json

  -f, --fastchess-options <PATH>    Path to the fastchess match options.
                                    Default: ./fastchess-options.json

  -o, --output <PATH>               Output file for the tuned parameters.
                                    Default: ./tuned-params.txt

  -i, --iterations <COUNT>          Number of SPSA iterations.
                                    Default: 10000

  -c, --checkpoint <PATH>           Resume tuning from the specified checkpoint.

  -?, -h, --help                    Show help.

Examples:
  Azusayumi.Tuning.Spsa tune --parameters initial.json --fastchess-options match-options.json --output tuned.txt --iterations 20000

  Azusayumi.Tuning.Spsa tune --checkpoint checkpoint.json");
            }
        }

        private static void ShowGlobalHelp()
        {
            Console.WriteLine(@"Azusayumi.Tuning.Spsa

SPSA tuning tools for Azusayumi search parameters.

Usage:
  Azusayumi.Tuning.Spsa <command> [options]

Commands:
  tune     Optimize search parameters using SPSA.

Options:
  -?, -h, --help
      Show help and usage information.

Use ""Azusayumi.Tuning.Spsa <command> --help"" for more information about a command.");
        }
    }
}
