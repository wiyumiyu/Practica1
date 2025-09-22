namespace Practica1.Models
{
    public class Persona
    {
        public int PersonId { get; set; }
        public required string Name { get; set; }
        public required string PhoneNumber { get; set; }
        public required string Email { get; set; }
        public DateTime FechaInicioLaboral { get; set; }
        public decimal SalarioMensual { get; set; }
    }
}
