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
    [Route("api/compositions")]
    public class CompositionController : ControllerBase
    {
        private readonly ICompositionRepository _compositionsRepository;
        private readonly IValidator<CreateCompositionDTO> _postCompositionValidator;
        private readonly IValidator<UpdateCompositionDTO> _putCompositionValidator;

        public CompositionController(ICompositionRepository compositionsRepository,
            IValidator<CreateCompositionDTO> postCompositionValidator, IValidator<UpdateCompositionDTO> putCompositionValidator)
        {
            _compositionsRepository = compositionsRepository;
            _postCompositionValidator = postCompositionValidator;
            _putCompositionValidator = putCompositionValidator; 
        }

        [HttpGet]
        public IActionResult GetAllCompositions()
        {
            var compositions = _compositionsRepository.GetAllCompositions();

            return Ok(compositions);
        }
        [HttpGet("{id:int}", Name = "GetComposition")]
        public IActionResult GetComposition(int id)
        {
            var composition = _compositionsRepository.GetComposition(id);

            return Ok(composition);
        }
        [HttpPost]
        public IActionResult CreateComposition(int teamId, int gameId, [FromBody] CreateCompositionDTO createCompositionDTO)
        {
            if (createCompositionDTO is null)
                return BadRequest("CreateCompositionDTO object is null");

            ValidationResult result = _postCompositionValidator.Validate(createCompositionDTO);

            if (!result.IsValid)
            {
                result.AddToModelState(this.ModelState);
                return UnprocessableEntity(ModelState);
            }

            var createdComposition = _compositionsRepository.CreateComposition(teamId, gameId,createCompositionDTO);

            return CreatedAtRoute("GetComposition", new { id = createdComposition.Id }, createdComposition);
        }
        [HttpDelete]
        public NoContentResult DeleteComposition(int id)
        {
            _compositionsRepository.DeleteComposition(id);
            return NoContent();
        }
        [HttpPut("{id:int}")]
        public IActionResult UpdateComposition(int id, [FromBody] UpdateCompositionDTO updateCompositionDTO)
        {
            if (updateCompositionDTO is null)
                return BadRequest("updateCompositionDTO object is null");

            ValidationResult result = _putCompositionValidator.Validate(updateCompositionDTO);

            if (!result.IsValid)
            {
                result.AddToModelState(this.ModelState);
                return UnprocessableEntity(ModelState);
            }

            _compositionsRepository.UpdateComposition(id, updateCompositionDTO);

            return NoContent();
        }
    }
}
