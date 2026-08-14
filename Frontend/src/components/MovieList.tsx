import { useState } from "react";

type Movie = {
  id: string;
  title: string;
  year: string;
  duration: number;
};

const initalMovies: Movie[] = [
  {
    id: "945f58ff-c0b3-4bbd-934a-b172d17196ab",
    title: "The Matrix",
    year: "1999",
    duration: 120,
  },
  {
    id: "a23368a5-d53a-4a64-bc35-7cc793ba71f5",
    title: "The Matrix 2",
    year: "2000",
    duration: 120,
  },
  {
    id: "ec508036-9deb-47ea-b600-5669f5df7b74",
    title: "The Matrix 3",
    year: "2001",
    duration: 120,
  },

  {
    id: "7927e0ce-4733-4710-b117-57cef0a3fc24",
    title: "Lord of the Rings",
    year: "1999",
    duration: 170,
  },
];

const MovieList = () => {
  const [movies, setMovies] = useState<Movie[]>(initalMovies);
  const movieList = movies.map((movie) => (
    <li
      className="flex justify-between bg-nord3 p-2 rounded-lg shadow-xl  text-nord-fg-text-primary"
      key={movie.id}
    >
      <div>
        <h4 className="text-xl font-bold">{movie.title}</h4>
        <p>Release year: {movie.year}</p>
        <p>Runtime: {movie.duration} minutes</p>
      </div>
      <div className="flex flex-col gap-1">
        <button
          type="button"
          className="h-1/2 my-auto bg-nord11 hover:cursor-pointer hover:bg-nord12 p-2 rounded-lg"
        >
          Remove
        </button>
        <button
          type="button"
          className="h-1/2 my-auto bg-nord10 hover:cursor-pointer hover:bg-nord9 p-2 rounded-lg"
        >
          Edit
        </button>
      </div>
    </li>
  ));
  return (
    <>
      <h3>A list of movies: </h3>
      <ul className="flex flex-col gap-3">{movieList}</ul>
    </>
  );
};

export default MovieList;
