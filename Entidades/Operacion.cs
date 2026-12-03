#nullable disable
using System;

namespace BilleteraDigital.Entidades
{
    public enum EstadoTransaccion
    {
        PENDIENTE,
        PROCESADO,
        REVERTIDO,
        RECHAZADO_SALDO
    }

    public class Operacion
    {
        public string CodigoOperacion { get; set; }
        public string CuentaOrigen { get; set; }
        public string CuentaDestino { get; set; }
        public decimal Monto { get; set; }
        public string Tipo { get; set; }
        public string AgenciaOrigen { get; set; }
        public EstadoTransaccion Estado { get; set; }
        public DateTime FechaHora { get; set; }

        public Operacion(string codigo, string cuentaOrigen, string cuentaDestino, decimal monto, string tipo, string agencia = "Agencia Central AQP")
        {
            CodigoOperacion = codigo;
            CuentaOrigen = cuentaOrigen;
            CuentaDestino = cuentaDestino;
            Monto = monto;
            Tipo = tipo;
            AgenciaOrigen = agencia;
            Estado = EstadoTransaccion.PENDIENTE;
            FechaHora = DateTime.Now;
        }

        public override string ToString()
        {
            return $"[{CodigoOperacion}] ({Estado}) {Tipo} | {CuentaOrigen} ➔ {CuentaDestino} | S/ {Monto:N2}";
        }
    }
}