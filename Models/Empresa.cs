namespace Lab2._1_OscarMamaniAyala.Models
{
    public class Empresa
    {
        public int Id { get; set; }
        public string RazonSocial { get; set; } = string.Empty;
        public string NombreComercial { get; set; } = string.Empty;
        public string RUC { get; set; } = string.Empty;
        public string CorreoElectronico { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Ciudad { get; set; } = string.Empty;
        public string Departamento { get; set; } = string.Empty;
        public string CodigoPostal { get; set; } = string.Empty;
        public string SectorEconomico { get; set; } = string.Empty;
        public string TipoEmpresa { get; set; } = string.Empty;
        public DateTime FechaConstitucion { get; set; }
        public decimal CapitalSocial { get; set; }
        public int NumeroEmpleados { get; set; }
        public string RepresentanteLegal { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
        public bool Activa { get; set; } = true;
    }
}

