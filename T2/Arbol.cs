using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2
{
    public class Arbol
    {
        private Nodo raiz = null;

        public void RegistrarPaciente(Persona p)
        {
            raiz = Insertar(raiz, p);
        }

        private Nodo Insertar(Nodo nodo, Persona p)
        {
            if (nodo == null) return new Nodo(p);

            if (p.dni < nodo.dato.dni)
                nodo.izq = Insertar(nodo.izq, p);
            else if (p.dni > nodo.dato.dni)
                nodo.der = Insertar(nodo.der, p);

            return nodo;
        }

        public void BuscarPaciente(int dni)
        {
            Nodo res = Buscar(raiz, dni);

            if (res != null)
                Console.WriteLine(res.dato);
            else
                Console.WriteLine("No encontrado");
        }

        private Nodo Buscar(Nodo nodo, int dni)
        {
            if (nodo == null) return null;

            if (dni < nodo.dato.dni)
                return Buscar(nodo.izq, dni);
            else if (dni > nodo.dato.dni)
                return Buscar(nodo.der, dni);
            else
                return nodo;
        }

        public void DepurarPaciente(int dni)
        {
            raiz = Eliminar(raiz, dni);
        }

        private Nodo Eliminar(Nodo nodo, int dni)
        {
            if (nodo == null) return null;

            if (dni < nodo.dato.dni)
                nodo.izq = Eliminar(nodo.izq, dni);
            else if (dni > nodo.dato.dni)
                nodo.der = Eliminar(nodo.der, dni);
            else
            {
                if (nodo.izq == null) return nodo.der;
                if (nodo.der == null) return nodo.izq;

                Nodo min = Minimo(nodo.der);
                nodo.dato = min.dato;
                nodo.der = Eliminar(nodo.der, min.dato.dni);
            }

            return nodo;
        }

        private Nodo Minimo(Nodo nodo)
        {
            while (nodo.izq != null)
                nodo = nodo.izq;

            return nodo;
        }

        public void MostrarPacientes()
        {
            InOrden(raiz);
        }

        private void InOrden(Nodo nodo)
        {
            if (nodo != null)
            {
                InOrden(nodo.izq);
                Console.WriteLine(nodo.dato);
                InOrden(nodo.der);
            }
        }
    }
}
