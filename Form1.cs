namespace DiffX
{
    public partial class Form1 : Form
    {
        private readonly Lexer _lexer = new();
        private readonly Parser _parser = new([]);

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void CalculateButton_Click(object sender, EventArgs e)
        {
            var tokenList = _lexer.Tokenize(EquationInput.Text);
            Lexer.PrintTokenList(tokenList);
         
            _parser.Tokens = [.. tokenList];
            var root = _parser.Parse();
            _parser.Reset();
            AstPrinter.Print(root);

            var differentiated = Differentiator.Differentiate(root);
            //AstPrinter.Print(differentiated);
        }

        private void EquationInput_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
