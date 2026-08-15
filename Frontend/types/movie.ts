export type Movie = {
  id: string;
  title: string;
  year: string;
  duration: number;
};

export type MovieWithDetails = {
  title: string;
  year: string;
  duration: number;
  synopsis: string;
  language: string;
  budget: number;
  reviews: Review[];
  actors: Actor[];
};

export type Review = {
  id: string;
  reviewerName: string;
  comment: string;
  rating: number;
};

export type Actor = {
  id: string;
  name: string;
  birthYear: string;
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
