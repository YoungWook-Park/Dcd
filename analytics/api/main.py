import os
from typing import Any

from bson import ObjectId
from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware
from pymongo import MongoClient

MONGO_URI = os.environ.get("MONGO_URI", "mongodb://127.0.0.1:27017")
DB_NAME = os.environ.get("VCD_DB", "vcd")
COLLECTION = os.environ.get("VCD_COLLECTION", "lamination_samples")

app = FastAPI(title="Vcd lamination history")
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_methods=["*"],
    allow_headers=["*"],
)


def _client() -> MongoClient:
    return MongoClient(MONGO_URI)


def _serialize(doc: dict[str, Any]) -> dict[str, Any]:
    out = dict(doc)
    if "_id" in out and isinstance(out["_id"], ObjectId):
        out["_id"] = str(out["_id"])
    return out


@app.get("/api/health")
def health() -> dict[str, str]:
    return {"status": "ok"}


@app.get("/api/samples")
def samples(limit: int = 100) -> list[dict[str, Any]]:
    coll = _client()[DB_NAME][COLLECTION]
    cur = coll.find().sort("utc", -1).limit(min(limit, 5000))
    return [_serialize(d) for d in cur]
