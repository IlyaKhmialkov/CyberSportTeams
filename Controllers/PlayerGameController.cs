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
    [Route("api/player-games")]
    public class PlayerGameController : ControllerBase
    {
        private readonly IPlayerGameRepository _playerGamesRepository;
        private readonly IValidator<CreatePlayerGameDTO> _postPlayerGameValidator;

        public PlayerGameController(IPlayerGameRepository playerGamesRepository, IValidator<CreatePlayerGameDTO> postPlayerGameValidator)
        {
            _playerGamesRepository = playerGamesRepository;
            _postPlayerGameValidator = postPlayerGameValidator;
        }

        [HttpGet]
        public IActionResult GetAllPlayerGames()
        {
            var PlayerGames = _playerGamesRepository.GetAllPlayerGames();

            return Ok(PlayerGames);
        }
        [HttpPost]
        public IActionResult CreatePlayerGame(int playerId, int gameId, [FromBody] CreatePlayerGameDTO createPlayerGameDTO)
        {
            if (createPlayerGameDTO is null)
                return BadRequest("CreatePlayerGameDTO object is null");

            ValidationResult result = _postPlayerGameValidator.Validate(createPlayerGameDTO);

            if (!result.IsValid)
            {
                result.AddToModelState(this.ModelState);
                return UnprocessableEntity(ModelState);
            }

            var createdPlayerGame = _playerGamesRepository.CreatePlayerGame(playerId, gameId, createPlayerGameDTO);

            return Created();
        }
        [HttpDelete]
        public NoContentResult DeletePlayerGame(int playerId, int gameId)
        {
            _playerGamesRepository.DeletePlayerGame(playerId, gameId);
            return NoContent();
        }
    }
}
