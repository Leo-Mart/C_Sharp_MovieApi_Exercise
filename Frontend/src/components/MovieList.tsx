import { useEffect, useState, type SubmitEventHandler } from "react";
import {
  type CreateMoviePayload,
  type Movie,
  type UpdateMoviePayload,
} from "../../types/movie.ts";
import { type Genre } from "../../types/genre.ts";
import MovieCard from "./MovieCard.tsx";
import { createPortal } from "react-dom";
import MovieFormModal from "./MovieFormModal.tsx";
import UpdateMovieFormModal from "./UpdateMovieFormModal.tsx";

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
  const [loading, setLoading] = useState(false);
  const [showModal, setShowModal] = useState(false);

  const [showEditModal, setShowEditModal] = useState(false);
  const [movieToUpdate, setMovieToUpdate] = useState<Movie>();

  useEffect(() => {
    const fetchMovies = async () => {
      setLoading(true);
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

        setLoading(false);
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

  const handleUpdateSubmit: SubmitEventHandler<HTMLFormElement> = async (e) => {
    e.preventDefault();

    const formData = new FormData(e.currentTarget);

    const payload: UpdateMoviePayload = {
      title: formData.get("title")!.toString(),
      year: formData.get("year")!.toString(),
      duration: +formData.get("duration")!.toString(),
    };

    try {
      const resp = await fetch(
        `api/movies/${movieToUpdate?.id}?api-version=1.0`,
        {
          method: "PUT",
          headers: {
            "content-type": "application/json",
          },
          body: JSON.stringify(payload),
        },
      );

      if (!resp.ok) {
        throw new Error(await resp.text());
      }

      for (const key of formData.keys()) {
        formData.delete(key);
      }

      setMovies(
        movies.map((movie) => {
          if (movie.id === movieToUpdate!.id) {
            return { ...movie, ...payload };
          } else {
            return movie;
          }
        }),
      );

      setShowEditModal(false);
      setMovieToUpdate(undefined);
    } catch (error) {
      if (error instanceof Error) {
        console.error(error.message);
      }
    }
  };

  const handleSearch: SubmitEventHandler<HTMLFormElement> = async (e) => {
    e.preventDefault();
    const formData = new FormData(e.currentTarget);
    // https://dev.to/codingsimba/mastering-javascripts-url-and-urlsearchparams-a-complete-guide-15l5
    const apiURL = new URL("http://localhost:5173/api/movies?api-version=1.0");

    const query = formData.get("search")?.toString();
    const genre = formData.get("genre")?.toString();

    if (query) apiURL.searchParams.set("searchQuery", query);
    if (genre && genre !== "empty") apiURL.searchParams.set("genre", genre);

    try {
      const resp = await fetch(apiURL, {
        method: "GET",
        headers: {
          "content-type": "application/json",
        },
      });

      if (!resp.ok) {
        throw new Error(await resp.text());
      }

      setLoading(false);
      setMovies(await resp.json());
    } catch (error) {
      if (error instanceof Error) {
        console.error(error.message);
      }
    }
  };

  const handleFilterReset = async () => {
    setLoading(true);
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

      setLoading(false);
      setMovies(await resp.json());
    } catch (error) {
      if (error instanceof Error) {
        console.error(error.message);
      }
    }
  };

  const handleUpdateForm = (id: string) => {
    const movieToUpdate = movies.find((movie) => movie.id === id);
    if (movieToUpdate === undefined) {
      return;
    }
    setMovieToUpdate(movieToUpdate);

    setShowEditModal(true);
  };
  const movieList = movies.map((movie) => (
    <MovieCard
      onUpdate={() => handleUpdateForm(movie.id)}
      onDelete={() => deleteMovie(movie.id)}
      movie={movie}
      key={movie.id}
    />
  ));
  const genreList = genres?.map((genre) => (
    <option className="p-2" key={genre.id} value={genre.name}>
      {genre.name}
    </option>
  ));
  return (
    <>
      <div className="flex flex-col">
        <div className="mb-3">
          <form
            className="flex justify-between items-center px-3"
            onSubmit={handleSearch}
          >
            <label
              htmlFor="search"
              className="block mb-2.5 text-sm font-medium sr-only"
            >
              Search
            </label>
            <div className="invisible md:visible md:relative">
              <div className="absolute inset-y-1 inset-s-0 flex items-center ps-3 pointer-events-none">
                <svg
                  className="w-4 h-4 dark:text-nord-fg-text-primary"
                  aria-hidden="true"
                  xmlns="http://www.w3.org/2000/svg"
                  width="24"
                  height="24"
                  fill="none"
                  viewBox="0 0 24 24"
                >
                  <path
                    stroke="currentColor"
                    strokeLinecap="round"
                    strokeWidth="2"
                    d="m21 21-3.5-3.5M17 10a7 7 0 1 1-14 0 7 7 0 0 1 14 0Z"
                  />
                </svg>
              </div>
              <input
                type="search"
                id="search"
                name="search"
                className="hidden md:block w-full p-3 ps-9 bg-nord3 text-nord-fg-text-primary text-sm shadow-xs"
                placeholder="Search"
              />
            </div>
            <label
              htmlFor="genre"
              className="block text-nord-fg-text-primary overflow-hidden shadow-sm bg-nord3 rounded-lg p-2"
            >
              <span className="text-xs font-medium">Select a Genre</span>
              <select
                className="p-2 text-nord-fg-text-primary"
                name="genre"
                defaultValue={"empty"}
              >
                <option disabled value={"empty"}>
                  -- Select a genre to filter by --{" "}
                </option>
                {genreList}
              </select>
            </label>
            <div className="flex h-full gap-3">
              <button
                type="submit"
                className="bg-nord14 border border-transparent shadow-xs font-medium rounded hover:cursor-pointer hover:bg-nord15 text-md px-3 py-1.5 focus:outline-none"
              >
                Search
              </button>
              <button
                type="button"
                onClick={handleFilterReset}
                className="bg-nord10 border border-transparent shadow-xs font-medium rounded hover:cursor-pointer hover:bg-nord9 text-md px-3 py-1.5 focus:outline-none"
              >
                Reset filters
              </button>
            </div>
          </form>
        </div>
        {loading ? (
          <div>Loading movies...</div>
        ) : (
          <ul className="flex flex-col gap-3">{movieList}</ul>
        )}
        <button
          type="button"
          onClick={() => setShowModal(true)}
          className=" bg-nord14 my-2 max-w-1/6 mx-auto hover:cursor-pointer hover:bg-nord15 p-2 rounded-lg"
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
      {showEditModal &&
        createPortal(
          <UpdateMovieFormModal
            onClose={() => setShowEditModal(false)}
            movie={movieToUpdate!}
            handleSubmit={handleUpdateSubmit}
          />,
          document.body,
        )}
    </>
  );
};

export default MovieList;
