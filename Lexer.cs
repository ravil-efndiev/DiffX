using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace DiffX
{
    internal class Lexer
    {
        private int _position = 0;
        private string _input = "";

        public List<Token> Tokenize(string input)
        {
            _input = input;
            List<Token> tokens = new([]);

            while (_position < _input.Length)
            {
                try
                {
                    tokens.Add(NextToken());
                }
                catch (ArgumentException)
                {

                }
            }

            Reset();
            return tokens;
        }

        private Token NextToken()
        {
            foreach (var type in TokenTypeList.List)
            {
                string current = _input.Substring(_position);
                Match match = Regex.Match(current, type.Regex);
                if (match.Success)
                {
                    _position += match.Length;
                    return new(type, match.Value);
                }
            }
            throw new ArgumentException("");
        }

        private void Reset()
        {
            _input = "";
            _position = 0;
        }

        static public void PrintTokenList(List<Token> tokens)
        {
            foreach (var token in tokens)
            {
                Console.Write($"{token.Type.Name}: {token.Str}, ");
            }
            Console.WriteLine();
        }
    }
}
