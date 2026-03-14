using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace TinyScanner
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string inputString = textBox1.Text;

            // 1. The Search Patterns (Must include everything we want to catch)
            string keywords = @"\b(int|float|string|read|write|repeat|until|if|elseif|else|then|end|return|endl|main)\b";
            string identifiers = @"\b[a-zA-Z][a-zA-Z0-9]*\b";
            string numbers = @"\b[0-9]+(\.[0-9]+)?\b";
            string operators = @":=|<>|&&|\|\||<=|>=|<|>|=|\+|-|\*|/";
            string symbols = @"[;{}\(\),]";
            string strings = @"""[^""]*""";
            string comments = @"/\*[\s\S]*?\*/";

            // Combining patterns into one master pattern
            string masterPattern = $"({comments})|({strings})|({keywords})|({identifiers})|({numbers})|({operators})|({symbols})";

            // 2. Prepare the datatable
            DataTable dt = new DataTable();
            dt.Columns.Add("Lexeme");
            dt.Columns.Add("Token Type");

            // 3. Extract all matches (without needing to split).
            MatchCollection matches = Regex.Matches(inputString, masterPattern);

            // 4. The Classification (Naming each caught Lexeme)
            foreach (Match m in matches)
            {
                string lex = m.Value;
                string type = "";

                // Realistic classification
                if (Regex.IsMatch(lex, $@"^({comments})$"))
                    type = "Comment";

                else if (Regex.IsMatch(lex, $@"^({strings})$"))
                    type = "String";

                else if (Regex.IsMatch(lex, $@"^({keywords})$"))
                {
                    if (lex == "int" || lex == "float" || lex == "string")
                        type = "Datatype";
                    else
                        type = "Keyword";
                }

                else if (Regex.IsMatch(lex, $@"^({numbers})$"))
                    type = "Number";

                else if (Regex.IsMatch(lex, $@"^({identifiers})$"))
                    type = "Identifier";

                // Specific classification of operators
                else if (lex == ":=") type = "Assignment_Op";
                else if (lex == "=") type = "Equal_Op";
                else if (lex == "<>") type = "NotEqual_Op";
                else if (lex == "+") type = "Plus_Op";
                else if (lex == "-") type = "Minus_Op";
                else if (lex == "*") type = "Multiply_Op";
                else if (lex == "/") type = "Divide_Op";
                else if (lex == ">") type = "Greater_Than_Op";
                else if (lex == "<") type = "Less_Than_Op";
                else if (lex == "&&") type = "AND_Op";
                else if (lex == "||") type = "OR_Op";

                // Classifying symbols in a specific way
                else if (lex == ";") type = "Semicolon";
                else if (lex == "(") type = "Left_Paren";
                else if (lex == ")") type = "Right_Paren";
                else if (lex == "{") type = "Left_Brace";
                else if (lex == "}") type = "Right_Brace";
                else if (lex == ",") type = "Comma";

                else type = "Unknown";

                dt.Rows.Add(lex, type);
            }

            dataGridView1.DataSource = dt;

            // 5. To find the number of tokens
            textBox2.Text = matches.Count.ToString();

        }
    }
}