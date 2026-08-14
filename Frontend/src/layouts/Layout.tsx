import Footer from "../components/Footer";
import Header from "../components/Header";
import { Outlet } from "react-router";

const Layout = () => {
  return (
    <>
      <Header />
      <main className="mx-auto dark:bg-nord1/70 backdrop-blur-2xl rounded-lg shadow-xl max-w-3/4 min-h-screen p-2">
        <Outlet />
      </main>
      <Footer />
    </>
  );
};

export default Layout;
