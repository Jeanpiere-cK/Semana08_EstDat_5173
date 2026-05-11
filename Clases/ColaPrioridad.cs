using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ColaPrioridad
    {
        public Nodo frente = null;//Inicio y final de la cola
        public Nodo final = null;//Final de la cola
        public void Encolar(Persona p)
        {
            //1. Crear el Nodo
            Nodo nuevo = new Nodo();
            nuevo.dato = p;
            if (frente == null)
            {
                frente = nuevo;
                final = nuevo;
            }
            else
            {
                if (p.prioridad)
                {
                    //Codigo con prioridad
                    if (!frente.dato.prioridad)
                    {
                        //si el dato del frente tiene prioridad
                        nuevo.sig = frente;
                        frente = nuevo;

                    }
                    else
                    {
                        //sabiendo que la cola si tiene elementos con prioridad
                        Nodo temp = frente;
                        while (temp.sig.dato.prioridad)
                        {
                            //temp.sig(siguiente Nodo, la que está al costado).dato(la información de ese nodo).prioridad(cual es el tipo de prio)
                            temp = temp.sig;
                            //cuando el siguiente no tenga prioridad sale con el último dato que tenía prioridad
                        }
                        nuevo.sig = temp.sig;//muestra el nuevo nodo, recordando el ultimo dato con prioridad que leyó
                        //temp.sig (el siguiente nodo, que ya no tiene prioridad)

                        //temp con el ultimo elemento
                        //con prioridad
                    }
                }
                else
                {
                    final.sig = nuevo;
                    final = nuevo;
                }
            }
        }
        public Persona Desencolar()
        {
            Persona p = null;
            if (frente != null)
            {
                p = frente.dato;
                frente = frente.sig;
            }
            return p;
        }
        public void MostrarCola()
        {
            Console.WriteLine("::::::::: FRENTE :::::::::::");
            Nodo temp = frente;
            while (temp != null)
            {
                Console.WriteLine(temp.dato);
                temp = temp.sig;
            }
            Console.WriteLine(":::::::::: FINAL :::::::::::::");


        }
    }
}
