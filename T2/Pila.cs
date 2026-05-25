using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2
{
    public class Pila
    {
        public Nodo cima = null;

        public void Apilar(Persona p)
        {
            Nodo nuevo = new Nodo(p);
            nuevo.sig = cima;
            cima = nuevo;
        }

        public Persona Desapilar()
        {
            if (cima == null) return null;

            Persona dato = cima.dato;
            cima = cima.sig;
            return dato;
        }

        public bool EstaVacia()
        {
            return cima == null;
        }

        public void Mostrar()
        {
            Nodo aux = cima;
            while (aux != null)
            {
                Console.WriteLine(aux.dato);
                aux = aux.sig;
            }
        }

       // EJERCICIO 1: RETIRAR CONTENEDOR
        public void RetirarPorDni(int dni)
        {
            Pila temporal = new Pila();

            while (!EstaVacia() && cima.dato.dni != dni)
            {
                temporal.Apilar(Desapilar());
            }

            if (!EstaVacia())
            {
                Console.WriteLine("Contenedor retirado:");
                Console.WriteLine(Desapilar());
            }

            while (!temporal.EstaVacia())
            {
                Apilar(temporal.Desapilar());
            }
        }
    }
}
