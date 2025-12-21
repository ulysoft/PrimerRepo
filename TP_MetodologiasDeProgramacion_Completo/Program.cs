// See https://aka.ms/new-console-template for more information
using TP_MetodologiasDeProgramacion_Completo;
using System;


/* Ejercicio 7 - Practica 1
 * Implemente un módulo main que cree una Pila y una Cola, que las llene y que invoque a la 
 * función informar con la pila y cola creadas.
 */
Pila pila = new Pila();
Cola cola = new Cola();
Conjunto conjunto = new Conjunto();
ColeccionMultiple multiple = new ColeccionMultiple(pila, cola); //Ejercicio 9 - Practica 1
/*
 * llenar(pila);
 * llenar(cola);
 * 
 * Practica 1 - Ejercicio 14 Modifique el módulo main:
 */
llenarAlumnos(pila);
llenarAlumnos(cola);
llenarAlumnos(conjunto);
//informar(pila);
//informar(cola);
//informar(multiple); //Ejercicio 9 - Practica 1

//Practica 2 - Ejercicio 7 y 9
Console.WriteLine("\nPractica 2 - Ejercicio 7 y 9\n");
imprimirElementos(pila);
imprimirElementos(cola);
imprimirElementos(conjunto);
Console.ReadKey();

Console.WriteLine("\nOPCIONAL Practica 2 - Ejercicio 12");
Alumno alumnoPromedio = new Alumno(nombreAleatorio(), new Random().Next(99999999), new Random().Next(999999), 6);
cambiarEstrategia(pila, new xPromedio());
AgregadoFiltro mayores = new AgregadoFiltro(pila, alumnoPromedio);
imprimirElementos(mayores);
Console.ReadKey();

Console.WriteLine("\nPractica 2 - Ejercicio 9\n");
Console.WriteLine("\nEstrategia xNombre\n");
informar(pila);

Console.WriteLine("\nEstrategia xLegajo\n");
cambiarEstrategia(pila, new xLegajo());
informar(pila);

Console.WriteLine("\nEstrategia xPromedio\n");
cambiarEstrategia(pila, new xPromedio());
informar(pila);

Console.WriteLine("\nEstrategia xDNI\n");
cambiarEstrategia(pila, new xDNI());
informar(pila);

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
        Comparable nuevo = new Alumno(nombreAleatorio(), new Random().Next(999999999), new Random().Next(99999), new Random().Next(4,10));
        ((Alumno)nuevo).cambiarEstrategia(new xNombre()); //Por defecto los alumnos se comparan por Legajo
        lista.agregar(nuevo);
    }
}

static string nombreAleatorio()
{
    //Metodo auxiliar para crear nombres aleatorios
    string[] nombres={"Olivia", "Emilia", "Isabella", "Catalina", "Emma", "Felipe", "Mateo", "Benjamín", "Valentino", "Bautista", "Emma", "Ava", "Charlotte", "Sophia", "Liam", "Noah", "Oliver", "Elijah", "James", "Anastasia", "Maria", "Daria", "Sofia", "Polina", "Alexander", "Maxim", "Artem", "Dmitry", "Ivan", "Yinuo", "Yujie", "Xinyi", "Yuhan", "Jingyi", "Jiahao", "Yichen", "Zihan", "Haoyu", "Jingyu"};
    string[] apellidos={"González", "Rodríguez", "Gómez", "Fernández", "López", "Smith", "Johnson", "Williams", "Brown", "Jones", "Ivanov", "Kuznetsov", "Smirnov", "Popov", "Petrov", "Li", "Wang", "Zhang", "Liu", "Chen"};
    string nombre=nombres[new Random().Next(nombres.Length)] + " " + apellidos[new Random().Next(apellidos.Length)];
    return nombre;
}

// Practica 2 - Ejercicio 6
// Implemente una función imprimirElementos que reciba un coleccionable y usando el iterador
// del coleccionable imprima todos los elementos del coleccionable
static void imprimirElementos(Agregado coleccionable)
{
    Console.WriteLine("\nPractica 2 - Ejercicio 6 función imprimirElementos()\n");
    Iterador iterador = coleccionable.crearIterador();
    //Tmb se podría hacer con un for(iterador.primero();!iterador.fin();iterador.siguiente())
    while (!iterador.fin())
    {
        Comparable elemento = iterador.actual();
        iterador.siguiente();
        Console.WriteLine(elemento);
    }
}


//Practica 2 - Ejercicio 8
//Implemente una función cambiarEstrategia que reciba un coleccionable y una estrategia de
//comparación (implementada en el ejercicio 1) y asigne esa estrategia a todos los elementos del
//coleccionable
static void cambiarEstrategia(Agregado coleccionable, EstrategiaComparacion nueva)
{
    Iterador iterador = coleccionable.crearIterador();
    for (iterador.primero(); !iterador.fin(); iterador.siguiente())
    {
        Alumno iterado = (Alumno)iterador.actual();
        iterado.cambiarEstrategia(nueva);
    }
}