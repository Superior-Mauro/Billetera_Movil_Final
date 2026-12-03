#nullable disable
using System.Collections.Generic;
using BilleteraDigital.Entidades;

namespace BilleteraDigital.Estructuras
{
    public class ListaHistorial
    {
        private NodoOperacion inicio;
        private NodoOperacion fin;
        public int Cantidad { get; private set; }

        public void Registrar(Operacion op)
        {
            NodoOperacion nuevoNodo = new NodoOperacion(op);
            if (inicio == null)
            {
                inicio = nuevoNodo;
                fin = nuevoNodo;
            }
            else
            {
                fin.Siguiente = nuevoNodo;
                fin = nuevoNodo;
            }
            Cantidad++;
        }

        public List<Operacion> ObtenerElementos()
        {
            var lista = new List<Operacion>();
            NodoOperacion actual = inicio;
            while (actual != null)
            {
                lista.Add(actual.Datos);
                actual = actual.Siguiente;
            }
            return lista;
        }
    }
}