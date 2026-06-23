using System;
using System.Collections.Generic;

namespace ToyFactory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Juguete> juguetes = new List<Juguete>();

            juguetes.Add(new Muneca(
                "MUN-101",
                "Sintético"));

            juguetes.Add(new AutoControl(
                "AUT-205",
                2.4));

            Console.WriteLine("Pruebas de Calidad ToyFactory");
            Console.WriteLine("");

            foreach (Juguete juguete in juguetes)
            {
                Console.WriteLine(juguete.ProbarJuguete());
            }
            Console.WriteLine("");
            Console.WriteLine("Fin de las pruebas");

            Console.ReadKey();
        }
    }
}