using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace NumerosRandom
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese un numero entero: ");
            List<int> cantidad = new List<int>();

            //Variables
            char letra = 's';
            bool bandera = true;
            int i = 1, suma = 0, sumaPar = 0, sumaImpar = 0, contPositivo = 0, contNegativo = 0, contCero = 0, contPar = 0, contImpar = 0;
            double raizPares = 0;
            double residuoImpar = 0;


            // Ciclo para permitir al usuario ingresar varios números
            while (bandera == true)
            {
                int numero = int.Parse(Console.ReadLine());  // Lee y convierte el número ingresado por el usuario.
                cantidad.Add(numero); // Agrega el número a la lista.
                Console.WriteLine("Desea ingresar otro numero?(s/n): ");
                letra = char.Parse(Console.ReadLine());
                if (letra == 's' || letra == 'S')
                {

                    Console.Clear(); // Limpia la consola.
                    Console.WriteLine("Ingrese otro numero entero: ");
                    i++; // Incrementa el contador para el número de entradas.
                }
                else
                {
                    bandera = false; // Si el usuario no desea ingresar más números, se sale del ciclo.
                }
            }

            for (int j = 0; j < i; j++)
            {
                suma = suma + cantidad[j]; // Suma el número actual a la suma total.
                if (cantidad[j] > 0)
                {
                    contPositivo++;
                }
                else if (cantidad[j] < 0)
                {
                    contNegativo++;
                }
                else if (cantidad[j] == 0)
                {
                    contCero++;
                }
                // estos 2 if cuentan cuántos números pares e impares se han ingresado
                if (cantidad[j] % 2 == 0)
                {
                    contPar++;
                    sumaPar += cantidad[j];
                }
                else if (cantidad[j] % 2 != 0)
                {
                    contImpar++;
                    sumaImpar += cantidad[j];
                }


            }
            // Calcula la raíz cuadrada de la suma de los números pares utilizando la libreria Math exactamente la funcion Sqrt 
            raizPares = Math.Sqrt(sumaPar);
            // Calcula el residuo de la suma de los impares dividido entre 7
            residuoImpar = sumaImpar % 7;

            Console.WriteLine($"La cantidad de numeros positivos que hay son: {contPositivo}");
            Console.WriteLine($"La cantidad de numeros negativos que hay son: {contNegativo}");
            Console.WriteLine($"La cantidad de ceros que hay son: {contCero}");
            Console.WriteLine($"La cantidad de numeros pares que hay son: {contPar}");
            Console.WriteLine($"La cantidad de numeros impares que hay son: {contImpar}");

            Console.WriteLine($"La suma de todos los numeros es {suma}");
            Console.WriteLine($"La suma de todos los numeros pares es {sumaPar}");
            Console.WriteLine($"La suma de todos los numeros impares es {sumaImpar}");
            Console.WriteLine($"La raiz cuadrada de los numeros pares es {raizPares}");
            Console.WriteLine($"el residuo de los numeros impares dividido por 7 es: {residuoImpar}");

        }
    }
}