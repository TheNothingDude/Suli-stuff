using System;
using System.Data;
using System.Formats.Tar;

namespace MyApp
{
    internal class Program
    {  
        //2fel
        static bool PrimeE(long szam)
        {
            bool oszto = false;
            if(szam == 2)
            {
                return true;
            }
            else if(szam %2 ==0 || szam ==1)
            {
                return false;
            }
            else
            {
                for(long i = 3; i * i < szam; i+=2)
                {
                    if(szam % i == 0)
                    {
                        oszto=true;
                    }
                }
                if(oszto)
                {
                    return false;
                }
                else
                {
                    return true;
                }    
            }
      
        }
      static void Main(string[] args)
        {
            System.Console.WriteLine(PrimeE(5600748293801));
        }
    }
}   