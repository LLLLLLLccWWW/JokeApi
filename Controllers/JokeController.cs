using JokeApi.Models;
using JokeApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace JokeApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JokeController : ControllerBase
    {
        private readonly JokeService _service;

        public JokeController(JokeService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.GetAll());

        [HttpGet("random")]
        public IActionResult GetRandom() => Ok(_service.GetRandom());

        [HttpPost]
        public IActionResult Add([FromBody] Joke joke)
        {
            if (string.IsNullOrEmpty(joke.Content))
            {
                return BadRequest("Joke content cannot be empty.");
            }

            _service.Add(joke);
            return Ok(joke);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!_service.Delete(id))
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Joke updatedJoke)
        {
            var joke = _service.GetById(id);
            if (joke == null)
            {
                return NotFound();
            }

            joke.Content = updatedJoke.Content;
            _service.Update(joke);
            return Ok(joke);
        }
        [HttpGet("search")]
        public IActionResult Search(string keyword)
        {
            var jokes = _service.Search(keyword);
            return Ok(jokes);
        }
    }
}