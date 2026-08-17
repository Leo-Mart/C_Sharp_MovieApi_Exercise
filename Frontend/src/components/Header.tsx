import { Link } from "react-router";
import banner from "../assets/banner.jpg";

const Header = () => {
  return (
    <>
      <header
        className="bg-cover bg-center bg-no-repeat h-100 mask-b-from-80%"
        style={{ backgroundImage: `url(${banner})` }}
      >
        <nav className="relative flex justify-center">
          <div className="absolute top-40 inset-x-150">
            <h1 className="text-3xl text-center text-nord-fg-text-primary">
              Movies
            </h1>
            <p className="text-center text-md text-nord-fg-text-primary">
              Absolute Cinema
            </p>
            <ul className="flex justify-center gap-5 text-nord-fg-text-primary bg-nord3/30 backdrop-blur-lg drop-shadow-lg rounded-lg ">
              <li className="hover:bg-nord10/30 hover:backdrop-blur-lg hover:cursor-pointer rounded-lg  p-2 h-full">
                <Link to="/">Home</Link>
              </li>
              <li className="hover:bg-nord10/30 hover:backdrop-blur-lg hover:cursor-pointer rounded-lg  p-2 h-full">
                <Link to="/dashboard">Dasboard</Link>
              </li>
              <li className="hover:bg-nord10/30 hover:backdrop-blur-lg hover:cursor-pointer rounded-lg  p-2 h-full">
                <Link to="about">About</Link>
              </li>
            </ul>
          </div>
        </nav>
      </header>
    </>
  );
};

export default Header;
