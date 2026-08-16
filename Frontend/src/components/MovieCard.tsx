import { Link } from "react-router";
import type { MovieCardProps } from "../../types/props.ts";

const MovieCard = ({ movie, onUpdate, onDelete }: MovieCardProps) => {
  return (
    <li className="flex justify-between bg-nord3 p-2 rounded-lg shadow-xl  text-nord-fg-text-primary">
      <Link to={`/movies/${movie.id}`}>
        <div>
          <h4 className="text-xl font-bold">{movie.title}</h4>
          <p>Release year: {movie.year}</p>
          <p>Runtime: {movie.duration} minutes</p>
        </div>
      </Link>
      <div className="flex flex-col gap-1">
        <button
          type="button"
          onClick={() => onDelete(movie.id)}
          className="text-nord-bg-dark h-1/2 my-auto bg-nord11 hover:cursor-pointer hover:bg-nord12 p-2 rounded-lg"
        >
          Remove
        </button>
        <button
          type="button"
          onClick={() => onUpdate(movie.id)}
          className="text-nord-bg-dark h-1/2 my-auto bg-nord10 hover:cursor-pointer hover:bg-nord9 p-2 rounded-lg"
        >
          Edit
        </button>
      </div>
    </li>
  );
};

export default MovieCard;
