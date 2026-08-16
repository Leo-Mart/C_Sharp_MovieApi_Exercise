import { Link } from "react-router";

const NotFound = () => {
  return (
    <div className="text-4xl text-nord-fg-text-primary text-center font-bold">
      <Link to="/">Not Found - 404</Link>
    </div>
  );
};

export default NotFound;
