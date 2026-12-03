#nullable disable
namespace BilleteraDigital.Entidades
{
    public class CuentaBancaria
    {
        public string NumeroCuenta { get; set; }
        public string Dni { get; set; }
        public string NombresApellidos { get; set; }
        public string Telefono { get; set; }
        public string LugarResidencia { get; set; }
        public string Ocupacion { get; set; }
        public decimal Saldo { get; set; }

        public CuentaBancaria(string numeroCuenta, string dni, string nombres, string telefono, string residencia, string ocupacion, decimal saldoInicial)
        {
            NumeroCuenta = numeroCuenta;
            Dni = dni;
            NombresApellidos = nombres;
            Telefono = telefono;
            LugarResidencia = residencia;
            Ocupacion = ocupacion;
            Saldo = saldoInicial;
        }
    }
}