namespace CyberSportTeams.Models.Exceptions.NotFound
{
    public sealed class CompositionNotFoundException : NotFoundException
    {
        public CompositionNotFoundException(int id) : base($"Composition whith id: {id} doesn't exist in database") { }
    }
}
