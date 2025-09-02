using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana3Fundamentos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //PROBLEMA: Muestre tu edad, tu nombre y tu estatura
            // y que indique que edad tendras dentro de 30 años
            //ENTRADA
            int edad ;//int : numeros enteros = 18
            string nombre;//string : cadena e caracteres "A-Z, 1-9 y /&-@
                          //Sergio Esteban
            float estatura;// 1.81
            //float : hasta 6 a 9 digitos decimales= 132.123456789
            //double : hasta 12 a 18 digitos decimales
            //decimal : hasta 24 a 36 digitos decimales

            //PROCESO (Algoritmo , resolver el problema)
            Console.WriteLine("Ingrese su Nombre: ");//imprimir una cadena(mensaje) en la consola
            nombre =Console.ReadLine();
            Console.WriteLine("Ingrese su Edad: ");
            edad = int.Parse( Console.ReadLine());
            Console.WriteLine("Ingrese su Estatura: ");
            estatura =float.Parse( Console.ReadLine());
            int edadf = edad + 30;
            
            int edadin = 2025 - edad;


            //SALIDA
            Console.WriteLine("Bienvenido!!| :");
            Console.WriteLine( nombre + " con la edad de " + edad +  " años " + " y con una estatura de "+ estatura);
            Console.WriteLine("Tendras dentro de 30 años la siguiente edad: " + edadf + " años");
            Console.WriteLine("Naciste en el siguiente año: " + edadin);
            

        }
    }
}
