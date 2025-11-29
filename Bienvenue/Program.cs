using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bienvenue
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ce programme permet de nous souhaiter la bienvenue");

            //Récupération du nom
            Console.WriteLine("Saisissez votre nom");
            string nom = Console.ReadLine();


            //Récupération du prennom
            Console.WriteLine("Saisissez votre prenom");
            string prenom = Console.ReadLine();


            //Récupération du email
            Console.WriteLine("Saisissez votre email");
            string email = Console.ReadLine();

            //Affichage du mot de bienvenue
            Console.WriteLine($"Bonjour {prenom} {nom} votre email est {email}");
        }
    }
}
