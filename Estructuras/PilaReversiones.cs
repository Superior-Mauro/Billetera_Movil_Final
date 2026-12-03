#nullable disable
using System.Collections.Generic;
using BilleteraDigital.Entidades;

namespace BilleteraDigital.Estructuras
{
    public class PilaReversiones
    {
        private NodoOperacion cima;
        public int Cantidad { get; private set; }

        public void Apilar(Operacion op)
        {
            NodoOperacion nuevoNodo = new NodoOperacion(op);
            nuevoNodo.Siguiente = cima;
            cima = nuevoNodo;
            Cantidad++;
        }

        public Operacion Desapilar()
        {
            if (cima == null) return null;

            Operacion op = cima.Datos;
            cima = cima.Siguiente;
            Cantidad--;
            return op;
        }

        public List<Operacion> ObtenerElementos()
        {
            var lista = new List<Operacion>();
            NodoOperacion actual = cima;
            while (actual != null)
            {
                lista.Add(actual.Datos);
                actual = actual.Siguiente;
            }
            return lista;
        }
    }
}