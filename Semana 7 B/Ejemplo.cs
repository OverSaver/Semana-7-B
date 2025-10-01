using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana_7_B
{
    class Ejemplo
    {

        static void Main(string[] args)
        {
            // Suponga que se tiene un conjunto de deportistas calificados.
            // Realizar un programa que permita mostrar la nacionalidad del
            // deportista que tenga la estatura más alta de todos los 
            // participantes y cuántos son peruanos, considere una 
            // pregunta para saber si se registrará o no al siguiente 
            // deportista

            int deportistas, altura, altMax = 0, cont = 1, cantPeru = 0;
            string nacionalidad, nacionMa = "";

            Console.WriteLine("Ingrese la cantidad de deportistas a registrar: ");
            deportistas = int.Parse(Console.ReadLine());

            while (cont <= deportistas)
            {
                Console.WriteLine("Ingrese la nacionalidad: ");
                nacionalidad = Console.ReadLine();

                Console.WriteLine("Ingrese la altura en cm: ");
                altura = int.Parse(Console.ReadLine());

                if (altura < 50 || altura > 300)
                {
                    Console.WriteLine("Altura incorrecta, ingrese una altura entre 50 y 300 cm");
                    continue;
                }

                // Proceso
                if (altura > altMax)
                {
                    altMax = altura;
                    nacionMa = nacionalidad;
                }

                if (nacionalidad.ToLower() == "peruano" || nacionalidad.ToLower() == "peruana")
                {
                    cantPeru++;
                }

                cont++;
            }

            Console.WriteLine("La nacionalidad del deportista más alto es: " + nacionMa + " con una altura de " + altMax + " cm");
            Console.WriteLine("La cantidad de deportistas peruanos es: " + cantPeru);
            Console.ReadKey();
        }

    }
}
