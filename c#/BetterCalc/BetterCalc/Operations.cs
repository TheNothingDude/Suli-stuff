using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BetterCalc
{
    class Operations
    {
        static char[] firstPrioList = new char[] { '^', '√' };
        static char[] secondPrioList = new char[] { '*', '/' };
        static char[] thirdPrioList = new char[] { '+', '-' };
        static string[] fgvs = new string[] {"tan", "cos", "sin"};
        public static List<Operations> ops = new List<Operations>();
        char operatorChar { get; set; }
        int priority { get; set; }
        double a { get; set; }
        double b { get; set; }
        string fgv { get; set; }


        private static int GetPriority(char op)
        {
            if (firstPrioList.Contains(op)) return 1;
            if (secondPrioList.Contains(op)) return 2;
            return 3;
        }
        public Operations(char operatorChar, double a)
        {
            this.operatorChar = operatorChar;
            this.a = a;
            priority = GetPriority(operatorChar);
        }
        public Operations(string fgv, double a)
        {
            this.fgv = fgv;
            this.a = a;
            operatorChar = 'x';
        }
        public Operations(char operatorChar, double a, double b)
        {
            this.operatorChar = operatorChar;
            this.a = a;
            this.b = b;
            priority = GetPriority(operatorChar);
        }

        public Operations() { }
        public Operations(Operations other)
        {
            operatorChar = other.operatorChar;
            a = other.a;
            priority = GetPriority(other.operatorChar);

        }
        public static void ParseNext(List<string> tokens)
        {
            char op;
            double a;
            double b;
            if (ops.Count == 0)
            {
                if (fgvs.Contains(tokens[0]))
                {
                    string fgv = tokens[0];
                    a = double.Parse(tokens[1]);
                    tokens.RemoveRange(0, 2);
                    ops.Add(new Operations(fgv, a));
                    return;
                }
                if (tokens[0] == "√")
                {
                    op = tokens[0][0];
                    a = double.Parse(tokens[1]);
                    tokens.RemoveRange(0, 2);
                    ops.Add(new Operations(op, a));
                    return;
                }

                a = double.Parse(tokens[0]);
                char operatorChar = tokens[1][0];
                b = double.Parse(tokens[2]);

                if (operatorChar == '^')
                {
                    tokens.RemoveRange(0, 3);
                    ops.Add(new Operations(operatorChar, a, b));
                    return;
                }
                tokens.RemoveRange(0, 3);
                ops.Add(new Operations(operatorChar, a, b));
                return;
            }
<<<<<<< HEAD
            if (!double.TryParse(tokens[1], out double result))
            {
                op = tokens[1][0];
                b = double.Parse(tokens[2]);
                tokens.RemoveRange(1, 2);
                ops.Add(new Operations(op, b));
                op = tokens[0][0];
                b = (double)ops[ops.Count - 1].Calculate();
                a = (double)ops[ops.Count - 2].Calculate();
                ops.Add(new Operations(op, a, b));
            }
=======
>>>>>>> a7eec9d0b82b581d7b031f205b571b0a29f894f3
            op = tokens[0][0];
            b = double.Parse(tokens[1]);
            a = (double)ops[ops.Count - 1].Calculate();
            tokens.RemoveRange(0, 2);
            ops.Add(new Operations(op, a, b));
        }
        public double? Calculate()
        {
            if (operatorChar == 'x')
            {
                double radiant = a * Math.PI / 180;
                switch (fgv)
                {
                    case "tan":
                        if (Math.Abs(a % 180) == 90) return double.NaN;
                        return Math.Round(Math.Tan(radiant), 10);
                    case "cos":
                        return Math.Round(Math.Cos(radiant), 10);
                    case "sin":
                        return Math.Round(Math.Sin(radiant), 10);
                    default:
                        return null;
                }
            }
            else
            {
                switch (operatorChar)
                {
                    case '+': return a + b;
                    case '-': return a - b;
                    case '/': return a / b;
                    case '*': return a * b;
                    case '^': return Math.Pow(a, b);
                    case '√': return Math.Sqrt(a);
                    default: return null;
                }
            }

        }
    }
}
