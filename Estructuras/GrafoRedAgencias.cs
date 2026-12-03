#nullable disable
using System.Collections.Generic;

namespace BilleteraDigital.Estructuras
{
    public class AristaAgencia
    {
        public string Destino { get; set; }
        public int LatenciaMs { get; set; }

        public AristaAgencia(string destino, int latenciaMs)
        {
            Destino = destino;
            LatenciaMs = latenciaMs;
        }
    }

    public class GrafoRedAgencias
    {
        private Dictionary<string, List<AristaAgencia>> adyacencia = new Dictionary<string, List<AristaAgencia>>();

        public void AgregarAgencia(string nombre)
        {
            if (!adyacencia.ContainsKey(nombre))
                adyacencia[nombre] = new List<AristaAgencia>();
        }

        public void ConectarAgencias(string origen, string destino, int latenciaMs)
        {
            AgregarAgencia(origen);
            AgregarAgencia(destino);
            adyacencia[origen].Add(new AristaAgencia(destino, latenciaMs));
            adyacencia[destino].Add(new AristaAgencia(origen, latenciaMs));
        }

        public (List<string> Ruta, int LatenciaTotal) ObtenerRutaOptima(string inicio, string fin)
        {
            var distancias = new Dictionary<string, int>();
            var previos = new Dictionary<string, string>();
            var noVisitados = new List<string>();

            foreach (var nodo in adyacencia.Keys)
            {
                distancias[nodo] = int.MaxValue;
                previos[nodo] = null;
                noVisitados.Add(nodo);
            }

            if (!distancias.ContainsKey(inicio) || !distancias.ContainsKey(fin))
                return (new List<string>(), -1);

            distancias[inicio] = 0;

            while (noVisitados.Count > 0)
            {
                string actual = null;
                foreach (var nodo in noVisitados)
                {
                    if (actual == null || distancias[nodo] < distancias[actual])
                        actual = nodo;
                }

                if (actual == fin || distancias[actual] == int.MaxValue)
                    break;

                noVisitados.Remove(actual);

                foreach (var vecino in adyacencia[actual])
                {
                    int nuevaDistancia = distancias[actual] + vecino.LatenciaMs;
                    if (nuevaDistancia < distancias[vecino.Destino])
                    {
                        distancias[vecino.Destino] = nuevaDistancia;
                        previos[vecino.Destino] = actual;
                    }
                }
            }

            var ruta = new List<string>();
            string paso = fin;
            while (paso != null)
            {
                ruta.Insert(0, paso);
                paso = previos[paso];
            }

            return distancias[fin] == int.MaxValue ? (new List<string>(), -1) : (ruta, distancias[fin]);
        }
    }
}