using System;
using System.Collections.Generic;

namespace QuickDrop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Envio> envios = new List<Envio>();

            envios.Add(new EnvioExpress(
                "Av. Libertador 1234",
                24));

            envios.Add(new EnvioFragil(
                "Calle Belgrano 567",
                "espuma protectora"));

            Console.WriteLine("");
            Console.WriteLine("Sistema de Entregas QuickDrop");

            foreach (Envio envio in envios)
            {
                Console.WriteLine(envio.ProcesarEntrega());
            }

            Console.WriteLine("");
            Console.WriteLine("Fin del procesamiento");

            Console.ReadKey();
        }
    }
}