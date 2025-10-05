import { Link } from "react-router-dom";

const Home = () => {
    return (
        <div className="text-center py-20 bg-gradient-to-r from-red-400 to-yellow-400">
            <h1 className="text-5xl font-bold text-white mb-4">Welcome to CineSpot</h1>
            <p className="text-xl text-white mb-6">Discover and review your favorite movies!</p>
            <Link to="/movies" className="bg-white text-red-600 px-6 py-3 rounded font-semibold hover:bg-yellow-300 transition">
                Browse Movies
            </Link>
        </div>
    );
};

export default Home;
