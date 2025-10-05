const ErrorPage = () => {
    return (
        <div className="min-h-screen flex flex-col items-center justify-center bg-gray-50 p-6">
            <h1 className="text-5xl font-bold text-red-600 mb-4">Oops! Page not found.</h1>
            <p className="text-xl text-red-500 mb-6">The page you are looking for does not exist.</p>
        </div>
    );
};

export default ErrorPage;
