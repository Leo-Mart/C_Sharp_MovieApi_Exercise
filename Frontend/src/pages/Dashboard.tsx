import { useEffect, useState } from "react";
import { Bar, BarChart, Legend, Tooltip, XAxis, YAxis } from "recharts";

type Report = {
  mostActiveActors: [
    {
      name: string;
      moviesActedIn: number;
    },
  ];
  mostReviewedMovies: [
    {
      title: string;
      amountOfReviews: number;
    },
  ];
  averageRatings: [
    {
      title: string;
      rating: number;
    },
  ];
};

const Dashboard = () => {
  const [report, setReport] = useState<Report>();

  useEffect(() => {
    const getReports = async () => {
      try {
        const resp = await fetch(`/api/reports?api-version=1.0`, {
          method: "GET",
          headers: {
            "content-type": "application/json",
          },
        });

        if (!resp.ok) {
          throw new Error(await resp.text());
        }

        setReport(await resp.json());
      } catch (error) {
        if (error instanceof Error) {
          console.error(error.message);
        }
      }
    };
    getReports();
  }, []);

  return (
    <div>
      <h3>Stats</h3>
      <BarChart
        style={{
          width: "100%",
          maxWidth: "700px",
          maxHeight: "70vh",
          aspectRatio: 1.618,
        }}
        responsive
        data={report?.mostActiveActors}
        margin={{
          top: 5,
          right: 0,
          left: 0,
          bottom: 5,
        }}
      >
        <XAxis dataKey="name" />
        <YAxis width="auto" />
        <Tooltip />
        <Bar
          dataKey="moviesActedIn"
          fill="#8884d8"
          activeBar={{ fill: "pink", stroke: "blue" }}
          radius={[10, 10, 0, 0]}
        />
        <Legend />
      </BarChart>
      <BarChart
        style={{
          width: "100%",
          maxWidth: "700px",
          maxHeight: "70vh",
          aspectRatio: 1.618,
        }}
        responsive
        data={report?.averageRatings}
        margin={{
          top: 5,
          right: 0,
          left: 0,
          bottom: 5,
        }}
      >
        <XAxis dataKey="title" />
        <YAxis width="auto" />
        <Tooltip />
        <Bar
          dataKey="rating"
          fill="#8884d8"
          activeBar={{ fill: "pink", stroke: "blue" }}
          radius={[10, 10, 0, 0]}
        />
        <Legend />
      </BarChart>
      <BarChart
        style={{
          width: "100%",
          maxWidth: "700px",
          maxHeight: "70vh",
          aspectRatio: 1.618,
        }}
        responsive
        data={report?.mostReviewedMovies}
        margin={{
          top: 5,
          right: 0,
          left: 0,
          bottom: 5,
        }}
      >
        <XAxis dataKey="title" />
        <YAxis width="auto" />
        <Tooltip />
        <Bar
          dataKey="amountOfReviews"
          fill="#8884d8"
          activeBar={{ fill: "pink", stroke: "blue" }}
          radius={[10, 10, 0, 0]}
        />
        <Legend />
      </BarChart>
    </div>
  );
};

export default Dashboard;
