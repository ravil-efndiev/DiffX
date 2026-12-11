using System;
using System.Collections.Generic;
using System.Text;

namespace DiffX
{
    using MathFn = Func<double, double>;

    enum Function
    {
        Sin, Cos, Tan, Ln, Log, Sqrt, Exp
    }

    internal static class Functions
    {
        private static readonly Dictionary<string, MathFn> _dict = new()
        {
            ["sin"] = Math.Sin,
            ["cos"] = Math.Cos,
            ["tan"] = Math.Tan,
            ["ln"] = Math.Log,
            ["log"] = Math.Log10,
            ["sqrt"] = Math.Sqrt,
            ["exp"] = Math.Exp
        };

        public static Function ToEnum(string name) => Enum.TryParse<Function>(name, ignoreCase: true, out var enumFn) 
            ? enumFn 
            : throw new ArgumentException($"Function '{name}' is unsupported or does not exist");

        public static MathFn Get(string name) => _dict[name];
        public static MathFn Get(Function name) => _dict[name.ToString().ToLower()];

        public static bool TryGet(string name, out MathFn? func) => _dict.TryGetValue(name, out func);
    }
}
