using AutoMapper;
using EF_DILesson.Contracts;
using EF_DILesson.Dto;
using EF_DILesson.Interfaces;
using EF_DILesson.Models;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace EF_DILesson.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilmController : ControllerBase
    {
        private readonly IFilmService _filmService;
        private readonly IValidator<CreateMovieRequest> _createValidator;
        private readonly IValidator<UpdateMovieRequest> _updateValidator;
        private readonly IValidator<FilmFilterRequest> _filterValidator;
        private readonly IMapper _mapper;

        public FilmController(
            IFilmService filmService,
            IValidator<CreateMovieRequest> createValidator,
            IValidator<UpdateMovieRequest> updateValidator,
            IValidator<FilmFilterRequest> filterValidator,
            IMapper mapper)
        {
            _filmService = filmService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _filterValidator = filterValidator;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<MovieResponse>>> GetAll()
        {
            var films = await _filmService.GetAllFilmsAsync();
            return Ok(_mapper.Map<List<MovieResponse>>(films));
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<MovieResponse>>> Search([FromQuery] FilmFilterRequest request)
        {
            var res = _filterValidator.Validate(request);
            if (!res.IsValid) return BadRequest(res.Errors);

            var films = await _filmService.SearchFilmsAsync(_mapper.Map<FilmFilterDto>(request));
            return Ok(_mapper.Map<List<MovieResponse>>(films));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MovieResponse>> GetById(int id)
        {
            Film film = await _filmService.GetFilmByIdAsync(id);
            if (film == null) return NotFound("Фільм з id " + id + " не знайдено");
            return Ok(_mapper.Map<MovieResponse>(film));
        }

        [HttpPost]
        public async Task<ActionResult<MovieResponse>> Create(CreateMovieRequest request)
        {
            var res = _createValidator.Validate(request);
            if (!res.IsValid) return BadRequest(res.Errors);

            Film film = _mapper.Map<Film>(request);
            await _filmService.AddFilmAsync(film);
            return CreatedAtAction(nameof(GetById), new { id = film.Id }, _mapper.Map<MovieResponse>(film));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MovieResponse>> Update(int id, UpdateMovieRequest request)
        {
            var res = _updateValidator.Validate(request);
            if (!res.IsValid) return BadRequest(res.Errors);

            Film film = await _filmService.UpdateFilmAsync(id, _mapper.Map<Film>(request));
            if (film == null) return NotFound("Фільм з id " + id + " не знайдено");
            return Ok(_mapper.Map<MovieResponse>(film));
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var status = await _filmService.DeleteFilmAsync(id);
            if (status == DeleteFilmStatus.NotFound) return NotFound("Фільм з id " + id + " не знайдено");
            if (status == DeleteFilmStatus.HasFutureSessions)
                return Conflict(new[] { new { errorMessage = "Не можна видалити фільм: для нього є майбутні сеанси" } });
            return NoContent();
        }
    }
}