// I1. Obtén con linq los mayores a 7 ordenados de mayor a menor, cuantos son y cuantos suman
/*using System;
using System.Collections.Generic;
using System.Linq;
namespace Ejercios_nivel_intermedio;
class Program
{
    static void Main(string[] args)
    {
        int mayores = 0;
        List<int> numeros = new List<int> { 5, 12, 8, 20, 3 };
        numeros.Where(n => n > 7)
               .OrderByDescending(n => n)
               .ToList()
               .ForEach(n => Console.WriteLine(n));
        mayores = numeros.Count(n => n > 7);
        int suma = numeros.Where(n => n > 7).Sum();
        Console.WriteLine("Cantidad de números mayores a 7: " + mayores);
        Console.WriteLine("Suma de números mayores a 7: " + suma);
    }
}*/

// I2 Crear un Dictionary<string int> con 3 personas y sus edades
using System;
using System.Collections.Generic;
namespace ejercicio_nivel_intermedio_Dictionary;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Ejercicio 2: Crear un Dictionary<string, int> con 3 personas y sus edades");
        Console.WriteLine("Ingrese el nombre de la persona para octener sus edad: ");
        string persona = Console.ReadLine();
        var personas = new Dictionary<string, int>
        {
            { "Juan", 25 },
            { "María", 30 },
            { "Pedro", 20 }
        };
        if (personas.TryGetValue(persona, out int edad))
        {
            Console.WriteLine($"La edad de {persona} es: {edad}");
        }
        else
        {
            Console.WriteLine($"No se encontró la persona: {persona}");
        } 
    }
}
