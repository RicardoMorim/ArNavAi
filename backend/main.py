from fastapi import FastAPI
from pydantic import BaseModel
from typing import List, Literal

app = FastAPI(title="Waypoint Graph API")

# ----- DTO Definitions -----
class Position(BaseModel):
    x: float
    y: float
    z: float

class Waypoint(BaseModel):
    id: str
    qrCodeValue: str
    position: Position
    name: str
    description: str

class Connection(BaseModel):
    fromWaypointId: str
    toWaypointId: str
    distance: float
    angleFromNorth: float
    description: str

class GraphResponse(BaseModel):
    waypoints: List[Waypoint]
    connections: List[Connection]


# ----- In-memory graph construction -----
UP_ANGLE = -999.0
DOWN_ANGLE = 999.0

# 1) Define all waypoints
_waypoints = [
    Waypoint(id="A", qrCodeValue="QR_A", position=Position(x=0,y=0,z=0), name="Entrance",      description="Main entrance with glass doors"),
    Waypoint(id="B", qrCodeValue="QR_B", position=Position(x=0,y=0,z=0), name="Hall",          description="Central corridor with high ceiling"),
    Waypoint(id="C", qrCodeValue="QR_C", position=Position(x=0,y=0,z=0), name="Office",        description="Private office with large windows"),
    Waypoint(id="D", qrCodeValue="QR_D", position=Position(x=0,y=0,z=0), name="Stairs",        description="Staircase to second floor"),
    Waypoint(id="E", qrCodeValue="QR_E", position=Position(x=0,y=0,z=0), name="Landing",       description="Second floor landing area"),
    Waypoint(id="F", qrCodeValue="QR_F", position=Position(x=0,y=0,z=0), name="Meeting Room",  description="Conference room with projector"),
    Waypoint(id="G", qrCodeValue="QR_G", position=Position(x=0,y=0,z=0), name="Kitchen",       description="Break room with coffee machine"),
]

# 2) Define all connections
_connections = [
    # Floor 1
    Connection(fromWaypointId="A", toWaypointId="B", distance=5.0, angleFromNorth=270.0, description="through the main corridor past the reception desk"),
    Connection(fromWaypointId="B", toWaypointId="A", distance=5.0, angleFromNorth=180.0, description="back towards the glass entrance doors"),
    Connection(fromWaypointId="B", toWaypointId="C", distance=5.0, angleFromNorth=0.0,   description="down the hallway past the water cooler"),
    Connection(fromWaypointId="C", toWaypointId="B", distance=5.0, angleFromNorth=180.0, description="back into the main hallway"),
    Connection(fromWaypointId="B", toWaypointId="D", distance=5.0, angleFromNorth=90.0,  description="towards the stairwell on your right"),
    Connection(fromWaypointId="D", toWaypointId="B", distance=5.0, angleFromNorth=270.0, description="back to the main corridor"),

    # Stairs
    Connection(fromWaypointId="D", toWaypointId="E", distance=3.5, angleFromNorth=UP_ANGLE,   description="up the stairs to the second floor"),
    Connection(fromWaypointId="E", toWaypointId="D", distance=3.5, angleFromNorth=DOWN_ANGLE, description="down the stairs to the ground floor"),

    # Floor 2
    Connection(fromWaypointId="E", toWaypointId="F", distance=5.0, angleFromNorth=0.0,   description="straight ahead past the elevator"),
    Connection(fromWaypointId="F", toWaypointId="E", distance=5.0, angleFromNorth=180.0, description="back to the stairway landing"),
    Connection(fromWaypointId="E", toWaypointId="G", distance=5.0, angleFromNorth=270.0, description="to your left down the side corridor"),
    Connection(fromWaypointId="G", toWaypointId="E", distance=5.0, angleFromNorth=90.0,  description="back towards the main landing"),

    # Branching path
    Connection(fromWaypointId="F", toWaypointId="G", distance=7.0, angleFromNorth=225.0, description="through the connecting hallway past the supply closet"),
    Connection(fromWaypointId="G", toWaypointId="F", distance=7.0, angleFromNorth=45.0,  description="via the shortcut corridor past the printer area"),
]

_graph = GraphResponse(waypoints=_waypoints, connections=_connections)


# ----- API Endpoint -----
@app.get("/api/graph", response_model=GraphResponse)
def get_graph():
    """
    Returns the full waypoint graph.
    """
    return _graph
