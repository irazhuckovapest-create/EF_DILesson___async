using AutoMapper;
using EF_DILesson.Contracts;
using EF_DILesson.Interfaces;
using EF_DILesson.Models;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace EF_DILesson.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieSessionController : ControllerBase
    {
        private readonly IMovieSessionService _service;
        private readonly IValidator<CreateSessionRequest> _createValidator;
        private readonly IValidator<UpdateSessionRequest> _updateValidator;
        private readonly IMapper _mapper;

        public MovieSessionController(IMovieSessionService service,
            IValidator<CreateSessionRequest> createValidator,
            IValidator<UpdateSessionRequest> updateValidator,
            IMapper mapper)
        {
            _service = service;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _mapper = mapper;
        }

        private static object Error(string message) => new[] { new { errorMessage = message } };

        [HttpGet]
        public async Task<ActionResult<List<SessionResponse>>> GetUpcoming(
            int? movieId, DateTimeOffset? from, DateTimeOffset? to, decimal? maxPrice)
        {
            var sessions = await _service.GetUpcomingAsync(movieId, from?.UtcDateTime, to?.UtcDateTime, maxPrice);
            return Ok(_mapper.Map<List<SessionResponse>>(sessions));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SessionResponse>> GetById(int id)
        {
            var session = await _service.GetByIdAsync(id);
            if (session == null) return NotFound(Error("Сеанс не знайдено"));
            return Ok(_mapper.Map<SessionResponse>(session));
        }

        [HttpPost]
        public async Task<ActionResult<SessionResponse>> Create(CreateSessionRequest request)
        {
            var check = _createValidator.Validate(request);
            if (!check.IsValid) return BadRequest(check.Errors);

            var result = await _service.CreateAsync(_mapper.Map<MovieSession>(request));
            if (result.Error != null) return BadRequest(Error(result.Error));

            return CreatedAtAction(nameof(GetById), new { id = result.Session.Id },
                _mapper.Map<SessionResponse>(result.Session));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<SessionResponse>> Update(int id, UpdateSessionRequest request)
        {
            var check = _updateValidator.Validate(request);
            if (!check.IsValid) return BadRequest(check.Errors);

            var result = await _service.UpdateAsync(id, _mapper.Map<MovieSession>(request));
            if (result.NotFound) return NotFound(Error(result.Error));
            if (result.Error != null) return BadRequest(Error(result.Error));

            return Ok(_mapper.Map<SessionResponse>(result.Session));
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            if (!await _service.DeleteAsync(id)) return NotFound(Error("Сеанс не знайдено"));
            return NoContent();
        }
    }
}