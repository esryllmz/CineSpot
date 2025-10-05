import { Link } from "react-router-dom";

interface MovieProps {
    movie: {
        id: number;
        title: string;
        description: string;
        imageUrl: string;
    };
}

const MovieCard = ({ movie }: MovieProps) => {
    return (
        <div className="bg-white shadow-lg rounded overflow-hidden hover:scale-105 transform transition">
            <img src={movie.imageUrl} alt={movie.title} className="h-64 w-full object-cover" />
            <div className="p-4">
                <h2 className="text-xl font-bold mb-2">{movie.title}</h2>
                <p className="text-gray-700 mb-4">{movie.description}</p>
                <Link to={`/movies/${movie.id}`} className="text-red-600 font-semibold hover:underline">
                    View Details
                </Link>
            </div>
        </div>
    );
};

export default MovieCard;
