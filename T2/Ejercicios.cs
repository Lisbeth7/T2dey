using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2
{
    public class Ejercicios
    {
        public void Ej1()
        {
            Pila pila = new Pila();

            pila.Apilar(new Persona(1, "Caja1", 0));
            pila.Apilar(new Persona(2, "Caja2", 0));
            pila.Apilar(new Persona(3, "Caja3", 0));
            pila.Apilar(new Persona(4, "Caja4", 0));

            pila.Mostrar();
            pila.RetirarPorDni(3);
            pila.Mostrar();
        }

        public void Ej2()
        {
            string palabra = "ana";

            Pila pila = new Pila();
            Cola cola = new Cola();

            foreach (char c in palabra)
            {
                Persona p = new Persona(0, c.ToString().ToLower(), 0);
                pila.Apilar(p);
                cola.Encolar(p);
            }

            bool esPalindromo = true;

            while (!pila.EstaVacia())
            {
                if (pila.Desapilar().nombre != cola.Desencolar().nombre)
                {
                    esPalindromo = false;
                    break;
                }
            }

            Console.WriteLine(esPalindromo);
        }

        public void Ej3()
        {
            Cola c1 = new Cola();
            Cola c2 = new Cola();
            Cola c3 = new Cola();

            c1.Encolar(new Persona(1, "Ana", 20));
            c2.Encolar(new Persona(2, "Luis", 30));

            while (!c1.EstaVacia() || !c2.EstaVacia())
            {
                if (!c1.EstaVacia()) c3.Encolar(c1.Desencolar());
                if (!c2.EstaVacia()) c3.Encolar(c2.Desencolar());
            }

            c3.Mostrar();
        }

        public void Ej4()
        {
            Arbol a = new Arbol();

            a.RegistrarPaciente(new Persona(105, "Carlos", 45));
            a.RegistrarPaciente(new Persona(102, "Ana", 32));

            a.MostrarPacientes();
            a.BuscarPaciente(102);
            a.DepurarPaciente(105);
        }
    }
}
