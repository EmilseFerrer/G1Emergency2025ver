using G1Emergency2025.BD.Datos;
using G1Emergency2025.BD.Datos.Entity;
using G1Emergency2025.Shared.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace G1Emergency2025.Repositorio.Repositorios

{
    public class PacienteRepositorio : Repositorio<Paciente>, IPacienteRepositorio
    {
        private readonly AppDbContext context;

        public PacienteRepositorio(AppDbContext context) : base(context)
        {
            this.context = context;
        }
        public async Task<Paciente?> SelectByObraSocial(string cod)
        {
            return await context.Set<Paciente>().FirstOrDefaultAsync(x => x.ObraSocial == cod);
        }

        

    public new async Task<PacienteDTO?> SelectById(int id)
    {
        return await context.Pacientes
            .Where(p => p.Id == id)
            .Select(p => new PacienteDTO
            {
                Id = p.Id,
                ObraSocial = p.ObraSocial,

                // Campos que viven en Persona relacionada
                Nombre = p.Persona != null ? p.Persona.Nombre : "",
                DNI = p.Persona != null ? p.Persona.DNI : "",
                Dirección = p.Persona != null ? p.Persona.Dirección : "",
                Sexo = p.Persona != null ? p.Persona.Sexo : "",
                Edad = p.Persona != null ? p.Persona.Edad : "",

                
            })
            .FirstOrDefaultAsync();
    }

         public async Task<List<PacienteResumenDTO>> SelectListaPaciente()
          {
            var lista = await context.Pacientes
                .Include(p => p.Persona)
                                    .Select(p => new PacienteResumenDTO
                                    {
                                        Id = p.Id,
                                        NombreCompleto = p.Persona != null ? p.Persona.Nombre : "(Sin nombre)",
                                        ObraSocial = p.ObraSocial
                                    })
                                    .ToListAsync();
            return lista;
         }
        public async Task AsociarEvento(int pacienteId, int eventoId)
        {
            var rel = new PacienteEvento
            {
                PacienteId = pacienteId,
                EventoId = eventoId
            };

            context.PacienteEventos.Add(rel);
            await context.SaveChangesAsync();
        }
        public async Task<int> CrearPacienteConPersona(Persona persona, Paciente paciente)
        {
            using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                await context.Persona.AddAsync(persona);
                await context.SaveChangesAsync();

                paciente.PersonaId = persona.Id;
                await context.Pacientes.AddAsync(paciente);
                await context.SaveChangesAsync();

                await transaction.CommitAsync();
                return paciente.Id;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        Task<List<PacienteResumenDTO>> IPacienteRepositorio.SelectListaPaciente()
        {
            throw new NotImplementedException();
        }
    }
}
