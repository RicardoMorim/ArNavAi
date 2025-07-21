using System.Collections.Generic;
using UnityEngine;
using WaypointNameSpace;

public class WaypointGraphManager : MonoBehaviour
{
    public List<WaypointGraphNode> nodes = new List<WaypointGraphNode>();

    void Awake()
    {
        nodes.Clear();

        // Graph created: 

        /**
        Floor 1:                      Floor 2:

        [Entrance]---5---[Hall]---5---[Office]
                        |
                        5
                    [Stairs1]
                        |
                        3.5
                    [Landing]---5---[Meeting Room]
                        |           /
                        5         7
                    [Kitchen]-----/
        **/

        // --- Robust test graph setup ---
        // Floor 1
        var entrance = CreateWaypoint(
            "A",
            "QR_A",
            new Vector3(0, 0, 0),
            "Entrance",
            "Main entrance"
        );
        var hall = CreateWaypoint("B", "QR_B", new Vector3(5, 0, 0), "Hall", "Main hall");
        var office = CreateWaypoint("C", "QR_C", new Vector3(10, 0, 0), "Office", "Office room");
        var stairs1 = CreateWaypoint(
            "D",
            "QR_D",
            new Vector3(5, 0, 5),
            "Stairs1",
            "Stairs to Floor 2"
        );

        // Floor 2
        var landing = CreateWaypoint(
            "E",
            "QR_E",
            new Vector3(5, 3, 5),
            "Landing",
            "Stairs landing Floor 2"
        );
        var meeting = CreateWaypoint(
            "F",
            "QR_F",
            new Vector3(10, 3, 5),
            "Meeting Room",
            "Meeting room"
        );
        var kitchen = CreateWaypoint("G", "QR_G", new Vector3(0, 3, 5), "Kitchen", "Kitchen area");

        // Connections Floor 1
        AddConnection(entrance, hall, 5f);
        AddConnection(hall, entrance, 5f);
        AddConnection(hall, office, 5f);
        AddConnection(office, hall, 5f);
        AddConnection(hall, stairs1, 5f);
        AddConnection(stairs1, hall, 5f);

        // Stairs connection
        AddConnection(stairs1, landing, 3.5f);
        AddConnection(landing, stairs1, 3.5f);

        // Connections Floor 2
        AddConnection(landing, meeting, 5f);
        AddConnection(meeting, landing, 5f);
        AddConnection(landing, kitchen, 5f);
        AddConnection(kitchen, landing, 5f);

        // Branching path Floor 2
        AddConnection(meeting, kitchen, 7f);
        AddConnection(kitchen, meeting, 7f);

        // Add all nodes
        nodes.Add(entrance);
        nodes.Add(hall);
        nodes.Add(office);
        nodes.Add(stairs1);
        nodes.Add(landing);
        nodes.Add(meeting);
        nodes.Add(kitchen);
    }

    WaypointGraphNode CreateWaypoint(
        string id,
        string qrCodeValue,
        Vector3 position,
        string name,
        string description
    )
    {
        return new WaypointGraphNode
        {
            id = id,
            qrCodeValue = qrCodeValue,
            position = position,
            name = name,
            description = description,
        };
    }

    void AddConnection(WaypointGraphNode from, WaypointGraphNode to, float cost)
    {
        from.connections.Add(
            new WaypointConnection
            {
                toWaypointId = to.id,
                cost = cost,
                direction = (to.position - from.position).normalized,
            }
        );
    }

    public WaypointGraphNode GetNodeByQRCode(string qrValue)
    {
        return nodes.Find(n => n.qrCodeValue == qrValue);
    }

    public WaypointGraphNode GetNodeById(string id)
    {
        return nodes.Find(n => n.id == id);
    }
}
