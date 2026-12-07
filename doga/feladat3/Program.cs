using System;
using System.Data;
using System.Formats.Tar;

namespace MyApp
{
    internal class Program
    {  
         static void Main(string[] args)
        {   
             System.Console.Write("Adj meg egy szöveget: ");
            String inp = System.Console.ReadLine();
            char[] betuk = new char[inp.Length];
            int lenght = inp.Length;
            bool van =false;
            int count =0;
            int szo_count=0;
            bool i_o = false;
            string vissza ="";
            string uszo;
            foreach(char ch in inp)
            {
                van =false;
                foreach(char i in betuk)
                {
                    if(ch == i || ch ==' ')
                    {
                        van = true;
                    }
                }
                if(van ==false)
                {
                    betuk[count] = ch;
                    count +=1;
                }
            }
            if(inp.Contains('o') && inp.Contains('i'))
            {
                i_o = true;
            }
            foreach(char ch in inp)
            {
                if(ch!=' ')
                {
                    System.Console.Write(ch);
                    szo_count +=1;
                }
                else
                {
                    System.Console.WriteLine();
                    szo_count=0;
                }
            }
            System.Console.WriteLine();
            uszo = inp.Substring(inp.Length-1-szo_count+1);

            int a_hely = inp.IndexOf('a');
            inp = inp.Remove(a_hely,a_hely+1);
            inp = inp.Insert(a_hely, "A");
            for(int i = inp.Length-1; i>=0; i--)   
            {
                vissza+=inp[i];
            }
        }
    }
}