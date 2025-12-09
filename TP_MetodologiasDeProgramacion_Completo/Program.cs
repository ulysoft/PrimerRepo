// See https://aka.ms/new-console-template for more information
using TP_MetodologiasDeProgramacion_Completo;
using System;


/* Ejercicio 7 - Practica 1
 * Implemente un módulo main que cree una Pila y una Cola, que las llene y que invoque a la 
 * función informar con la pila y cola creadas.
 */
Pila pila = new Pila();
Cola cola = new Cola();
ColeccionMultiple multiple = new ColeccionMultiple(pila, cola); //Ejercicio 9 - Practica 1
/*
 * llenar(pila);
 * llenar(cola);
 * 
 * Practica 1 - Ejercicio 14 Modifique el módulo main:
 */
llenarAlumnos(pila);
llenarAlumnos(cola);
informar(pila);
informar(cola);
informar(multiple); //Ejercicio 9 - Practica 1

Console.ReadKey();











/* Practica 1 - Ejercicio 5
 * Implemente una función llenar que reciba un Coleccionable y que le agregue 20 comparables elegidos al azar
 */
static void llenar(Coleccionable coleccionable)
{
    for (int i = 1; i <= 20; i++)
    {
        coleccionable.agregar(new Numero(new Random().Next(100)));
    }
}

/* Practica 1 - Ejercicio 6
 * Implemente una función informar que reciba un Coleccionable e imprima por consola la cantidad de elementos 
 * que tiene el coleccionable recibido por parámetro, el elemento mínimo, el máximo y si contiene, o no, como 
 * elemento un valor leído por teclado.
 */
static void informar(Coleccionable coleccion)
{
    Console.WriteLine("Cantidad de elementos: {0}\n" +
        "Elemento más chico de la coleccion {1}\n" +
        "Elemento más grande de la coleccion {2}\n",coleccion.cuantos(),coleccion.minimo(),coleccion.maximo());
    //De momento omiti la parte de leer por teclado y buscar un elemento en la coleccion
}

// Practica 1 - Ejercicio 13
//Implemente una función llenaAlumnos que reciba un Coleccionable y que le agregue 20 alumnos elegidos al azar.
static void llenarAlumnos(Coleccionable lista)
{
    for (int i = 1; i <= 20; i++)
    {
        Comparable nuevo = new Alumno("Alumno "+i, new Random().Next(999999999), new Random().Next(99999), new Random().Next(4,10));
        lista.agregar(nuevo);
    }
}