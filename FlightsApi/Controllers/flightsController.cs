using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FlightsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class flightsController : ControllerBase
    {
        private static List<Flight> flights = new List<Flight>();
        // GET: api/<flightsController>
        [HttpGet]
        public IEnumerable<Flight> Get([FromQuery] int airPlainId, [FromQuery] string[] source, [FromQuery] string orderBy, [FromQuery] string dir)
        {

            return flights;
        }


        [HttpGet]
        // GET api/<flightsController>/5
        [HttpGet("{id}")]
        public ActionResult<Flight> Get(int id)
        {
            foreach (var item in flights)
            {
                if (item.Id == id)
                    return Ok(item);
            }
            return NoContent();
        }

        // POST api/<flightsController>
        [HttpPost]
        public ActionResult<Flight> Post([FromBody] Flight newFlight)
        {
            int id = flights.Count + 1;
            newFlight.Id = id;
            flights.Add(newFlight);
            return CreatedAtAction(nameof(Get), new { id }, newFlight);
        }

        [HttpPost("Login")]
        public ActionResult<Flight> Login([FromBody] Flight newFlight)
        {
            int id = flights.Count + 1;
            newFlight.Id = id;
            flights.Add(newFlight);
            return CreatedAtAction(nameof(Get), new { id }, newFlight);
        }


        // PUT api/<flightsController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Flight value)
        {

        }

        // DELETE api/<flightsController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return Ok();
        }
    }
}
