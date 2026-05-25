using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2
{
    public class Persona
    {
        public int dni;
        public string nombre;
        public int edad;

        public Persona() { }

        public Persona(int dni, string nombre, int edad)
        {
            this.dni = dni;
            this.nombre = nombre;
            this.edad = edad;
        }

        public override string ToString()
        {
            return $"DNI: {dni} \nNombre: {nombre} \nEdad: {edad}";
        }
    }
}
