using System;
using System.Collections.Generic;
using System.Text;

namespace DiffX
{
    using MathFn = Func<double, double>;

    enum NodeType
    {
        Variable,
        Number,
        UnaryOperation,
        BinaryOperation,
        Function
    }

    enum BinaryOperationType
    {
        Add, Sub, Mul, Div, Exp
    }

    interface INode
    {
        public NodeType Type { get; }
    }

    class VariableNode(string name) : INode
    {
        public NodeType Type { get; } = NodeType.Variable;
        public string Name { get; } = name;
    }

    class NumberNode(double number) : INode
    {
        public NodeType Type { get; } = NodeType.Number;
        public double Number { get; } = number;
    }

    class BinaryOperationNode(INode left, INode right, BinaryOperationType op) : INode
    {
        public NodeType Type { get; } = NodeType.BinaryOperation;
        public INode Left { get; } = left;
        public INode Right { get; } = right;
        public BinaryOperationType Op { get; } = op;
    }

    class UnaryOperationNode(INode operand, Token op) : INode
    {
        public NodeType Type { get; } = NodeType.BinaryOperation;
        public INode Operand { get; } = operand;
        public Token Op { get; } = op;
    }

    class FunctionNode(Function name, INode argument, MathFn function) : INode
    { 
        public NodeType Type { get; } = NodeType.Function;
        public Function Name { get; } = name;
        public INode Argument { get; } = argument;
        public MathFn RealFunc { get; } = function;
    }

}
