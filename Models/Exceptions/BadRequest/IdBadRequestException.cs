namespace CyberSportTeams.Models.Exceptions.BadRequest
{
    public class IdBadRequestException : BadRequestException
    {
        public IdBadRequestException() : base($"Bad request: id doesn't provided") { }
    }
}
