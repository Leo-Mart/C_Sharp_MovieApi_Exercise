namespace MovieApi.Core.DomainContracts
{
    public interface IUnitOfWork
    {
        IMovieRepository Movies { get; }
        IReviewRepository Reviews { get; }
        IActorRepository Actors { get; }
        IGenreRepository Genres { get; }
        IUserRepository Users { get; }
        Task CompleteAsync();
    }
}