import { type Movie } from "./movie.ts";

export interface MovieCardProps {
  movie: Movie;
  onUpdate: (id: string) => void;
  onDelete: (id: string) => void;
}
