namespace Azusayumi.Cli
{
    internal interface IUciOption
    {
        internal ReadOnlySpan<char> Name { get; }

        internal void Print();

        internal void Apply(ReadOnlySpan<char> value);
    }

    internal class CheckOption : IUciOption
    {
        private readonly string _name;
        private readonly bool _default;
        private readonly Action<bool> _action;

        internal CheckOption(string name, bool defaultValue, Action<bool> action)
        {
            _name    = name;
            _default = defaultValue;
            _action  = action;
        }

        public ReadOnlySpan<char> Name => _name;

        public void Print()
        {
            Console.WriteLine($"option name {_name} type check default {(_default ? "true" : "false")}");
        }

        public void Apply(ReadOnlySpan<char> value)
        {
            if (bool.TryParse(value, out bool v))
            {
                _action(v);
            }
            else
            {
                Console.WriteLine($"'{_name}' must be either true or false.");
            }
        }
    }

    internal class SpinOption : IUciOption
    {
        private readonly string _name;
        private readonly int _default;
        private readonly int _min;
        private readonly int _max;
        private readonly Action<int> _action;

        internal SpinOption(string name, int defaultValue, int minValue, int maxValue, Action<int> action)
        {
            _name    = name;
            _default = defaultValue;
            _min     = minValue;
            _max     = maxValue;
            _action  = action;
        }

        public ReadOnlySpan<char> Name => _name;

        public void Print()
        {
            Console.WriteLine($"option name {_name} type spin default {_default} min {_min} max {_max}");
        }

        public void Apply(ReadOnlySpan<char> value)
        {
            if (int.TryParse(value, out int v))
            {
                if (v >= _min && v <= _max)
                {
                    _action(v);
                }
                else
                {
                    Console.WriteLine($"'{_name}' must be between {_min} and {_max}.");
                }
                
            }
            else
            {
                Console.WriteLine($"'{_name}' must be of type {typeof(int)}.");
            }
        }
    }

    internal class ButtonOption : IUciOption
    {
        private readonly string _name;
        private readonly Action _action;

        internal ButtonOption(string name, Action action)
        {
            _name   = name;
            _action = action;
        }

        public ReadOnlySpan<char> Name => _name;

        public void Print()
        {
            Console.WriteLine($"option name {_name} type button");
        }

        public void Apply(ReadOnlySpan<char> value)
        {
            _action();
        }
    }

#if TUNING
    internal class TuningOption<T> : IUciOption where T : struct, System.Numerics.INumber<T>
    {
        private readonly string _name;
        private readonly T _default;
        private readonly Action<T> _action;

        internal TuningOption(string name, T defaultValue, Action<T> action)
        {
            _name    = name;
            _default = defaultValue;
            _action  = action;
        }

        public ReadOnlySpan<char> Name => _name;

        public void Print()
        {
            Console.WriteLine($"option name {_name} type string default {_default}");
        }

        public void Apply(ReadOnlySpan<char> value)
        {
            if (T.TryParse(value, null, out T v))
            {
                _action(v);
            }
            else
            {
                Console.WriteLine($"'{_name}' must be of type {typeof(T).Name}.");
            }
        }
    }
#endif
}
