#nullable disable
using System.Collections.Generic;
using BilleteraDigital.Entidades;

namespace BilleteraDigital.Estructuras
{
    public class ColaTransacciones
    {
        private NodoOperacion frente;
        private NodoOperacion final;
        public int Cantidad { get; private set; }
        public int CapacidadMaxima { get; set; }

        public ColaTransacciones(int capacidadMaxima = 15)
        {
            CapacidadMaxima = capacidadMaxima;
            Cantidad = 0;
        }

        public bool Encolar(Operacion op)
        {
            if (Cantidad >= CapacidadMaxima) return false;

            NodoOperacion nuevoNodo = new NodoOperacion(op);
            if (frente == null)
            {
                frente = nuevoNodo;
                final = nuevoNodo;
            }
            else
            {
                final.Siguiente = nuevoNodo;
                final = nuevoNodo;
            }
            Cantidad++;
            return true;
        }

        public Operacion Desencolar()
        {
            if (frente == null) return null;

            Operacion op = frente.Datos;
            frente = frente.Siguiente;
            if (frente == null) final = null;
            Cantidad--;
            return op;
        }

        public List<Operacion> ObtenerElementos()
        {
            var lista = new List<Operacion>();
            NodoOperacion actual = frente;
            while (actual != null)
            {
                lista.Add(actual.Datos);
                actual = actual.Siguiente;
            }
            return lista;
        }
    }
}