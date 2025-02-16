namespace CyberSportTeams.Models.Exceptions.BadRequest
{
    public class IdMismatchBadRequestException : BadRequestException
    {
        public IdMismatchBadRequestException() : base($"Bad request: some id's doesn't exists in database") { }
    }
}
