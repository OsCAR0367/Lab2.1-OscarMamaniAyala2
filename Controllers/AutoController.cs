using Microsoft.AspNetCore.Mvc;
using Lab2._1_OscarMamaniAyala.Models;

namespace Lab2._1_OscarMamaniAyala.Controllers
{
    [ApiController]
    [Route("OscarMamani/[controller]")]
    public class AutoController : ControllerBase
    {
        // Lista estática para simular una base de datos
        private static List<Auto> _autos = new List<Auto>
        {
            new Auto 
            { 
                Id = 1, 
                Marca = "Toyota", 
                Modelo = "Corolla", 
                Año = 2022, 
                Placa = "ABC-123",
                Color = "Blanco",
                SedeTransito = "Lima",
                Precio = 25000,
                TipoCombustible = "Gasolina",
                Kilometraje = 15000,
                NumeroChasis = "CH123456789",
                NumeroMotor = "MT987654321",
                FechaRegistro = DateTime.Now.AddMonths(-6),
                Activo = true
            }
        };

        /// <summary>
        /// Obtiene todos los autos
        /// </summary>
        /// <returns>Lista de autos</returns>
        [HttpGet]
        public ActionResult<IEnumerable<Auto>> Get()
        {
            return Ok(_autos.Where(a => a.Activo));
        }

        /// <summary>
        /// Obtiene un auto específico por ID
        /// </summary>
        /// <param name="id">ID del auto</param>
        /// <returns>Auto encontrado</returns>
        [HttpGet("{id}")]
        public ActionResult<Auto> Get(int id)
        {
            var auto = _autos.FirstOrDefault(a => a.Id == id && a.Activo);
            if (auto == null)
            {
                return NotFound($"Auto con ID {id} no encontrado");
            }
            return Ok(auto);
        }

        /// <summary>
        /// Crea un nuevo auto
        /// </summary>
        /// <param name="auto">Datos del auto a crear</param>
        /// <returns>Auto creado</returns>
        [HttpPost]
        public ActionResult<Auto> Post([FromBody] Auto auto)
        {
            if (auto == null)
            {
                return BadRequest("Los datos del auto son requeridos");
            }

            auto.Id = _autos.Count > 0 ? _autos.Max(a => a.Id) + 1 : 1;
            auto.FechaRegistro = DateTime.Now;
            auto.Activo = true;

            _autos.Add(auto);
            return CreatedAtAction(nameof(Get), new { id = auto.Id }, auto);
        }

        /// <summary>
        /// Actualiza completamente un auto existente
        /// </summary>
        /// <param name="id">ID del auto</param>
        /// <param name="auto">Nuevos datos del auto</param>
        /// <returns>Auto actualizado</returns>
        [HttpPut("{id}")]
        public ActionResult<Auto> Put(int id, [FromBody] Auto auto)
        {
            var existingAuto = _autos.FirstOrDefault(a => a.Id == id);
            if (existingAuto == null)
            {
                return NotFound($"Auto con ID {id} no encontrado");
            }

            auto.Id = id;
            auto.FechaRegistro = existingAuto.FechaRegistro;

            var index = _autos.IndexOf(existingAuto);
            _autos[index] = auto;

            return Ok(auto);
        }

        /// <summary>
        /// Actualiza parcialmente un auto
        /// </summary>
        /// <param name="id">ID del auto</param>
        /// <param name="updates">Campos a actualizar</param>
        /// <returns>Auto actualizado</returns>
        [HttpPatch("{id}")]
        public ActionResult<Auto> Patch(int id, [FromBody] Dictionary<string, object> updates)
        {
            var auto = _autos.FirstOrDefault(a => a.Id == id);
            if (auto == null)
            {
                return NotFound($"Auto con ID {id} no encontrado");
            }

            foreach (var update in updates)
            {
                var property = typeof(Auto).GetProperty(update.Key);
                if (property != null && property.CanWrite)
                {
                    var value = Convert.ChangeType(update.Value, property.PropertyType);
                    property.SetValue(auto, value);
                }
            }

            return Ok(auto);
        }

        /// <summary>
        /// Elimina un auto
        /// </summary>
        /// <param name="id">ID del auto a eliminar</param>
        /// <returns>Confirmación de eliminación</returns>
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var auto = _autos.FirstOrDefault(a => a.Id == id);
            if (auto == null)
            {
                return NotFound($"Auto con ID {id} no encontrado");
            }

            auto.Activo = false; // Eliminación lógica
            return Ok($"Auto con ID {id} eliminado correctamente");
        }
    }
}
