using MovieApi.DTOs;
using MovieApi.Models;

namespace MovieApi.Mappers
{
    public static class ActorMappers
    {
        public static Actor FromCreateDtoToActor(this ActorCreateDto actor)
        {
            return new Actor
            {
                Name = actor.Name,
                BirthYear = actor.BirthYear
            };
        }
    }
}