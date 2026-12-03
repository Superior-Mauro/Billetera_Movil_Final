#nullable disable
using System;
using BilleteraDigital.Entidades;

namespace BilleteraDigital.Estructuras
{
    public class NodoArbol
    {
        public Operacion Datos { get; set; }
        public NodoArbol Izquierdo { get; set; }
        public NodoArbol Derecho { get; set; }

        public NodoArbol(Operacion datos)
        {
            Datos = datos;
            Izquierdo = null;
            Derecho = null;
        }
    }

    public class ArbolBusquedaOperaciones
    {
        public NodoArbol Raiz { get; private set; }
        public int ComparacionesUltimaBusqueda { get; private set; }

        public bool ExisteCodigo(string codigo)
        {
            return Buscar(codigo) != null;
        }

        public void Insertar(Operacion op)
        {
            Raiz = InsertarRecursivo(Raiz, op);
        }

        private NodoArbol InsertarRecursivo(NodoArbol actual, Operacion op)
        {
            if (actual == null) return new NodoArbol(op);

            int comparacion = string.Compare(op.CodigoOperacion, actual.Datos.CodigoOperacion, StringComparison.OrdinalIgnoreCase);

            if (comparacion < 0)
                actual.Izquierdo = InsertarRecursivo(actual.Izquierdo, op);
            else if (comparacion > 0)
                actual.Derecho = InsertarRecursivo(actual.Derecho, op);

            return actual;
        }

        public Operacion Buscar(string codigo)
        {
            ComparacionesUltimaBusqueda = 0;
            NodoArbol actual = Raiz;

            while (actual != null)
            {
                ComparacionesUltimaBusqueda++;
                int comparacion = string.Compare(codigo, actual.Datos.CodigoOperacion, StringComparison.OrdinalIgnoreCase);

                if (comparacion == 0)
                    return actual.Datos;
                else if (comparacion < 0)
                    actual = actual.Izquierdo;
                else
                    actual = actual.Derecho;
            }
            return null;
        }
    }
}