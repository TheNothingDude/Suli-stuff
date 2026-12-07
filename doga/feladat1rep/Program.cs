using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int[] pontok = new int[150];
            int osszeg=0;
            float atlag;
            int c =0;
            bool kilencvenotszazalek= false;
            int max,max_index=0; 
            int[] ujarray = new int[pontok.Length];
            for(int i =0; i<pontok.Length; i++)
            {
                pontok[i] = rnd.Next(0,151);
            }
            foreach(int i in pontok)
            {
                osszeg+=i;
            }
            max = pontok[0];
            atlag = (float) (osszeg)/ pontok.Length;
            System.Console.WriteLine(atlag);
            foreach(int i in pontok)
            {
                if(i > 90)
                {
                    c+=1;
                }
                if(i/150.0>0.95)
                {
                    kilencvenotszazalek = true;
                }
            }
            System.Console.WriteLine(c);
            System.Console.WriteLine($"Volt-e 95%-ot doga: {kilencvenotszazalek}");
            for(int i =1;  i<pontok.Length; i++)
            {
                if(pontok[i] > max)
                {
                    max = pontok[i];
                    max_index = i;
                }
            }
            System.Console.WriteLine($"legjobb eredmeny idexe: {max_index}");
            foreach(int i in pontok)
            {
                if(i<90)
                {
                    ujarray.Append(i);
                }
            } 

            for(int i =0; i< pontok.Length-1; i++)
            {
                int min_index = i;
                for(int j = i+1;j < pontok.Length; j++)
                {
                    if(pontok[min_index]> pontok[j])
                    {
                        min_index = j;
                    }
                }
                if(min_index !=i)
                {
                    pontok[min_index] ^= pontok[i];
                    pontok[i] ^= pontok[min_index];
                    pontok[min_index] ^= pontok[i];
                }
            }
            foreach(int i in pontok)
            {
                System.Console.Write($"{i} ");
            }
        }
    }
}