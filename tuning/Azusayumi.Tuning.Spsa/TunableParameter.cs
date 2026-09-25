namespace Azusayumi.Tuning.Spsa
{
    internal record TunableParameterSpec(
        string Name,
        double InitialValue,
        double MinValue,
        double MaxValue,
        double FinalPerturbation,
        double FinalStepSizeRatio,
        bool   IsInteger);

    internal class TunableParameter
    {
        internal string Name { get; init; } = string.Empty;
        internal double Min { get; init; }
        internal double Max { get; init; }
        internal double Perturbation { get; init; }
        internal double LearningRate { get; init; }
        internal bool IsInteger { get; init; }

        internal double Value { get; set; }
        
        internal int Delta { get; set; }
        internal double Plus { get; set; }
        internal double Minus { get; set; }
    }
}
