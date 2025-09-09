using librairieP;
using System;


namespace AppConsolePizza
{
    class Program
    {
        static void Main(string[] args)
        {
            // Création des pizzas
            Pizza reine = new Pizza("Reine");
            Pizza calzone = new Pizza("Calzone");

            // Affichage pour vérifier
            Console.WriteLine("Pizza 1: " + reine.Nom);
            Console.WriteLine("Pizza 2: " + calzone.Nom);
        }
    }
}
