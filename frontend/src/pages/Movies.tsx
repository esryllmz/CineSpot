import { useEffect, useState } from "react";
import { getMovies } from "../api/api";
import MovieCard from "../components/MovieCard";

interface Movie {
    id: number;
    title: string;
    description: string;
    imageUrl: string;
}

const Movies = () => {
    const [movies, setMovies] = useState<Movie[]>([]);

    useEffect(() => {
        getMovies().then(setMovies);
    }, []);

    return (
        <div className="p-6 grid grid-cols-1 md:grid-cols-3 gap-6">
            {movies.map((movie) => (
                <MovieCard key={movie.id} movie={movie} />
            ))}
        </div>
    );
};

export default Movies;
