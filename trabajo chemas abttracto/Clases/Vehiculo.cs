using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace trabajo_chemas_abttracto.Clases
{
    internal abstract class Vehiculo
    {
        public string marca { get; set; }
        public string modelo { get; set; }
        public int anio { get; set; }

        public Vehiculo(string marca, string modelo, int anio)
        {
            this.marca = marca;
            this.modelo = modelo;
            this.anio = anio;
        }

        public abstract double calcular_costo_mantenimiento();

        public string mostrar_informacion()
        {
            return $"Marca: {marca}, Modelo: {modelo}, Año: {anio}";
        }
    }
}
