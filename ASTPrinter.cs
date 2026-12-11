using System;

namespace DiffX
{
    static class AstPrinter
    {
        public static void Print(INode node)
        {
            PrintNode(node, "", true);
        }

        private static void PrintNode(
            INode node,
            string indent,
            bool isLast)
        {
            Console.Write(indent);
            Console.Write(isLast ? "└── " : "├── ");

            string childIndent = indent + (isLast ? "    " : "│   ");

            switch (node)
            {
                case NumberNode number:
                    Console.WriteLine($"Number: {number.Number}");
                    break;

                case VariableNode variable:
                    Console.WriteLine($"Variable: {variable.Name}");
                    break;

                case BinaryOperationNode binary:
                    Console.WriteLine($"Binary: {binary.Op}");

                    PrintNode(binary.Left, childIndent, false);
                    PrintNode(binary.Right, childIndent, true);
                    break;

                case UnaryOperationNode unary:
                    Console.WriteLine($"Unary: {unary.Op.Str}");

                    PrintNode(unary.Operand, childIndent, true);
                    break;

                case FunctionNode function:
                    Console.WriteLine($"Function: {function.Name.ToString().ToLower()}");

                    PrintNode(function.Argument, childIndent, true);
                    break;

                default:
                    Console.WriteLine($"Unknown node: {node.Type}");
                    break;
            }
        }
    }
}
