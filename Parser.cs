using System;
using System.Collections.Generic;
using System.Text;

namespace DiffX
{
    internal class Parser(Token[] tokens)
    {
        private int _position = 0;
        public Token[] Tokens
        {
            get; set => field = value.Length > 0 ? value : field;
        } = tokens;

        public void Reset()
        {
            _position = 0;
        }

        public INode Parse() => ParseAddSub();

        private Token? SearchTokens(params TokenTypeName[] searched)
        {
            if (_position >= Tokens.Length) return null;

            Token current = Tokens[_position++];
            if (searched.Contains(current.Type.Name))
            {
                return current;
            }
            _position--;
            return null;
        }

        private Token ExpectToken(params TokenTypeName[] searched)
        {
            return SearchTokens(searched)
             ?? throw new Exception(
                 $"Expected token at position {_position} not found");
        }

        private INode ParseValue()
        {
            var numberOrVariable = ExpectToken(TokenTypeName.Variable, TokenTypeName.Number);

            if (numberOrVariable.Type.Name == TokenTypeName.Variable)
                return new VariableNode(numberOrVariable.Str);
            
            if (numberOrVariable.Type.Name == TokenTypeName.Number)
                return new NumberNode(double.Parse(numberOrVariable.Str));

            throw new Exception($"Unexpected token found at position {_position}");
        }

        private INode ParseAddSub()
        {
            INode left = ParseMulDiv();

            while (true)
            {
                if (SearchTokens(TokenTypeName.Add) != null)
                {
                    INode right = ParseMulDiv();
                    left = new BinaryOperatioNode(left, right, BinaryOperationType.Add);
                }
                else if (SearchTokens(TokenTypeName.Subtract) != null)
                {
                    INode right = ParseMulDiv();
                    left = new BinaryOperatioNode(left, right, BinaryOperationType.Sub);
                }
                else return left;
            }
        }

        private bool CanImplicitMultiply()
        {
            if (_position >= Tokens.Length)
                return false;

            TokenTypeName? previous = _position > 0
                ? Tokens[_position - 1].Type.Name
                : null;

            TokenTypeName next = Tokens[_position].Type.Name;

            return (previous, next) switch
            {
                (TokenTypeName.Number, TokenTypeName.Variable) => true, // 2x
                (TokenTypeName.Variable, TokenTypeName.LPar) => true,   // x()
                (TokenTypeName.Number, TokenTypeName.LPar) => true,     // 2()
                (TokenTypeName.RPar, TokenTypeName.LPar) => true,       // ()()
                (TokenTypeName.RPar, TokenTypeName.Number) => true,     // ()2
                (TokenTypeName.RPar, TokenTypeName.Variable) => true,   // ()x
                _ => false
            };
        }
        private INode ParseMulDiv()
        {
            INode left = ParseExp();

            while (true)
            {
                if (SearchTokens(TokenTypeName.Multiply) != null || CanImplicitMultiply())
                {
                    INode right = ParseExp();
                    left = new BinaryOperatioNode(left, right, BinaryOperationType.Mul);
                }
                else if (SearchTokens(TokenTypeName.Divide) != null)
                {
                    INode right = ParseExp();
                    left = new BinaryOperatioNode(left, right, BinaryOperationType.Div);
                }
                else return left;
            }
        }

        private INode ParseExp()
        {
            INode left = ParseUnary();

            while (true)
            {
                if (SearchTokens(TokenTypeName.Exp) != null)
                {
                    INode right = ParseUnary();
                    left = new BinaryOperatioNode(left, right, BinaryOperationType.Exp);
                }
                else return left;
            }
        }

        private INode ParseUnary()
        {
            Token? prefixMinus = SearchTokens(TokenTypeName.Subtract);
            if (prefixMinus != null)
            {
                INode operand = ParseUnary();
                return new UnaryOperationNode(operand, (Token)prefixMinus);
            }
            return ParseParentheses();
        }

        private INode ParseParentheses()
        {
            if (SearchTokens(TokenTypeName.LPar) != null)
            {
                INode expression = ParseAddSub();
                ExpectToken(TokenTypeName.RPar);
                return expression;
            }
            return ParseValue();
        }
    }
}
