using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace paro_paratrlam_tombbe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //tömb feltöltése véletlen számokkal
            int[] szamok = new int[30];
            Random rnd = new Random();
            for (int i = 0; i < szamok.Length; i++)
            {
                szamok[i] = rnd.Next(1, 101);
            }
            //tömb elemeinek a kiíratása
            foreach (var item in szamok)
            {
                Console.Write($"{item}, ");
            }
            //tömbök létrehozása
            int parosDb = 0;
            int paratlanDb = 0;
            foreach (var elem in szamok)
            {
                if (elem % 2 == 0)
                {
                    parosDb++;
                }
                else
                {
                    paratlanDb++;
                }
            }
            int[] paros = new int[parosDb];
            int[] paratlan = new int[paratlanDb];
            int a = 0;
            int b = 0;
            foreach (var item in szamok)
            {
                if (item % 2 == 0)
                {
                    paros[a] = item;
                    a++;
                }
                else
                {
                    paratlan[b] = item;
                    b++;
                }
            }
            Console.WriteLine("\nPáros elemek:");
            foreach (var item in paros)
            {
                Console.Write($"{item}, ");
            }
            Console.WriteLine("\nPáratlan elemek:");
            foreach (var item in paratlan)
            {
                Console.Write($"{item}, ");
            }

            Console.ReadKey();
        }
    }
}
