using Microsoft.AspNetCore.Mvc;
using modul9_103082400003.Model;
using System.Collections.Generic;

namespace modul9_103082400003.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private static List<Movie> _movies = new List<Movie>
        {
            new Movie("The Shawshank Redemption", "Frank Darabont",
                new List<string> { "Tim Robbins", "Morgan Freeman", "Bob Gunton", "William Sadler" },
                "Two imprisoned men bond over a number of years, finding solace and eventual redemption through acts of common decency."),
            new Movie("The Godfather", "Francis Ford Coppola",
                new List<string> { "Marlon Brando", "Al Pacino", "James Caan", "Diane Keaton" },
                "The aging patriarch of an organized crime dynasty transfers control of his clandestine empire to his reluctant youngest son."),
            new Movie("The Dark Knight", "Christopher Nolan",
                new List<string> { "Christian Bale", "Heath Ledger", "Aaron Eckhart", "Michael Caine" },
                "When the menace known as the Joker wreaks havoc and chaos on the people of Gotham, Batman must accept one of the greatest psychological and physical tests of his ability to fight injustice.")
        };

        // GET /api/Movies 
        [HttpGet]
        public IEnumerable<Movie> Get()
        {
            return _movies;
        }

        // GET /api/Movies/{id} 
        [HttpGet("{id}")]
        public ActionResult<Movie> Get(int id)
        {
            if (id < 0 || id >= _movies.Count) return NotFound();
            return _movies[id];
        }

        // POST /api/Movies 
        [HttpPost]
        public void Post([FromBody] Movie movie)
        {
            _movies.Add(movie);
        }

        // DELETE /api/Movies/{id} 
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            if (id >= 0 && id < _movies.Count)
            {
                _movies.RemoveAt(id);
            }
        }
    }
}