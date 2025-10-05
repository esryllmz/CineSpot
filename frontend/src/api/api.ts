const BASE_URL = "https://localhost:5001/api";

export const getMovies = async () => {
    const res = await fetch(`${BASE_URL}/movie`);
    return res.json();
};

export const getMovieById = async (id: number) => {
    const res = await fetch(`${BASE_URL}/movie/${id}`);
    return res.json();
};
