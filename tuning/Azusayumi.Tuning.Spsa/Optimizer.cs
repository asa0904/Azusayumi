namespace Azusayumi.Tuning.Spsa
{
    internal class Optimizer(int iterations)
    {
        private const double Alpha = 0.602;
        private const double Gamma = 0.101;

        private readonly int _iterations = iterations;
        private readonly double _A = 0.1 * iterations;
        private readonly Random _random = new();

        internal TunableParameter[] CreateParameters(TunableParameterSpec[] specs)
        {
            TunableParameter[] parameters = new TunableParameter[specs.Length];
            for (int i = 0; i < parameters.Length; i++)
            {
                TunableParameterSpec spec = specs[i];

                double perturbation = spec.FinalPerturbation * Math.Pow(_iterations, Gamma);
                double learningRate = spec.FinalStepSizeRatio * spec.FinalPerturbation * spec.FinalPerturbation
                                    * Math.Pow(_iterations + _A, Alpha);

                parameters[i] = new TunableParameter()
                {
                    Name         = spec.Name,
                    Min          = spec.MinValue,
                    Max          = spec.MaxValue,
                    Perturbation = perturbation,
                    LearningRate = learningRate,
                    IsInteger    = spec.IsInteger,
                    Value        = spec.InitialValue,
                };
            }

            return parameters;
        }

        internal void SetPerturbations(TunableParameter[] parameters, int k)
        {
            for (int i = 0; i < parameters.Length; i++)
            {
                TunableParameter p = parameters[i];
                double ck = p.Perturbation / Math.Pow(k + 1, Gamma);

                p.Delta = _random.Next(2) == 0 ? -1 : 1;
                p.Plus  = Math.Clamp(p.Value + (ck * p.Delta), p.Min, p.Max);
                p.Minus = Math.Clamp(p.Value - (ck * p.Delta), p.Min, p.Max);

                if (p.IsInteger)
                {
                    p.Plus  = Math.Round(p.Plus,  MidpointRounding.AwayFromZero);
                    p.Minus = Math.Round(p.Minus, MidpointRounding.AwayFromZero);
                }

                Console.WriteLine($"{p.Name}: value={p.Value:0.0000}, c={ck:0.0000}, plus={p.Plus:0.0000}, minus={p.Minus:0.0000}");
            }
        }

        internal void Update(TunableParameter[] parameters, double score, int k)
        {
            for (int i = 0; i < parameters.Length; i++)
            {
                TunableParameter p = parameters[i];
                double ck = p.Perturbation / Math.Pow(k + 1, Gamma);
                double ak = p.LearningRate / Math.Pow(k + 1 + _A, Alpha);

                double diff = ak * score / (ck * p.Delta);
                p.Value = Math.Clamp(p.Value + diff, p.Min, p.Max);

                Console.WriteLine($"{p.Name}: r={ak / (ck * ck):0.0000}, diff={diff:0.0000}");
            }
        }
    }
}
