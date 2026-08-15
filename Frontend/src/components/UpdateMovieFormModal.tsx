import { useState } from "react";
import type { Movie } from "../../types/movie";

interface MovieFormModalProps {
  movie: Movie;
  onClose: () => void;
  handleSubmit: (e: React.SubmitEvent<HTMLFormElement>) => void;
}

const MovieFormModal = ({
  movie,
  onClose,
  handleSubmit,
}: MovieFormModalProps) => {
  const [title, setTitle] = useState<string>(movie.title);
  const [year, setYear] = useState<string>(movie.year);
  const [duration, setDuration] = useState<string>(String(movie.duration));

  return (
    <div className="dark:bg-nord1 text-nord-fg-text-primary flex flex-col justify-center items-center shadow-2xl border-2 border-nord10 size-100 absolute top-1/2  left-1/2 -translate-y-1/2 -translate-x-1/2">
      <h3>Update Movie</h3>
      <form onSubmit={(e) => handleSubmit(e)} className="flex flex-col gap-2">
        <label
          htmlFor="title"
          className="block overflow-hidden shadow-sm bg-nord3 rounded-lg p-2"
        >
          <span className="text-xs font-medium">Title</span>
          <input
            type="text"
            name="title"
            value={title}
            onChange={(e) => setTitle(e.target.value)}
            placeholder="Enter movie title"
            id="title"
            className="mt-1 w-full border-none bg-transparent p-0 focus:border-transparent focus:outline-none focus:ring-0 "
          />
        </label>
        <label
          htmlFor="year"
          className="block overflow-hidden shadow-sm bg-nord3 rounded-lg p-2"
        >
          <span className="text-xs font-medium">Year</span>
          <input
            type="text"
            name="year"
            value={year}
            onChange={(e) => setYear(e.target.value)}
            placeholder="Enter movie release year"
            id="year"
            className="mt-1 w-full border-none bg-transparent p-0 focus:border-transparent focus:outline-none focus:ring-0 "
          />
        </label>
        <label
          htmlFor="duration"
          className="block overflow-hidden shadow-sm bg-nord3 rounded-lg p-2"
        >
          <span className="text-xs font-medium">Duration</span>
          <input
            type="text"
            name="duration"
            value={duration}
            onChange={(e) => setDuration(e.target.value)}
            placeholder="Enter movie duration in minutes"
            id="duration"
            className="mt-1 w-full border-none bg-transparent p-0 focus:border-transparent focus:outline-none focus:ring-0 "
          />
        </label>
        <div className="flex justify-around gap-2">
          <button
            type="submit"
            className="bg-nord14 grow hover:cursor-pointer hover:bg-nord15 p-2 rounded-lg"
          >
            Update movie
          </button>
          <button
            onClick={onClose}
            className="bg-nord11 grow hover:cursor-pointer hover:bg-nord15 p-2 rounded-lg"
          >
            close
          </button>
        </div>
      </form>
    </div>
  );
};

export default MovieFormModal;
