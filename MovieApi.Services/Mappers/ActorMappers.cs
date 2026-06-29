
using MovieApi.Core.DTOs;
using MovieApi.Core.Models;

namespace MovieApi.Data.Mappers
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