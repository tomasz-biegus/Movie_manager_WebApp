using Microsoft.AspNetCore.Mvc;
using MovieApp.API.Repositories;
using MovieApp.Shared;

namespace MovieApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieRepository _repo;

        public MoviesController(IMovieRepository repo)
        {
            _repo = repo;
        }

        // GET: api/movies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Movie>>> GetAll()
        {
            return Ok(await _repo.GetAllAsync());
        }

        // GET: api/movies/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Movie>> GetById(int id)
        {
            var movie = await _repo.GetByIdAsync(id);
            if (movie == null) return NotFound();
            return Ok(movie);
        }

        // POST: api/movies
        [HttpPost]
        public async Task<ActionResult<Movie>> Add(Movie movie)
        {
            await _repo.AddAsync(movie);
            await _repo.SaveAsync();
            return CreatedAtAction(nameof(GetById), new { id = movie.Id }, movie);
        }

        // PUT: api/movies/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Movie movie)
        {
            if (id != movie.Id) return BadRequest();
            await _repo.UpdateAsync(movie);
            await _repo.SaveAsync();
            return NoContent();
        }

        // DELETE: api/movies/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _repo.GetByIdAsync(id);
            if (movie == null) return NotFound();
            await _repo.DeleteAsync(id);
            await _repo.SaveAsync();
            return NoContent();
        }
    }
}