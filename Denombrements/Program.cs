using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Denombrements
{
    class Program
    {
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

                if (nombre == 1)
                {
                    // le nombre d'éléments à gérer
                    Console.Write("nombre total d'éléments à gérer = ");
                    int n = int.Parse(Console.ReadLine()); 

                   // calcul de r
                    long r = 1;
                    for (int k = 1; k <= n; k++)
                        r *= k;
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
                        long r = 1;
                        for (int k = (t - n + 1); k <= t; k++)
                            r *= k;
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
                        long r1 = 1;
                        for (int k = (t - n + 1); k <= t; k++)
                            r1 *= k;
                       
                        // calcul de r2
                        long r2 = 1;
                        for (int k = 1; k <= n; k++)
                            r2 *= k;
                       
                        // calcul de r3
                        Console.WriteLine("résultat = " + (r1 / r2));
                        
                    }
                }
            }
            Console.ReadLine();
        }
    }
}