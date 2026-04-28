using Microsoft.AspNetCore.Mvc;
using modul9_103082400037.Models;

namespace modul9_103082400037.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private static List<Movie> movies = new List<Movie>
        {
            new Movie {
                Title = "The Shawshank Redemption",
                Director = "Frank Darabont",
                Stars = new List<string> { "Tim Robbins", "Morgan Freeman" },
                Description = "Two imprisoned men bond over years."
            },
            new Movie {
                Title = "The Godfather",
                Director = "Francis Ford Coppola",
                Stars = new List<string> { "Al Pacino", "Marlon Brando" },
                Description = "Mafia family story."
            },
            new Movie {
                Title = "The Dark Knight",
                Director = "Christopher Nolan",
                Stars = new List<string> { "Christian Bale", "Heath Ledger" },
                Description = "Batman faces Joker."
            }
        };

        // GET all
        [HttpGet]
        public List<Movie> Get()
        {
            return movies;
        }

        // GET by id
        [HttpGet("{id}")]
        public Movie Get(int id)
        {
            return movies[id];
        }

        // POST
        [HttpPost]
        public void Post([FromBody] Movie movie)
        {
            movies.Add(movie);
        }

        // DELETE
        
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (id < 0 || id >= movies.Count)
            {
                return BadRequest("Index tidak valid");
            }

            movies.RemoveAt(id);
            return Ok("Data berhasil dihapus");
        }
    }
}