import { BrowserRouter, Route, Routes } from "react-router";
import Layout from "./layouts/Layout";
import MovieList from "./components/MovieList";

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route element={<Layout />}>
          <Route index element={<MovieList />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
}

export default App;
