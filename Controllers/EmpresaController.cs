using Microsoft.AspNetCore.Mvc;
using Lab2._1_OscarMamaniAyala.Models;

namespace Lab2._1_OscarMamaniAyala.Controllers
{
    [ApiController]
    [Route("OscarMamani/[controller]")]
    public class EmpresaController : ControllerBase
    {
        // Lista estática para simular una base de datos
        private static List<Empresa> _empresas = new List<Empresa>
        {
            new Empresa 
            { 
                Id = 1, 
                RazonSocial = "Tecnología Avanzada S.A.C.", 
                NombreComercial = "TechAdvanced", 
                RUC = "20123456789",
                CorreoElectronico = "info@techadvanced.com",
                Telefono = "014567890",
                Direccion = "Av. Tecnológica 456",
                Ciudad = "Lima",
                Departamento = "Lima",
                CodigoPostal = "15002",
                SectorEconomico = "Tecnología",
                TipoEmpresa = "Sociedad Anónima Cerrada",
                FechaConstitucion = new DateTime(2020, 1, 15),
                CapitalSocial = 100000,
                NumeroEmpleados = 25,
                RepresentanteLegal = "María González Pérez",
                FechaRegistro = DateTime.Now.AddMonths(-12),
                Activa = true
            }
        };

        /// <summary>
        /// Obtiene todas las empresas
        /// </summary>
        /// <returns>Lista de empresas</returns>
        [HttpGet]
        public ActionResult<IEnumerable<Empresa>> Get()
        {
            return Ok(_empresas.Where(e => e.Activa));
        }

        /// <summary>
        /// Obtiene una empresa específica por ID
        /// </summary>
        /// <param name="id">ID de la empresa</param>
        /// <returns>Empresa encontrada</returns>
        [HttpGet("{id}")]
        public ActionResult<Empresa> Get(int id)
        {
            var empresa = _empresas.FirstOrDefault(e => e.Id == id && e.Activa);
            if (empresa == null)
            {
                return NotFound($"Empresa con ID {id} no encontrada");
            }
            return Ok(empresa);
        }

        /// <summary>
        /// Crea una nueva empresa
        /// </summary>
        /// <param name="empresa">Datos de la empresa a crear</param>
        /// <returns>Empresa creada</returns>
        [HttpPost]
        public ActionResult<Empresa> Post([FromBody] Empresa empresa)
        {
            if (empresa == null)
            {
                return BadRequest("Los datos de la empresa son requeridos");
            }

            // Validar RUC único
            if (_empresas.Any(e => e.RUC == empresa.RUC && e.Activa))
            {
                return BadRequest("Ya existe una empresa con este RUC");
            }

            empresa.Id = _empresas.Count > 0 ? _empresas.Max(e => e.Id) + 1 : 1;
            empresa.FechaRegistro = DateTime.Now;
            empresa.Activa = true;

            _empresas.Add(empresa);
            return CreatedAtAction(nameof(Get), new { id = empresa.Id }, empresa);
        }

        /// <summary>
        /// Actualiza completamente una empresa existente
        /// </summary>
        /// <param name="id">ID de la empresa</param>
        /// <param name="empresa">Nuevos datos de la empresa</param>
        /// <returns>Empresa actualizada</returns>
        [HttpPut("{id}")]
        public ActionResult<Empresa> Put(int id, [FromBody] Empresa empresa)
        {
            var existingEmpresa = _empresas.FirstOrDefault(e => e.Id == id);
            if (existingEmpresa == null)
            {
                return NotFound($"Empresa con ID {id} no encontrada");
            }

            empresa.Id = id;
            empresa.FechaRegistro = existingEmpresa.FechaRegistro;

            var index = _empresas.IndexOf(existingEmpresa);
            _empresas[index] = empresa;

            return Ok(empresa);
        }

        /// <summary>
        /// Actualiza parcialmente una empresa
        /// </summary>
        /// <param name="id">ID de la empresa</param>
        /// <param name="updates">Campos a actualizar</param>
        /// <returns>Empresa actualizada</returns>
        [HttpPatch("{id}")]
        public ActionResult<Empresa> Patch(int id, [FromBody] Dictionary<string, object> updates)
        {
            var empresa = _empresas.FirstOrDefault(e => e.Id == id);
            if (empresa == null)
            {
                return NotFound($"Empresa con ID {id} no encontrada");
            }

            foreach (var update in updates)
            {
                var property = typeof(Empresa).GetProperty(update.Key);
                if (property != null && property.CanWrite)
                {
                    try
                    {
                        object value;
                        if (property.PropertyType == typeof(DateTime) || property.PropertyType == typeof(DateTime?))
                        {
                            value = DateTime.Parse(update.Value.ToString());
                        }
                        else if (property.PropertyType == typeof(decimal) || property.PropertyType == typeof(decimal?))
                        {
                            value = Convert.ToDecimal(update.Value);
                        }
                        else
                        {
                            value = Convert.ChangeType(update.Value, property.PropertyType);
                        }
                        property.SetValue(empresa, value);
                    }
                    catch
                    {
                        return BadRequest($"Valor inválido para el campo {update.Key}");
                    }
                }
            }

            return Ok(empresa);
        }

        /// <summary>
        /// Elimina una empresa
        /// </summary>
        /// <param name="id">ID de la empresa a eliminar</param>
        /// <returns>Confirmación de eliminación</returns>
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var empresa = _empresas.FirstOrDefault(e => e.Id == id);
            if (empresa == null)
            {
                return NotFound($"Empresa con ID {id} no encontrada");
            }

            empresa.Activa = false; // Eliminación lógica
            return Ok($"Empresa con ID {id} eliminada correctamente");
        }
    }
}
