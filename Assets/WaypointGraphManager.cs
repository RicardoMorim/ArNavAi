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
        var entrance = CreateWaypoint(
            "A",
            "QR_A",
            Vector3.zero,
            "Entrance",
            "Main entrance with glass doors"
        );
        var hall = CreateWaypoint(
            "B",
            "QR_B",
            Vector3.zero,
            "Hall",
            "Central corridor with high ceiling"
        );
        var office = CreateWaypoint(
            "C",
            "QR_C",
            Vector3.zero,
            "Office",
            "Private office with large windows"
        );
        var stairs1 = CreateWaypoint(
            "D",
            "QR_D",
            Vector3.zero,
            "Stairs",
            "Staircase to second floor"
        );
        var landing = CreateWaypoint(
            "E",
            "QR_E",
            Vector3.zero,
            "Landing",
            "Second floor landing area"
        );
        var meeting = CreateWaypoint(
            "F",
            "QR_F",
            Vector3.zero,
            "Meeting Room",
            "Conference room with projector"
        );
        var kitchen = CreateWaypoint(
            "G",
            "QR_G",
            Vector3.zero,
            "Kitchen",
            "Break room with coffee machine"
        );

        // Floor 1 Connections with detailed descriptions
        AddConnection(
            entrance,
            hall,
            5f,
            270f,
            "through the main corridor past the reception desk"
        ); // W
        AddConnection(hall, entrance, 5f, 180f, "back towards the glass entrance doors"); // S
        AddConnection(hall, office, 5f, 0f, "down the hallway past the water cooler"); // N
        AddConnection(office, hall, 5f, 180f, "back into the main hallway"); // S
        AddConnection(hall, stairs1, 5f, 90f, "towards the stairwell on your right"); // E
        AddConnection(stairs1, hall, 5f, 270f, "back to the main corridor"); // W

        // Stairs with vertical descriptions
        AddConnection(stairs1, landing, 3.5f, UP_ANGLE, "up the stairs to the second floor");
        AddConnection(landing, stairs1, 3.5f, DOWN_ANGLE, "down the stairs to the ground floor");

        // Floor 2 Connections with detailed descriptions
        AddConnection(landing, meeting, 5f, 0f, "straight ahead past the elevator"); // N
        AddConnection(meeting, landing, 5f, 180f, "back to the stairway landing"); // S
        AddConnection(landing, kitchen, 5f, 270f, "to your left down the side corridor"); // W
        AddConnection(kitchen, landing, 5f, 90f, "back towards the main landing"); // E

        // Branching path with specific route description
        AddConnection(
            meeting,
            kitchen,
            7f,
            225f,
            "through the connecting hallway past the supply closet"
        ); // SW
        AddConnection(kitchen, meeting, 7f, 45f, "via the shortcut corridor past the printer area"); // NE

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
            position = position,
            name = name,
            description = description,
        };
    }

    // Updated to include connection description
    void AddConnection(
        WaypointGraphNode from,
        WaypointGraphNode to,
        float distance,
        float angleDegrees,
        string connectionDescription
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
                description = connectionDescription, // Store the path description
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
