using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Denombrements
{
    class Program
    {
        // multiplie tous les nombres de depart à arrivee
        static long Multiplier(int depart, int arrivee)
        {
            long r = 1;
            for (int k = depart; k <= arrivee; k++)
                r *= k;
            return r;
        }
        static void Main(string[] args)
        {
            int nombre = 1;
            while (nombre != 0)
            {
                Console.WriteLine("Permutation ...................... 1");
                Console.WriteLine("Arrangement ...................... 2");
                Console.WriteLine("Combinaison ...................... 3");
                Console.WriteLine("Quitter .......................... 0");
                Console.Write("Choix :                            ");
                nombre = int.Parse(Console.ReadLine());

                if (nombre == 0) { Environment.Exit(0); }
                if (nombre < 0 || nombre > 3)
                {
                    Console.WriteLine("Choix incorrect");
                    continue;
                }
                if (nombre == 1)
                {
                    // le nombre d'éléments à gérer
                    Console.Write("nombre total d'éléments à gérer = ");
                    int n = int.Parse(Console.ReadLine());

                    // calcul de r
                    long r = Multiplier(1, n);
                    Console.WriteLine(n + "! = " + r);
                    

                }
                else
                {
                    if (nombre == 2)

                    {
                        // le nombre d'éléments à gérer
                        Console.Write("nombre total d'éléments à gérer = ");
                        
                        // saisir le nombre
                        int t = int.Parse(Console.ReadLine());

                        // le sous ensemble
                        Console.Write("nombre d'éléments dans le sous ensemble = ");

                        // saisir le nombre
                        int n = int.Parse(Console.ReadLine());

                        // calcul de r
                        long r = Multiplier(t - n + 1, t);
                        Console.WriteLine("résultat = " + (r));

                    }
                    else
                    {
                        // le nombre d'éléments à gérer
                        Console.Write("nombre total d'éléments à gérer = ");
                       
                        // saisir le nombre
                        int t = int.Parse(Console.ReadLine());
                        
                        // le sous ensemble
                        Console.Write("nombre d'éléments dans le sous ensemble = ");
                        
                        // saisir le nombre
                        int n = int.Parse(Console.ReadLine());

                        // calcul de r1
                        long r1 = Multiplier(t - n + 1, t); 

                        // calcul de r2
                        long r2 = Multiplier(1, n);

                        // calcul de r3
                        Console.WriteLine("résultat = " + (r1 / r2));
                        
                    }
                }
            }
            Console.ReadLine();
        }
    }
}