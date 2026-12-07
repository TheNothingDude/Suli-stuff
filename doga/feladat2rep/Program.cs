using System;

namespace MyApp
{
    internal class Program
    {
        static bool PrimeE(double a)
        {
            bool van_oszto=false;
            if(a ==2)
            {
                return true;
            }
            if(a ==1 || a %2==0)
            {
                return false;
            }
            for(double i =3; i*i< a && !van_oszto;i+=2)
            {
                if(a%i==0)
                {
                    van_oszto = true;
                }
            }

            if(van_oszto)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        static void Main(string[] args)
        {
            System.Console.WriteLine(PrimeE(125));
        }
    }
}
