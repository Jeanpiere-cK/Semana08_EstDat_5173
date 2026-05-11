using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Clases
{
    public class Persona
    {
        public string nombre;
        public string apellidos;
        public int edad;
        public bool prioridad;

        public override string ToString()
        {
            return $" ------------------------\n" +
                    $"| Nombre    : {nombre}   |\n" +
                    $"| Apellidos : {apellidos}|\n" +
                    $"| Edad      : {edad}     |\n" +
                    $"| Prioridad : {prioridad}|\n" +
                    $" ------------------------\n";
        }
    }
}