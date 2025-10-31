using System.ComponentModel.DataAnnotations;

namespace FlightsApi.Controllers
{
    public class Flight
    {
        public int Id { get; set; }
        public string FlightNumber { get; set; }

        [StringLength(9, ErrorMessage = "source must be max 8 chars",MinimumLength =2)]
        public string Source { get; set; }

        public string Destination { get; set; }

        public int AirplainId { get; set; }


    }
}