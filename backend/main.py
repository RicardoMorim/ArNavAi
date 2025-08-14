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
    # Ground Floor (Floor 0)
    Waypoint(id="entrada", qrCodeValue="QR_entrada", position=Position(x=0,y=0,z=0), name="Entrada", description="The entrance to the house, a white door"),
    Waypoint(id="escadas0", qrCodeValue="QR_escadas0", position=Position(x=0,y=0,z=0), name="Escadas0", description="Stairs leading to the bedrooms"),
    Waypoint(id="sala", qrCodeValue="QR_sala", position=Position(x=0,y=0,z=0), name="Sala", description="The room with a wood table and chairs and a TV in a wood fitment"),
    Waypoint(id="corredor0", qrCodeValue="QR_corredor0", position=Position(x=0,y=0,z=0), name="Corredor0", description="Ground floor corridor"),
    Waypoint(id="cozinha", qrCodeValue="QR_cozinha", position=Position(x=0,y=0,z=0), name="Cozinha", description="Right in front of the corridor you'll see a door with kitchen utensils, that's the kitchen"),
    
    # First Floor (Floor 1) - Has bedrooms and both sets of stairs
    Waypoint(id="escadas0-1", qrCodeValue="QR_escadas0-1", position=Position(x=0,y=1,z=0), name="Escadas0-1", description="Stairs that lead to the bottom floor"),
    Waypoint(id="quarto1", qrCodeValue="QR_quarto1", position=Position(x=0,y=1,z=0), name="Quarto1", description="The bedroom in front of the stairs coming from the bottom floor"),
    Waypoint(id="quarto2", qrCodeValue="QR_quarto2", position=Position(x=0,y=1,z=0), name="Quarto2", description="The bedroom in the middle of the corridor"),
    Waypoint(id="quarto3", qrCodeValue="QR_quarto3", position=Position(x=0,y=1,z=0), name="Quarto3", description="The bedroom on the side of the stairs"),
    Waypoint(id="corredor2", qrCodeValue="QR_corredor2", position=Position(x=0,y=1,z=0), name="Corredor2", description="First floor corridor connecting the bedrooms"),
    Waypoint(id="escadas1-2", qrCodeValue="QR_escadas1-2", position=Position(x=0,y=1,z=0), name="Escadas1-2", description="Wood stairs with a curve leading to the attic"),
    
    # Attic (Sótão)
    Waypoint(id="escadas2", qrCodeValue="QR_escadas2", position=Position(x=0,y=2,z=0), name="Escadas2", description="The wood stairs leading to the floor below"),
    Waypoint(id="sotao", qrCodeValue="QR_sotao", position=Position(x=0,y=2,z=0), name="Sótão", description="In the door right by the side of the stairs"),
    Waypoint(id="storage", qrCodeValue="QR_storage", position=Position(x=0,y=2,z=0), name="Storage", description="On the side of the door, there's some storage items, that's your goal!"),
]

# 2) Define all connections
_connections = [
    # Ground Floor (Floor 0) connections
    Connection(fromWaypointId="entrada", toWaypointId="escadas0", distance=5.0, angleFromNorth=180.0, description="to the stairs"),
    Connection(fromWaypointId="escadas0", toWaypointId="entrada", distance=5.0, angleFromNorth=0.0, description="to the entrance"),
    Connection(fromWaypointId="escadas0", toWaypointId="sala", distance=5.0, angleFromNorth=270.0, description="to the living room"),
    Connection(fromWaypointId="sala", toWaypointId="escadas0", distance=5.0, angleFromNorth=90.0, description="back to the stairs"),
    Connection(fromWaypointId="corredor0", toWaypointId="escadas0", distance=5.0, angleFromNorth=30.0, description="to the stairs"),
    Connection(fromWaypointId="escadas0", toWaypointId="corredor0", distance=5.0, angleFromNorth=210.0, description="to the corridor"),
    Connection(fromWaypointId="cozinha", toWaypointId="corredor0", distance=5.0, angleFromNorth=180.0, description="to the corridor"),
    Connection(fromWaypointId="corredor0", toWaypointId="cozinha", distance=5.0, angleFromNorth=0.0, description="to the kitchen"),
    
    # Vertical connection: Floor 0 to Floor 1 (stairs 0 to stairs 0-1)
    Connection(fromWaypointId="escadas0", toWaypointId="escadas0-1", distance=3.5, angleFromNorth=UP_ANGLE, description="up the stairs to first floor"),
    Connection(fromWaypointId="escadas0-1", toWaypointId="escadas0", distance=3.5, angleFromNorth=DOWN_ANGLE, description="down the stairs to ground floor"),
    
    # First Floor (Floor 1) connections - All bedrooms and corridors are on this floor
    Connection(fromWaypointId="quarto1", toWaypointId="escadas0-1", distance=5.0, angleFromNorth=60.0, description="to the stairs"),
    Connection(fromWaypointId="escadas0-1", toWaypointId="quarto1", distance=5.0, angleFromNorth=220.0, description="to bedroom 1"),
    Connection(fromWaypointId="escadas1-2", toWaypointId="quarto3", distance=5.0, angleFromNorth=0.0, description="to bedroom 3"),
    Connection(fromWaypointId="quarto3", toWaypointId="escadas1-2", distance=5.0, angleFromNorth=180.0, description="back to the stairs"),
    Connection(fromWaypointId="corredor2", toWaypointId="escadas1-2", distance=5.0, angleFromNorth=0.0, description="to the stairs"),
    Connection(fromWaypointId="corredor2", toWaypointId="quarto3", distance=5.0, angleFromNorth=0.0, description="to bedroom 3"),
    Connection(fromWaypointId="quarto3", toWaypointId="corredor2", distance=5.0, angleFromNorth=180.0, description="to the corridor"),
    Connection(fromWaypointId="escadas1-2", toWaypointId="corredor2", distance=5.0, angleFromNorth=180.0, description="to the corridor"),
    Connection(fromWaypointId="corredor2", toWaypointId="quarto2", distance=5.0, angleFromNorth=275.0, description="to bedroom 2"),
    Connection(fromWaypointId="quarto2", toWaypointId="corredor2", distance=5.0, angleFromNorth=90.0, description="back to the corridor"),
    Connection(fromWaypointId="corredor2", toWaypointId="quarto1", distance=5.0, angleFromNorth=180.0, description="to bedroom 1"),
    Connection(fromWaypointId="quarto1", toWaypointId="corredor2", distance=5.0, angleFromNorth=0.0, description="to the corridor"),
    Connection(fromWaypointId="corredor2", toWaypointId="escadas0-1", distance=5.0, angleFromNorth=150.0, description="directly to the stairs"),
    Connection(fromWaypointId="escadas0-1", toWaypointId="corredor2", distance=5.0, angleFromNorth=330.0, description="to the corridor"),
    
    # Vertical connection: Floor 1 to Attic (stairs 1-2 to stairs 2)
    Connection(fromWaypointId="escadas1-2", toWaypointId="escadas2", distance=3.5, angleFromNorth=UP_ANGLE, description="up the curved stairs to the attic"),
    Connection(fromWaypointId="escadas2", toWaypointId="escadas1-2", distance=3.5, angleFromNorth=DOWN_ANGLE, description="down the wooden stairs to first floor"),
    
    # Attic connections
    Connection(fromWaypointId="escadas2", toWaypointId="sotao", distance=5.0, angleFromNorth=300.0, description="to the attic space"),
    Connection(fromWaypointId="sotao", toWaypointId="escadas2", distance=5.0, angleFromNorth=110.0, description="back to the stairs"),
    Connection(fromWaypointId="escadas2", toWaypointId="storage", distance=5.0, angleFromNorth=0.0, description="to the storage room"),
    Connection(fromWaypointId="storage", toWaypointId="escadas2", distance=5.0, angleFromNorth=180.0, description="back to the stairs"),
]

_graph = GraphResponse(waypoints=_waypoints, connections=_connections)


# ----- API Endpoint -----
@app.get("/api/graph", response_model=GraphResponse)
def get_graph():
    """
    Returns the full waypoint graph.
    """
    return _graph
