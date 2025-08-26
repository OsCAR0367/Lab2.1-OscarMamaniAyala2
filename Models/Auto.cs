namespace Lab2._1_OscarMamaniAyala.Models
{
    public class Auto
    {
        public int Id { get; set; }
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int Año { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string SedeTransito { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public string TipoCombustible { get; set; } = string.Empty;
        public int Kilometraje { get; set; }
        public string NumeroChasis { get; set; } = string.Empty;
        public string NumeroMotor { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; } = true;
    }
}

