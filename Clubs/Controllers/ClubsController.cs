using AutoMapper;
using Clubs.DTOs;
using Clubs.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clubs.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClubsController : ControllerBase
    {
        private readonly IGameClubService _gameClubService;
        private readonly IClubEventService _clubEventService;

        public ClubsController(IGameClubService gameClubService, IClubEventService clubEventService)
        {
            _gameClubService = gameClubService;
            _clubEventService = clubEventService;
        }

        // POST /api/clubs
        [HttpPost]
        public async Task<ActionResult<GameClubDto>> CreateClub(CreateGameClubDto createClubDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var gameClubDto = await _gameClubService.CreateClubAsync(createClubDto);
                return StatusCode(201, gameClubDto);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // GET /api/clubs
        [HttpGet]
        public async Task<ActionResult<PagedResultDto<GameClubDto>>> GetClubs(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null)
        {
            var pagination = new PaginationDto { PageNumber = pageNumber, PageSize = pageSize };
            var result = await _gameClubService.SearchClubsPagedAsync(search, pagination);
            return Ok(result);
        }

        // GET /api/clubs/all
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<GameClubDto>>> GetAllClubs()
        {
            var clubDtos = await _gameClubService.GetAllClubsAsync();
            return Ok(clubDtos);
        }

        // POST /api/clubs/{id}/events
        [HttpPost("{id}/events")]
        public async Task<ActionResult<ClubEventDto>> CreateEvent(int id, CreateClubEventDto createEventDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var eventDto = await _clubEventService.CreateEventAsync(id, createEventDto);
                return StatusCode(201, eventDto);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET /api/clubs/{id}/events
        [HttpGet("{id}/events")]
        public async Task<ActionResult<PagedResultDto<ClubEventDto>>> GetClubEvents(
            int id,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            // First check if club exists
            var club = await _gameClubService.GetClubByIdAsync(id);
            if (club == null)
            {
                return NotFound(new { message = "Club not found." });
            }

            var pagination = new PaginationDto { PageNumber = pageNumber, PageSize = pageSize };
            var result = await _clubEventService.GetEventsByClubIdPagedAsync(id, pagination);
            
            return Ok(result);
        }
    }
}