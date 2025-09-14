using Microsoft.AspNetCore.Mvc;
using Practica01.Data.Implementations;
using Practica01.Data.Interfaces;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Practica02.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacturaController : ControllerBase
    {
        private IFacturaRepository fServicio;

        public FacturaController()
        {
            fServicio = new FacturaRepository();
        }
        // GET: api/<FacturaController>
        [HttpGet("Facturas")]
        public IActionResult Get()
        {
            return Ok(fServicio.GetALL());
        }

        // GET api/<FacturaController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<FacturaController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<FacturaController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<FacturaController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
