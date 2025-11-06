using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace trabajo_chemas_abttracto.Clases
{
    internal class Camion: Vehiculo
    {
        int costo_base = 2000;
        public double km_recorridos { get; set; }
        public double peso_carga { get; set; }

        public Camion(string marca, string modelo, int anio) : base(marca, modelo, anio) { }

        public override double calcular_costo_mantenimiento()
        {
            return costo_base + (0.1 * km_recorridos) + (peso_carga * 0.02);
        }
    }
}
