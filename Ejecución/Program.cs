using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejecución
{
    public class Program
    {
        static void Main(string[] args)
        {
            Persona p1 = new Persona();
            p1.nombre = "Juan";
            p1.apellidos = "Pérez";
            p1.edad = 19;
            p1.prioridad = false;

            Persona p2= new Persona();
            p2.nombre = "Valeria";
            p2.apellidos = "Hinostroza";
            p2.edad = 20;
            p2.prioridad = false;

            Persona p3 = new Persona();
            p1.nombre = "Pedro";
            p1.apellidos = "Torres";
            p1.edad = 23;
            p1.prioridad = false;

            Persona p4 = new Persona();
            p4.nombre = "Mateo";
            p4.apellidos = "Ramos";
            p4.edad = 18;
            p4.prioridad = false;

            Persona p5 = new Persona();
            p5.nombre = "Juan";
            p5.apellidos = "Pérez";
            p5.edad = 19;
            p5.prioridad = true;

            Persona p6 = new Persona();
            p6.nombre = "Lucia";
            p6.apellidos = "Reyes";
            p6.edad = 25;
            p6.prioridad = false;

            Persona p7 = new Persona();
            p7.nombre = "Lionel";
            p7.apellidos = "Messi";
            p7.edad = 38;
            p7.prioridad = true;

            ColaPrioridad cp = new ColaPrioridad();

            Console.WriteLine("Elemento por Encolar . . ");
            cp.Encolar(p1);
            cp.MostrarCola();
            Console.ReadKey();

            Console.WriteLine("Elemento por Encolar . . ");
            cp.Encolar(p2);
            cp.MostrarCola();
            Console.ReadKey();

            Console.WriteLine("Elemento por Encolar . . ");
            cp.Encolar(p3);
            cp.MostrarCola();
            Console.ReadKey();

            Console.WriteLine("Elemento por Encolar . . ");
            cp.Encolar(p4);
            cp.MostrarCola();
            Console.ReadKey();

            Console.WriteLine("Elemento por Encolar . . ");
            cp.Encolar(p5);
            cp.MostrarCola();
            Console.ReadKey();

            Console.WriteLine("Elemento por Encolar . . ");
            cp.Encolar(p6);
            cp.MostrarCola();
            Console.ReadKey();
            
            Console.WriteLine("Elemento por Encolar . . ");
            cp.Encolar(p7);
            cp.MostrarCola();
            Console.ReadKey();
        }
        
    }
}
