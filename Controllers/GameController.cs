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
    [Route("api/games")]
    public class GameController : ControllerBase
    {
        private readonly IGameRepository _gamesRepository;
        private readonly IValidator<CreateGameDTO> _postGameValidator;
        private readonly IValidator<UpdateGameDTO> _putGameValidator;

        public GameController(IGameRepository gamesRepository,
            IValidator<CreateGameDTO> postGameValidator, IValidator<UpdateGameDTO> putGameValidator)
        {
            _gamesRepository = gamesRepository;
            _postGameValidator = postGameValidator;
            _putGameValidator = putGameValidator;   
        }

        [HttpGet]
        public IActionResult GetAllGames()
        {
            var games = _gamesRepository.GetAllGames();

            return Ok(games);
        }
        [HttpGet("{id:int}", Name ="GetGame")]
        public IActionResult GetGame(int id)
        {
            var game = _gamesRepository.GetGame(id);

            return Ok(game);
        }       
        [HttpPost]
        public IActionResult CreateGame([FromBody] CreateGameDTO createGameDTO)
        {
            if (createGameDTO is null)
                return BadRequest("CreateGameDTO object is null");

            ValidationResult result = _postGameValidator.Validate(createGameDTO);

            if (!result.IsValid)
            {
                result.AddToModelState(this.ModelState);
                return UnprocessableEntity(ModelState);
            }

            var createdGame = _gamesRepository.CreateGame(createGameDTO);

            return CreatedAtRoute("GetGame", new { id = createdGame.Id }, createdGame);
        }
        [HttpGet("ids/({ids})", Name = "GamesByIds")]
        public IActionResult GetGamesByIds(string ids)
        {
            var idList = ids.Split(',').Select(int.Parse).ToList();

            var games = _gamesRepository.GetByIds(idList);

            return Ok(games);
        }
        [HttpDelete]
        public NoContentResult DeleteGame(int id)
        {
            _gamesRepository.DeleteGame(id);
            return NoContent();
        }
        [HttpPut("{id:int}")]
        public IActionResult UpdateGame(int id, [FromBody] UpdateGameDTO updateGameDTO)
        {
            if (updateGameDTO is null)
                return BadRequest("updateGameDTO object is null");

            ValidationResult result = _putGameValidator.Validate(updateGameDTO);

            if (!result.IsValid)
            {
                result.AddToModelState(this.ModelState);
                return UnprocessableEntity(ModelState);
            }

            _gamesRepository.UpdateGame(id, updateGameDTO);

            return NoContent();
        }
    }
}
