using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using S15_Aquino.Dtos.Persons;

namespace S15_Aquino.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PersonController : ControllerBase
    {
        // 1️⃣ Endpoint protegido, pero sin rol específico
        [Authorize]
        [HttpGet("get2")]
        public IEnumerable<PersonResponse> Get2()
        {
            var personas = new List<PersonResponse>();

            for (int i = 1; i <= 100; i++)
            {
                personas.Add(new PersonResponse
                {
                    FirstName = "Persona" + i,
                    LastName = "Apellido" + i
                });
            }

            return personas;
        }

        // 2️⃣ Endpoint protegido SOLO para rol Administrador
        [Authorize(Roles = "Administrador")]
        [HttpGet("getAdmin")]
        public IEnumerable<PersonResponse> GetAdmin()
        {
            var personas = new List<PersonResponse>();

            for (int i = 1; i <= 100; i++)
            {
                personas.Add(new PersonResponse
                {
                    FirstName = "Persona" + i,
                    LastName = "Apellido" + i
                });
            }

            return personas;
        }

        // 3️⃣ Endpoint protegido con rol incorrecto (Vendedor)
        //    → Siempre dará 403 Forbidden porque el token tiene Rol = "Administrador"
        [Authorize(Roles = "Vendedor")]
        [HttpGet("getVendedor")]
        public IEnumerable<PersonResponse> GetVendedor()
        {
            var personas = new List<PersonResponse>();

            for (int i = 1; i <= 100; i++)
            {
                personas.Add(new PersonResponse
                {
                    FirstName = "Persona" + i,
                    LastName = "Apellido" + i
                });
            }

            return personas;
        }
    }
}
