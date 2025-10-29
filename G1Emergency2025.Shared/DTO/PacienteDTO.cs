using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G1Emergency2025.Shared.DTO
{
    public class PacienteDTO 
    {
        public int Id { get; set; }            // Id del paciente
        public string ObraSocial { get; set; } = string.Empty;

        // Datos de la Persona asociada:
        public string Nombre { get; set; } = string.Empty;
        public string DNI { get; set; } = string.Empty;
        public string Dirección { get; set; } = string.Empty;
        public string Sexo { get; set; } = string.Empty;
        public string Edad { get; set; } = string.Empty;

        // Opcional: Teléfono si lo tenés en Persona (no lo vi en PersonaDTO, así que lo dejamos vacío por ahora)
        public string Telefono { get; set; } = string.Empty;

    }
}
