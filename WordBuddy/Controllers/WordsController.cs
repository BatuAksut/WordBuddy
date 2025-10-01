using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WordBuddy.Models;
using WordBuddy.Services;

namespace WordBuddy.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WordsController : ControllerBase
    {
        private readonly IWordService _wordService;
        private readonly ILogger<WordsController> _logger;

        public WordsController(IWordService wordService, ILogger<WordsController> logger)
        {
            _wordService = wordService;
            _logger = logger;
        }

        /// <summary>
        /// Get all words
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<Word>>> GetAllWords()
        {
            try
            {
                var words = await _wordService.GetAllWordsAsync();
                return Ok(words);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all words");
                return StatusCode(500, new { message = "An error occurred while fetching words" });
            }
        }

        /// <summary>
        /// Get a specific word by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Word>> GetWord(int id)
        {
            try
            {
                var word = await _wordService.GetWordByIdAsync(id);
                if (word == null)
                {
                    return NotFound(new { message = "Word not found" });
                }
                return Ok(word);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting word {Id}", id);
                return StatusCode(500, new { message = "An error occurred while fetching the word" });
            }
        }

        /// <summary>
        /// Add a new word (AI will analyze it)
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Word>> AddWord([FromBody] AddWordRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Word))
                {
                    return BadRequest(new { message = "Word cannot be empty" });
                }

                var word = await _wordService.AddWordAsync(request.Word.Trim());
                return CreatedAtAction(nameof(GetWord), new { id = word.Id }, word);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding word: {Word}", request.Word);
                return StatusCode(500, new { message = "An error occurred while adding the word", error = ex.Message });
            }
        }

        /// <summary>
        /// Delete a word
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteWord(int id)
        {
            try
            {
                var result = await _wordService.DeleteWordAsync(id);
                if (!result)
                {
                    return NotFound(new { message = "Word not found" });
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting word {Id}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the word" });
            }
        }
    }
}
