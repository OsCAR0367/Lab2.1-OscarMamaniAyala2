using Microsoft.AspNetCore.Mvc;
using Lab2._1_OscarMamaniAyala.Models;

namespace Lab2._1_OscarMamaniAyala.Controllers
{
    [ApiController]
    [Route("OscarMamani/[controller]")]
    public class PersonaController : ControllerBase
    {
        // Lista estática para simular una base de datos
        private static List<Persona> _personas = new List<Persona>
        {
            new Persona 
            { 
                Id = 1, 
                Nombre = "Juan Carlos", 
                Apellidos = "García López", 
                DNI = "12345678",
                CorreoElectronico = "juan.garcia@email.com",
                Telefono = "987654321",
                FechaNacimiento = new DateTime(1990, 5, 15),
                Direccion = "Av. Principal 123",
                Ciudad = "Lima",
                Departamento = "Lima",
                CodigoPostal = "15001",
                Genero = "Masculino",
                EstadoCivil = "Soltero",
                FechaRegistro = DateTime.Now.AddMonths(-3),
                Activo = true
            }
        };

        /// <summary>
        /// Obtiene todas las personas
        /// </summary>
        /// <returns>Lista de personas</returns>
        [HttpGet]
        public ActionResult<IEnumerable<Persona>> Get()
        {
            return Ok(_personas.Where(p => p.Activo));
        }

        /// <summary>
        /// Obtiene una persona específica por ID
        /// </summary>
        /// <param name="id">ID de la persona</param>
        /// <returns>Persona encontrada</returns>
        [HttpGet("{id}")]
        public ActionResult<Persona> Get(int id)
        {
            var persona = _personas.FirstOrDefault(p => p.Id == id && p.Activo);
            if (persona == null)
            {
                return NotFound($"Persona con ID {id} no encontrada");
            }
            return Ok(persona);
        }

        /// <summary>
        /// Crea una nueva persona
        /// </summary>
        /// <param name="persona">Datos de la persona a crear</param>
        /// <returns>Persona creada</returns>
        [HttpPost]
        public ActionResult<Persona> Post([FromBody] Persona persona)
        {
            if (persona == null)
            {
                return BadRequest("Los datos de la persona son requeridos");
            }

            // Validar DNI único
            if (_personas.Any(p => p.DNI == persona.DNI && p.Activo))
            {
                return BadRequest("Ya existe una persona con este DNI");
            }

            persona.Id = _personas.Count > 0 ? _personas.Max(p => p.Id) + 1 : 1;
            persona.FechaRegistro = DateTime.Now;
            persona.Activo = true;

            _personas.Add(persona);
            return CreatedAtAction(nameof(Get), new { id = persona.Id }, persona);
        }

        /// <summary>
        /// Actualiza completamente una persona existente
        /// </summary>
        /// <param name="id">ID de la persona</param>
        /// <param name="persona">Nuevos datos de la persona</param>
        /// <returns>Persona actualizada</returns>
        [HttpPut("{id}")]
        public ActionResult<Persona> Put(int id, [FromBody] Persona persona)
        {
            var existingPersona = _personas.FirstOrDefault(p => p.Id == id);
            if (existingPersona == null)
            {
                return NotFound($"Persona con ID {id} no encontrada");
            }

            persona.Id = id;
            persona.FechaRegistro = existingPersona.FechaRegistro;

            var index = _personas.IndexOf(existingPersona);
            _personas[index] = persona;

            return Ok(persona);
        }

        /// <summary>
        /// Actualiza parcialmente una persona
        /// </summary>
        /// <param name="id">ID de la persona</param>
        /// <param name="updates">Campos a actualizar</param>
        /// <returns>Persona actualizada</returns>
        [HttpPatch("{id}")]
        public ActionResult<Persona> Patch(int id, [FromBody] Dictionary<string, object> updates)
        {
            var persona = _personas.FirstOrDefault(p => p.Id == id);
            if (persona == null)
            {
                return NotFound($"Persona con ID {id} no encontrada");
            }

            foreach (var update in updates)
            {
                var property = typeof(Persona).GetProperty(update.Key);
                if (property != null && property.CanWrite)
                {
                    try
                    {
                        var value = Convert.ChangeType(update.Value, property.PropertyType);
                        property.SetValue(persona, value);
                    }
                    catch
                    {
                        return BadRequest($"Valor inválido para el campo {update.Key}");
                    }
                }
            }

            return Ok(persona);
        }

        /// <summary>
        /// Elimina una persona
        /// </summary>
        /// <param name="id">ID de la persona a eliminar</param>
        /// <returns>Confirmación de eliminación</returns>
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var persona = _personas.FirstOrDefault(p => p.Id == id);
            if (persona == null)
            {
                return NotFound($"Persona con ID {id} no encontrada");
            }

            persona.Activo = false; // Eliminación lógica
            return Ok($"Persona con ID {id} eliminada correctamente");
        }
    }
}
