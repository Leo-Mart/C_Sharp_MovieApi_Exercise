export type Movie = {
  id: string;
  title: string;
  year: string;
  duration: number;
};

export type CreateMoviePayload = {
  title: string;
  year: string;
  duration: number;
  genreIds: string[];
  actorIds?: string[];
  movieDetails: {
    synopsis: string;
    language: string;
    budget: number;
  };
};

export type UpdateMoviePayload = {
  title: string;
  year: string;
  duration: number;
};
