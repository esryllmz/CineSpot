import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { getMovieById } from "../api/api";

interface Movie {
    id: number;
    title: string;
    description: string;
    imageUrl: string;
    releaseDate: string;
}

const MovieDetail = () => {
    const { id } = useParams();
    const [movie, setMovie] = useState<Movie | null>(null);

    useEffect(() => {
        if (id) getMovieById(parseInt(id)).then(setMovie);
    }, [id]);

    if (!movie) return <div className="p-6 text-center">Loading...</div>;

    return (
        <div className="max-w-4xl mx-auto p-6 bg-white rounded shadow mt-6">
            <img src={movie.imageUrl} alt={movie.title} className="w-full h-96 object-cover rounded mb-6" />
            <h1 className="text-3xl font-bold mb-2">{movie.title}</h1>
            <p className="text-gray-700 mb-4">{movie.description}</p>
            <p className="text-gray-500">Release Date: {movie.releaseDate}</p>
        </div>
    );
};

export default MovieDetail;
