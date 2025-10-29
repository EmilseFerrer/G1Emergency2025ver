
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G1Emergency2025.Shared.DTO
{
    public class PacienteDetalleDTO
    {
        public string? ObraSocial { get; set; }
        public string? NombrePersona { get; set; }
        public int PersonaId { get; set; }
        public int Id { get; set; }
        public string? Observacion { get; set; }
        public int EstadoRegistro { get; set; }
    }
}
