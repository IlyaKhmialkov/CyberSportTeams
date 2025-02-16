using CyberSportTeams.Contracts;
using CyberSportTeams.DTO.Create;
using CyberSportTeams.DTO.Update;
using CyberSportTeams.Extensions;
using CyberSportTeams.Models;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CyberSportTeams.Controllers
{
    [ApiController]
    [Route("api/players")]
    public class PlayerController : ControllerBase
    {
        private readonly IPlayerRepository _playersRepository;
        private readonly IValidator<CreatePlayerDTO> _postPlayerValidator;
        private readonly IValidator<UpdatePlayerDTO> _putPlayerValidator;

        public PlayerController(IPlayerRepository PlayersRepository,
             IValidator<CreatePlayerDTO> postPlayerValidator, IValidator<UpdatePlayerDTO> putPlayerValidator)
        {
            _playersRepository = PlayersRepository;
            _postPlayerValidator = postPlayerValidator;
            _putPlayerValidator = putPlayerValidator;
    }

        [HttpGet]
        public IActionResult GetAllPlayers()
        {
            var Players = _playersRepository.GetAllPlayers();

            return Ok(Players);
        }
        [HttpGet("{id:int}", Name = "GetPlayer")]
        public IActionResult GetPlayer(int id)
        {
            var Player = _playersRepository.GetPlayer(id);

            return Ok(Player);
        }
        [HttpPost]
        public IActionResult CreatePlayer([FromBody] CreatePlayerDTO createPlayerDTO)
        {
            if (createPlayerDTO is null)
                return BadRequest("CreatePlayerDTO object is null");

            ValidationResult result = _postPlayerValidator.Validate(createPlayerDTO);

            if (!result.IsValid)
            {
                result.AddToModelState(this.ModelState);
                return UnprocessableEntity(ModelState);
            }

            var createdPlayer = _playersRepository.CreatePlayer(createPlayerDTO);

            return CreatedAtRoute("GetPlayer", new { id = createdPlayer.Id }, createdPlayer);
        }
        [HttpDelete]
        public NoContentResult DeletePlayer(int id)
        {
            _playersRepository.DeletePlayer(id);
            return NoContent();
        }
        [HttpPut("{id:int}")]
        public IActionResult UpdatePlayer(int id, [FromBody] UpdatePlayerDTO updatePlayerDTO)
        {
            if (updatePlayerDTO is null)
                return BadRequest("updatePlayerDTO object is null");

            ValidationResult result = _putPlayerValidator.Validate(updatePlayerDTO);

            if (!result.IsValid)
            {
                result.AddToModelState(this.ModelState);
                return UnprocessableEntity(ModelState);
            }

            _playersRepository.UpdatePlayer(id, updatePlayerDTO);

            return NoContent();
        }
    }
}
