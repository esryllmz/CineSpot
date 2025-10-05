import { Link } from "react-router-dom";

const Navbar = () => {
    return (
        <nav className="bg-red-600 p-4 text-white flex justify-between items-center">
            <h1 className="text-2xl font-bold">CineSpot</h1>
            <div className="space-x-4">
                <Link to="/" className="hover:text-yellow-300">Home</Link>
                <Link to="/movies" className="hover:text-yellow-300">Movies</Link>
            </div>
        </nav>
    );
};

export default Navbar;
