using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input;
            System.Console.Write("Adj meg egy szöveget: ");
            input=System.Console.ReadLine();
            int betu_count=0;

            if(input.Contains('E') && input.Contains('e'))
            {
                System.Console.WriteLine($"Van benne E és e");
            }
            else
            {
                System.Console.WriteLine("Nem tartalmaz");
            }    

            foreach(char ch in input)
            {
                if(ch == ' ')
                {
                    System.Console.WriteLine();
                    betu_count =0;
                }
                else
                {
                    System.Console.Write(ch);
                    betu_count +=1;
                }
            }
            System.Console.WriteLine(
            );
            System.Console.WriteLine(input.Substring(input.Length-betu_count));
            
        }
    }
}
