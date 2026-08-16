import { useEffect, useState, type SubmitEventHandler } from "react";
import { useParams } from "react-router";
import type { Actor, MovieWithDetails, Review } from "../../types/movie";
import Divider from "../components/Divider";

type ReviewPayload = {
  reviewerName: string;
  comment: string;
  rating: number;
};

const MovieDetails = () => {
  const params = useParams();
  const [movie, setMovie] = useState<MovieWithDetails>();
  const [actors, setActors] = useState<Actor[]>();
  const [hovered, setHovered] = useState<number | null>(null);
  const [score, setScore] = useState<number>(0);

  useEffect(() => {
    const getMovieDetails = async () => {
      try {
        const resp = await fetch(
          `/api/movies/${params.id}/details?api-version=1.0`,
          {
            method: "GET",
            headers: {
              "content-type": "application/json",
            },
          },
        );

        if (!resp.ok) {
          throw new Error(await resp.text());
        }

        setMovie(await resp.json());
      } catch (error) {
        if (error instanceof Error) {
          console.error(error.message);
        }
      }
    };

    const getActors = async () => {
      try {
        const resp = await fetch("/api/actors?api-version=1.0", {
          method: "GET",
          headers: {
            "content-type": "application/json",
          },
        });

        if (!resp.ok) {
          throw new Error(await resp.text());
        }
        setActors(await resp.json());
      } catch (error) {
        if (error instanceof Error) {
          console.error(error.message);
        }
      }
    };

    getActors();
    getMovieDetails();
  }, [params.id]);

  const actorList = movie?.actors.map((actor) => (
    <li key={actor.id}>
      <span>{actor.name}</span>
      <span>{actor.birthYear}</span>
    </li>
  ));

  const actorAddList = actors?.map((actor) => (
    <option className="p-2" key={actor.id} value={actor.id}>
      {actor.name}
    </option>
  ));

  const reviewList = movie?.reviews.map((review) => (
    <li key={review.id}>
      <p>{review.reviewerName}</p>
      <p>{review.comment}</p>
      <p>{review.rating}</p>
    </li>
  ));

  const handleReviewSubmit: SubmitEventHandler<HTMLFormElement> = async (e) => {
    e.preventDefault();

    const formData = new FormData(e.currentTarget);

    const payload: ReviewPayload = {
      reviewerName: formData.get("name")!.toString(),
      comment: formData.get("comment")!.toString(),
      rating: score,
    };

    try {
      const resp = await fetch(
        `/api/movies/${params.id}/reviews?api-version=1.0`,
        {
          method: "POST",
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

      const savedReview: Review = await resp.json();
      setMovie({
        ...movie!,
        reviews: [...movie!.reviews, savedReview],
      });

      setScore(0);
    } catch (error) {
      if (error instanceof Error) {
        console.error(error.message);
      }
    }
  };

  const handleActorSubmit: SubmitEventHandler<HTMLFormElement> = async (e) => {
    e.preventDefault();

    const formData = new FormData(e.currentTarget);

    const actorId = formData.get("actor")?.toString();

    console.log(formData);
    const payload = {
      movieId: params.id,
      actorId: actorId,
    };

    try {
      const resp = await fetch(
        `/api/movies/${params.id}/actors/${actorId}?api-version=1.0`,
        {
          method: "POST",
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

      const savedActor = actors?.find((actor) => actor.id === actorId);

      setMovie({
        ...movie!,
        actors: [...movie!.actors, savedActor!],
      });
    } catch (error) {
      if (error instanceof Error) {
        console.error(error.message);
      }
    }
  };

  const stars = [1, 2, 3, 4, 5].map((star) => {
    const filled = () => star <= (hovered ?? score);

    return (
      <button
        type="button"
        role="radio"
        onMouseEnter={() => setHovered(star)}
        onClick={() => setScore(star)}
        className="hover:cursor-pointer"
        key={star}
        value={star}
      >
        <svg
          className={filled() ? "text-nord13" : "text-nord2"}
          aria-hidden="true"
          xmlns="http://www.w3.org/2000/svg"
          width="24"
          height="24"
          fill="currentColor"
          viewBox="0 0 24 24"
        >
          <path d="M13.849 4.22c-.684-1.626-3.014-1.626-3.698 0L8.397 8.387l-4.552.361c-1.775.14-2.495 2.331-1.142 3.477l3.468 2.937-1.06 4.392c-.413 1.713 1.472 3.067 2.992 2.149L12 19.35l3.897 2.354c1.52.918 3.405-.436 2.992-2.15l-1.06-4.39 3.468-2.938c1.353-1.146.633-3.336-1.142-3.477l-4.552-.36-1.754-4.17Z" />
        </svg>
      </button>
    );
  });
  return (
    <>
      <div className="text-nord-fg-text-primary mb-2 flex flex-col gap-5 p-3">
        <div>
          <h3 className="font-bold text-3xl">{movie?.title}</h3>
          <div className="">
            <p>Release year: {movie?.year}</p>
            <p>Language: {movie?.language}</p>
            <p>Length: {movie?.duration} minutes</p>
            <p>Budget: {movie?.budget}</p>
            <p>{movie?.synopsis}</p>
          </div>
        </div>
        {(movie !== undefined && movie?.actors.length > 0) ||
        movie?.actors !== undefined ? (
          <div>
            <ul>{actorList}</ul>
          </div>
        ) : (
          <div>No actors have been added to this movie</div>
        )}
        <div>
          {(movie !== undefined && movie?.reviews.length > 0) ||
          movie?.reviews !== undefined ? (
            <div>
              <ul>{reviewList}</ul>
            </div>
          ) : (
            <div>No review have been written about this movie</div>
          )}
        </div>
      </div>
      <Divider />

      <h3 className="text-nord-fg-text-primary text-xl font-bold mt-2">
        Write a review!
      </h3>
      <form onSubmit={handleReviewSubmit} className="flex flex-col gap-2">
        <label
          htmlFor="name"
          className="block overflow-hidden shadow-sm bg-nord3 rounded-lg p-2"
        >
          <span className="text-xs font-medium">Name</span>
          <input
            type="text"
            name="name"
            placeholder="Enter your name"
            id="name"
            className="mt-1 w-full border-none bg-transparent p-0 focus:border-transparent focus:outline-none focus:ring-0 "
          />
        </label>
        <label
          htmlFor="comment"
          className="block overflow-hidden shadow-sm bg-nord3 rounded-lg p-2"
        >
          <span className="text-xs font-medium">Comment</span>
          <input
            type="text"
            name="comment"
            placeholder="Enter a comment"
            id="comment"
            className="mt-1 w-full border-none bg-transparent p-0 focus:border-transparent focus:outline-none focus:ring-0 "
          />
        </label>
        <fieldset
          name="score"
          onMouseLeave={() => setHovered(null)}
          className="flex justify-center items-center mb-2 gap-2"
          role="radiogroup"
        >
          {stars}
        </fieldset>
        <button
          type="submit"
          className="bg-nord14 grow hover:cursor-pointer hover:bg-nord15 p-2 rounded-lg"
        >
          Leave review
        </button>
      </form>

      <div className="flex flex-col text-nord-fg-text-primary mt-2">
        <h3 className="text-xl font-bold mb-2">Add an actor!</h3>
        <form onSubmit={handleActorSubmit} className="flex flex-col  gap-2">
          <label
            htmlFor="actor"
            className="block overflow-hidden shadow-sm bg-nord3 rounded-lg p-2"
          >
            <span className="text-xs font-medium">Choose an actor</span>
            <select className="p-2" name="actor">
              {actorAddList}
            </select>
          </label>
          <button
            type="submit"
            className="bg-nord14 grow hover:cursor-pointer hover:bg-nord15 p-2 rounded-lg"
          >
            Add actor
          </button>
        </form>
      </div>
    </>
  );
};

export default MovieDetails;
