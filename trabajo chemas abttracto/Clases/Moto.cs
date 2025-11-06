using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace trabajo_chemas_abttracto.Clases
{
    internal class Moto: Vehiculo
    {
        int costo_base = 700;
        public double km_recorridos { get; set; }

        public Moto(string marca, string modelo, int anio) : base(marca, modelo, anio) { }

        public override double calcular_costo_mantenimiento()
        {
            return costo_base + (0.03 * km_recorridos);
        }
    }
}
