using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Semana_7_B
{
    class Ejercicio_1
    {
        static void Main(string[] args) 
        {
            //Cree un programa en C# que permita al usuario ingresar números enteros. El programa debe
            //contar cuántos números positivos, negativos y ceros se han ingresado.El bucle debe continuar
            //hasta que el usuario ingrese el número 999, que debe actuar como clave de salida.Al finalizar, el
            //programa mostrará el número total de positivos, negativos y ceros ingresados.
            int numero;
            int positivos = 0;
            int negativos = 0;
            int ceros = 0;
            Console.WriteLine("Ingrese números enteros (999 para terminar):");
            Console.Write("Número: ");
            numero = int.Parse(Console.ReadLine());
            do
                {
                if (numero > 0)
                {
                    positivos++;
                }
                else if (numero < 0)
                {
                    negativos++;
                }
                else
                {
                    ceros++;
                }
                Console.Write("Número: ");
                numero = int.Parse(Console.ReadLine());
            } while (numero != 999);
            Console.WriteLine("Usted coloco" + positivos + " números positivos, " + negativos + " números negativos y " + ceros + " ceros.");
        }
    }
}
