using System;
using System.Collections.Generic;

//Ejercicio 2: Numeros primos del 1 al 100
//Codificado por: GieziAdael
//Fecha: 02/09/2025

/*
¿Como se que un numero es primo?
Para saber si un numero es primo, se debe dividir todo los numeros menores o iguales a el, y si solo se divide entre 1 
y entre si mismo, entonces es primo.

Ejemplo:
El numero 7 es primo, porque solo se divide entre 1 y entre 7.
El numero 8 no es primo, porque se divide entre 1, 2, 4 y 8.

¿Como se que un numero no es primo?
Si un numero se divide entre otro numero que no sea 1 o el mismo, entonces no es primo.

Logica del programa:
1. Crear un ciclo que recorra los numeros del 1 al 100.
2. Para cada numero, crear un ciclo que divida el numero entre todos los numeros menores o iguales a el.
3. Contar cuantas veces el numero se divide exactamente (residuo 0).
4. Si el numero se divide exactamente 2 veces, entonces es primo.
5. Imprimir el numero primo.
*/

//Codificacion de problema
public class Program
{
    public static void Main(string[] args)
    {
        System.Console.WriteLine("Estos son los siguientes numeros primos del 1 al 100.");
        for (int numero = 1; numero <= 100; numero++)
        {
            int divisiones_a_numero = 1;
            int residuo = 0;
            EsPrimo(numero, divisiones_a_numero, residuo);
        }

        System.Console.ReadKey();
    }

    public static void EsPrimo(int numero, int divisiones_a_numero, int residuo)
    {
        do
        {
            if (numero % divisiones_a_numero == 0) {
                residuo++;
            }
            divisiones_a_numero++;
        } while (divisiones_a_numero <= numero);
        if (residuo == 2)
        {
            System.Console.Write(numero+" ");
        }
    }

}