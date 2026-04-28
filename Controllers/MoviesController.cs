using Aurel_Adestira_Salsabila_modu9_103082400041;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Aurel_Adestira_Salsabila_modu9_103082400041.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    { // Static list untuk menyimpan data Movie (tanpa database)
        private static List<Movie> _movies = new List<Movie>
        {
            new Movie
            {
                Title = "The Shawshank Redemption",
                Director = "Frank Darabont",
                Stars = new List<string> { "Tim Robbins", "Morgan Freeman", "Bob Gunton", "William Sadler" },
                Description = "Two imprisoned men bond over a number of years, finding solace and eventual redemption through acts of common decency."
            },
            new Movie
            {
                Title = "The Godfather",
                Director = "Francis Ford Coppola",
                Stars = new List<string> { "Marlon Brando", "Al Pacino", "James Caan", "Diane Keaton" },
                Description = "The aging patriarch of an organized crime dynasty in postwar New York City transfers control of his clandestine empire to his reluctant youngest son."
            },
            new Movie
            {
                Title = "The Dark Knight",
                Director = "Christopher Nolan",
                Stars = new List<string> { "Christian Bale", "Heath Ledger", "Aaron Eckhart", "Michael Caine" },
                Description = "When the menace known as the Joker wreaks havoc and chaos on the people of Gotham, Batman must accept one of the greatest psychological and physical tests of his ability to fight injustice."
            }
        };

        // GET /api/Movies
        // Mengembalikan semua objek Movie dalam list
        [HttpGet]
        public ActionResult<List<Movie>> GetAll()
        {
            return Ok(_movies);
        }

        // GET /api/Movies/{id}
        // Mengembalikan Movie berdasarkan index id
        [HttpGet("{id}")]
        public ActionResult<Movie> GetById(int id)
        {
            if (id < 0 || id >= _movies.Count)
            {
                return NotFound($"Movie dengan index {id} tidak ditemukan.");
            }
            return Ok(_movies[id]);
        }

        // POST /api/Movies
        // Menambahkan Movie baru ke dalam list
        [HttpPost]
        public ActionResult<Movie> Add([FromBody] Movie movie)
        {
            _movies.Add(movie);
            return Ok(movie);
        }

        // DELETE /api/Movies/{id}
        // Menghapus Movie berdasarkan index id
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            if (id < 0 || id >= _movies.Count)
            {
                return NotFound($"Movie dengan index {id} tidak ditemukan.");
            }
            _movies.RemoveAt(id);
            return Ok($"Movie dengan index {id} berhasil dihapus.");
        }
    }
}
