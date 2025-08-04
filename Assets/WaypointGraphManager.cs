using System.Collections.Generic;
using UnityEngine;
using WaypointNameSpace;

public class WaypointGraphManager : MonoBehaviour
{
    public List<WaypointGraphNode> nodes = new();
    public const float UP_ANGLE = -999f;
    public const float DOWN_ANGLE = 999f;

    void Awake()
    {
        nodes.Clear();

        /**
        Floor 1:                      Floor 2:

        [Entrance]---5m N---[Hall]---5m N---[Office]
                        |
                    5m E
                   [Stairs1]
                        |
                   3.5m U
                   [Landing]---5m N---[Meeting Room]
                        |           /
                    5m W         7m SW
                   [Kitchen]-----/
        **/

        // Create waypoints (positions no longer matter for navigation)
        var entrance = CreateWaypoint("A", "QR_A", Vector3.zero, "Entrance", "Main entrance");
        var hall = CreateWaypoint("B", "QR_B", Vector3.zero, "Hall", "Main hall");
        var office = CreateWaypoint("C", "QR_C", Vector3.zero, "Office", "Office room");
        var stairs1 = CreateWaypoint("D", "QR_D", Vector3.zero, "Stairs1", "Stairs to Floor 2");
        var landing = CreateWaypoint(
            "E",
            "QR_E",
            Vector3.zero,
            "Landing",
            "Stairs landing Floor 2"
        );
        var meeting = CreateWaypoint("F", "QR_F", Vector3.zero, "Meeting Room", "Meeting room");
        var kitchen = CreateWaypoint("G", "QR_G", Vector3.zero, "Kitchen", "Kitchen area");

        // Floor 1 Connections (North=0°, East=90°)
        AddConnection(entrance, hall, 5f, 270f); // W
        AddConnection(hall, entrance, 5f, 180f); // S
        AddConnection(hall, office, 5f, 0f); // N
        AddConnection(office, hall, 5f, 180f); // S
        AddConnection(hall, stairs1, 5f, 90f); // E
        AddConnection(stairs1, hall, 5f, 270f); // W

        // Stairs (Up=Y-axis)
        AddConnection(stairs1, landing, 3.5f, UP_ANGLE); // Up is encoded as East (90°) but will be handled specially
        AddConnection(landing, stairs1, 3.5f, DOWN_ANGLE); // Down is West (270°)

        // Floor 2 Connections
        AddConnection(landing, meeting, 5f, 0f); // N
        AddConnection(meeting, landing, 5f, 180f); // S
        AddConnection(landing, kitchen, 5f, 270f); // W
        AddConnection(kitchen, landing, 5f, 90f); // E

        // Branching path
        AddConnection(meeting, kitchen, 7f, 225f); // SW
        AddConnection(kitchen, meeting, 7f, 45f); // NE

        nodes.AddRange(new[] { entrance, hall, office, stairs1, landing, meeting, kitchen });

        foreach (var node in nodes)
        {
            foreach (var connection in node.connections)
            {
                if (!connection.IsVertical)
                {
                    float radians = connection.angleFromNorth * Mathf.Deg2Rad;
                    connection.direction = new Vector3(
                        Mathf.Sin(radians),
                        0,
                        Mathf.Cos(radians)
                    ).normalized;
                }
            }
        }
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
            position = position, // Position only used for debugging now
            name = name,
            description = description,
        };
    }

    void AddConnection(
        WaypointGraphNode from,
        WaypointGraphNode to,
        float distance,
        float angleDegrees
    )
    {
        Vector3 dir;
        if (angleDegrees == UP_ANGLE)
        {
            dir = Vector3.up;
        }
        else if (angleDegrees == DOWN_ANGLE)
        {
            dir = Vector3.down;
        }
        else
        {
            dir = Quaternion.Euler(0, angleDegrees, 0) * Vector3.forward;
        }

        from.connections.Add(
            new WaypointConnection
            {
                toWaypointId = to.id,
                distance = distance,
                angleFromNorth = angleDegrees,
                direction = dir.normalized,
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
