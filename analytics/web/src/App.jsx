import React, { useEffect, useState } from "react";

const base = import.meta.env.VITE_API_BASE ?? "http://127.0.0.1:8010";

export default function App() {
  const [rows, setRows] = useState([]);
  const [err, setErr] = useState(null);

  useEffect(() => {
    fetch(`${base}/api/samples?limit=200`)
      .then((r) => {
        if (!r.ok) throw new Error(r.statusText);
        return r.json();
      })
      .then(setRows)
      .catch((e) => setErr(String(e)));
  }, []);

  if (err) {
    return (
      <div style={{ padding: 16, fontFamily: "sans-serif" }}>
        <h1>Vcd samples</h1>
        <p style={{ color: "crimson" }}>{err}</p>
        <p>Start the API: <code>uvicorn main:app --port 8010</code> in analytics/api</p>
      </div>
    );
  }

  return (
    <div style={{ padding: 16, fontFamily: "sans-serif" }}>
      <h1>Vcd lamination samples</h1>
      <p>From MongoDB via FastAPI ({base})</p>
      <table cellPadding="6" style={{ borderCollapse: "collapse", width: "100%" }}>
        <thead>
          <tr style={{ textAlign: "left", borderBottom: "1px solid #ccc" }}>
            <th>utc</th>
            <th>chamberKpa</th>
            <th>vacPump</th>
            <th>lowVac</th>
            <th>highVac</th>
            <th>recipeId</th>
          </tr>
        </thead>
        <tbody>
          {rows.map((r, i) => (
            <tr key={i} style={{ borderBottom: "1px solid #eee" }}>
              <td>{String(r.utc)}</td>
              <td>{r.chamberKpa}</td>
              <td>{String(r.vacPumpRunning)}</td>
              <td>{String(r.lowStageVac)}</td>
              <td>{String(r.highStageVac)}</td>
              <td>{r.recipeId == null ? "—" : String(r.recipeId)}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
