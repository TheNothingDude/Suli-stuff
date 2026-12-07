using System;
using System.Data;
using System.Formats.Tar;

namespace MyApp
{
    internal class Program
    {  
         static void Main(string[] args)
        {
            //1fel
            int[] pont = new int[70];
            Random rnd = new Random();
            int osszeg=0;
            int atlag;
            int keves=0;
            int min_index =0;
            int max_index= 0;
            int max;
            int min;
            bool vane =false;
            int[] valogat = new int[70];
            for(int i =0; i < pont.Length; i++)
            {
                pont[i] = rnd.Next(0,120);
            }
            max= pont[0]; 
            min =pont[0];
            int c =0; 
            foreach(int i in pont)
            {
                osszeg+=i;
                if(i < 50)
                {
                    keves+=1;
                }
                if(i >= 50 && i<=75)
                {
                    
                    valogat[c] = i;
                    c+=1;
                }
            }
            atlag = osszeg /pont.Length;
            for(int i =0; i< pont.Length; i++)
            {
                if(max < pont[i])
                {
                    max = pont[i];
                    max_index = i;
                }
                if(min > pont[i])
                {
                    min = pont[i];
                    min_index=i;
                }
                if(pont[i]/(float)(osszeg) > 0.97)
                {
                   vane = true; 
                }
            }

            for(int i =0; i<c-1; i++)
            {
                for(int j = i+1; j>0&& valogat[j] < valogat[j-1]; j--)
                {
                    valogat[j] ^= valogat[j-1];
                    valogat[j-1] ^= valogat[j];
                    valogat[j] ^= valogat[j-1];
                }
            }
        }
    }
}