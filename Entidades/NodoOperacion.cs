using System;
using System.Collections.Generic;
using System.Text;

#nullable disable
namespace BilleteraDigital.Entidades
{
    public class NodoOperacion
    {
        public Operacion Datos { get; set; }
        public NodoOperacion Siguiente { get; set; }

        public NodoOperacion(Operacion datos)
        {
            Datos = datos;
            Siguiente = null;
        }
    }
}
