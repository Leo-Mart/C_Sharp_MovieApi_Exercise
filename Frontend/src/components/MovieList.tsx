import { useEffect, useState, type SubmitEventHandler } from "react";
import { type CreateMoviePayload, type Movie } from "../../types/movie.ts";
import { type Genre } from "../../types/genre.ts";
import MovieCard from "./MovieCard.tsx";
import { createPortal } from "react-dom";
import MovieFormModal from "./MovieFormModal.tsx";

const initalMovies: Movie[] = [
  {
    id: "945f58ff-c0b3-4bbd-934a-b172d17196ab",
    title: "The Matrix",
    year: "1999",
    duration: 120,
  },
];

const MovieList = () => {
  const [movies, setMovies] = useState<Movie[]>(initalMovies);
  const [genres, setGenres] = useState<Genre[]>();
  const [showModal, setShowModal] = useState(false);

  useEffect(() => {
    const fetchMovies = async () => {
      try {
        const resp = await fetch("api/movies?api-version=1.0", {
          method: "GET",
          headers: {
            "content-type": "application/json",
          },
        });

        if (!resp.ok) {
          throw new Error(await resp.text());
        }

        setMovies(await resp.json());
      } catch (error) {
        if (error instanceof Error) {
          console.error(error.message);
        }
      }
    };

    const fetchGenres = async () => {
      try {
        const resp = await fetch("api/genres?api-version=1.0", {
          method: "GET",
          headers: {
            "content-type": "application/json",
          },
        });

        if (!resp.ok) {
          throw new Error(await resp.text());
        }

        setGenres(await resp.json());
      } catch (error) {
        if (error instanceof Error) {
          console.error(error.message);
        }
      }
    };

    fetchMovies();
    fetchGenres();
  }, []);

  const deleteMovie = async (id: string) => {
    console.log(id);
    setMovies(movies.filter((movie) => movie.id !== id));

    try {
      const resp = await fetch(`api/movies/${id}?api-version=1.0`, {
        method: "DELETE",
        headers: {
          "content-type": "application/json",
        },
      });

      if (!resp.ok) {
        throw new Error(await resp.text());
      }
    } catch (error) {
      if (error instanceof Error) {
        console.error(error.message);
      }
    }
  };

  const handleSubmit: SubmitEventHandler<HTMLFormElement> = async (e) => {
    e.preventDefault();

    const formData = new FormData(e.currentTarget);

    const payload: CreateMoviePayload = {
      title: formData.get("title")!.toString(),
      year: formData.get("year")!.toString(),
      duration: +formData.get("duration")!.toString(),
      genreIds: [formData.get("genre")!.toString()],
      movieDetails: {
        synopsis: "a movie",
        language: "english",
        budget: 1,
      },
    };

    try {
      const resp = await fetch("api/movies?api-version=1.0", {
        method: "POST",
        headers: {
          "content-type": "application/json",
        },
        body: JSON.stringify(payload),
      });

      if (!resp.ok) {
        throw new Error(await resp.text());
      }

      const savedMovie: Movie = await resp.json();

      for (const key of formData.keys()) {
        formData.delete(key);
      }

      const movie: Movie = {
        id: savedMovie.id,
        title: payload.title,
        duration: payload.duration,
        year: payload.year,
      };

      setMovies([...movies, movie]);

      setShowModal(false);
    } catch (error) {
      if (error instanceof Error) {
        console.error(error.message);
      }
    }
  };

  const handleUpdateMovie = (id: string) => {
    console.log("update movie");
    const movieToUpdate = movies.filter((movie) => movie.id === id);
    console.log(movieToUpdate);
    console.log(id);
  };
  const movieList = movies.map((movie) => (
    <MovieCard
      onUpdate={() => handleUpdateMovie(movie.id)}
      onDelete={() => deleteMovie(movie.id)}
      movie={movie}
      key={movie.id}
    />
  ));
  return (
    <>
      <div className="flex flex-col">
        <ul className="flex flex-col gap-3">{movieList}</ul>
        <button
          type="button"
          onClick={() => setShowModal(true)}
          className="bg-nord14 my-2 max-w-1/6 mx-auto hover:cursor-pointer hover:bg-nord15 p-2 rounded-lg"
        >
          + Add new Movie
        </button>
      </div>
      {showModal &&
        createPortal(
          <MovieFormModal
            genres={genres!}
            handleSubmit={handleSubmit}
            onClose={() => setShowModal(false)}
          />,
          document.body,
        )}
    </>
  );
};

export default MovieList;
