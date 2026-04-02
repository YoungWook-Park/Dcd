# Analytics (Phase 7)

Local **Python + FastAPI** API over MongoDB, and a minimal **React** table UI.

## Prerequisites

- Python 3.11+
- Node.js 20+
- MongoDB running locally (or set `MONGO_URI`)

## API

```bash
cd analytics/api
python -m venv .venv
.venv\Scripts\activate   # Windows
pip install -r requirements.txt
set MONGO_URI=mongodb://127.0.0.1:27017
uvicorn main:app --reload --port 8010
```

Open `http://127.0.0.1:8010/docs` for Swagger.

## Web UI

```bash
cd analytics/web
npm install
npm run dev
```

Set `VITE_API_BASE=http://127.0.0.1:8010` in `.env` if needed (default matches).

## WPF

- With **History:MongoConnectionString** set in `appsettings.json`, samples go to **JSONL (always)** and **Mongo (if configured)**.
- Toggle **Record lamination samples** on the **Device** tab.
