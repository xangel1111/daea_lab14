using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        [Authorize]
        [HttpGet("all")]
        public IEnumerable<PersonReponse> Get()
        {
            List<PersonReponse> personas = new List<PersonReponse>();
            for (int i = 1; i <= 100; i++)
            {
                PersonReponse personReponse = new PersonReponse();
                personReponse.FirstName = "Persona" + i.ToString();
                personReponse.LastName = "Apellido" + i.ToString();
                personas.Add(personReponse);
            }
            return personas;
        }

        [Authorize(Roles = "Administrador")]
        [HttpGet("admin")]
        public IEnumerable<PersonReponse> Get2()
        {
            List<PersonReponse> personas = new List<PersonReponse>();
            for (int i = 1; i <= 100; i++)
            {
                PersonReponse personReponse = new PersonReponse();
                personReponse.FirstName = "Persona" + i.ToString();
                personReponse.LastName = "Apellido" + i.ToString();
                personas.Add(personReponse);
            }
            return personas;
        }

        [Authorize(Roles = "Vendedor")]
        [HttpGet("vendedor")]
        public IEnumerable<PersonReponse> Get3()
        {
            List<PersonReponse> personas = new List<PersonReponse>();
            for (int i = 1; i <= 100; i++)
            {
                PersonReponse personReponse = new PersonReponse();
                personReponse.FirstName = "Persona" + i.ToString();
                personReponse.LastName = "Apellido" + i.ToString();
                personas.Add(personReponse);
            }
            return personas;
        }
    }
}
