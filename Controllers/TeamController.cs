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
    [Route("api/teams")]
    public class TeamController : ControllerBase
    {
        private readonly ITeamRepository _TeamsRepository;
        private readonly IValidator<CreateTeamDTO> _postTeamValidator;
        private readonly IValidator<UpdateTeamDTO> _putTeamValidator;

        public TeamController(ITeamRepository TeamsRepository, 
            IValidator<CreateTeamDTO> postTeamValidator, IValidator<UpdateTeamDTO> putTeamValidator)
        {
            _TeamsRepository = TeamsRepository;
            _postTeamValidator = postTeamValidator;
            _putTeamValidator = putTeamValidator;
        }

        [HttpGet]
        public IActionResult GetAllTeams()
        {
            var Teams = _TeamsRepository.GetAllTeams();

            return Ok(Teams);
        }
        [HttpGet("{id:int}", Name = "GetTeam")]
        public IActionResult GetTeam(int id)
        {
            var Team = _TeamsRepository.GetTeam(id);

            return Ok(Team);
        }
        [HttpPost]
        public IActionResult CreateTeam([FromBody] CreateTeamDTO createTeamDTO)
        {
            if (createTeamDTO is null)
                return BadRequest("CreateTeamDTO object is null");

            ValidationResult result = _postTeamValidator.Validate(createTeamDTO);

            if (!result.IsValid)
            {
                result.AddToModelState(this.ModelState);
                return UnprocessableEntity(ModelState);
            }

            var createdTeam = _TeamsRepository.CreateTeam(createTeamDTO);

            return CreatedAtRoute("GetTeam", new { id = createdTeam.Id }, createdTeam);
        }
        [HttpDelete]
        public NoContentResult DeleteTeam(int id)
        {
            _TeamsRepository.DeleteTeam(id);
            return NoContent();
        }
        [HttpPut("{id:int}")]
        public IActionResult UpdateTeam(int id, [FromBody] UpdateTeamDTO updateTeamDTO)
        {
            if (updateTeamDTO is null)
                return BadRequest("TeamDTO object is null");

            ValidationResult result = _putTeamValidator.Validate(updateTeamDTO);

            if (!result.IsValid)
            {
                result.AddToModelState(this.ModelState);
                return UnprocessableEntity(ModelState);
            }

            _TeamsRepository.UpdateTeam(id, updateTeamDTO);

            return NoContent();
        }
    }
}
