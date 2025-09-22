namespace Practica1.Models
{
    public class Aguinaldo
    {
        public Persona Empleado { get; set; } = null!;

        public DateTime PeriodoInicio { get; set; }
        public DateTime PeriodoFin { get; set; }
        public DateTime FechaPago { get; set; }


        public decimal SalariosDevengados { get; set; }


        public decimal MontoAguinaldo => SalariosDevengados / 12m;
        /* 
        Es lo mismo que lo de arriba
        public decimal MontoAguinaldo
        {
            get { return SalariosDevengados / 12m; }
        }
        */

    }
}
