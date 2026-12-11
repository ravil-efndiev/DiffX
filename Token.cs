using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace DiffX
{
    enum TokenTypeName
    { 
        Number, Identifier,
        Add, Subtract, Multiply, Divide, Exp,
        LPar, RPar,
    }

    internal readonly struct TokenType(TokenTypeName name, string regex)
    {
        public TokenTypeName Name { get; } = name;
        public string Regex { get; } = regex;
    }

    internal readonly struct Token(TokenType type, string str)
    {
        public TokenType Type { get; } = type;
        public string Str { get; } = str;
    }

    internal static class TokenTypeList
    {
        static public readonly TokenType[] List =
        [
            new(TokenTypeName.Number,     @"\A\d+(?:\.\d+)?"),
            new(TokenTypeName.Identifier, @"\A[a-zA-Z]+"),
            new(TokenTypeName.Add,        @"\A\+"),
            new(TokenTypeName.Subtract,   @"\A-"),
            new(TokenTypeName.Multiply,   @"\A\*"),
            new(TokenTypeName.Exp,        @"\A\^"),
            new(TokenTypeName.Divide,     @"\A/"),
            new(TokenTypeName.LPar,       @"\A\("),
            new(TokenTypeName.RPar,       @"\A\)"),
        ];
    }
}
