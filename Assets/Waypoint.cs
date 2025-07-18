using System.Collections.Generic;
using UnityEngine;

namespace WaypointNameSpace
{

    public enum WaypointType
    {
        Entrance,
        Corner,
        RoomDoor,
        Junction,
        Exit,
        Elevator,
        Stairs,
        LevelTransition
    }

    public class Waypoint : MonoBehaviour
    {
        [Header("Multi-Level Support")]
        [SerializeField] private int floorLevel = 1;
        [SerializeField] private int targetLevel = 1;

        [Header("Waypoint Configuration")]
        [SerializeField] private string waypointId;
        [SerializeField] private WaypointType type;
        [SerializeField] private string description = "";

        [Header("Connections")]
        [SerializeField] private List<Waypoint> connectedWaypoints = new List<Waypoint>();

        [Header("Visual Debug")]
        [SerializeField] private bool showConnections = true;
        [SerializeField] private Color connectionColor = Color.green;
        [SerializeField] private Color waypointColor = Color.yellow;
        [SerializeField] private float waypointRadius = 0.5f;

        // Properties
        public string WaypointId => waypointId;
        public WaypointType Type => type;
        public List<Waypoint> ConnectedWaypoints => connectedWaypoints;
        public Vector3 Position => transform.position;
        public string Description => description;
        void Start()
        {
            // Auto-generate ID if not set
            if (string.IsNullOrEmpty(waypointId))
                waypointId = gameObject.name;
        }

        void Update()
        {
            // You can add runtime logic here if needed
        }

        // Method to add bidirectional connection
        public void AddConnection(Waypoint waypoint)
        {
            if (waypoint != null && !connectedWaypoints.Contains(waypoint))
            {
                connectedWaypoints.Add(waypoint);
                // Add bidirectional connection
                if (!waypoint.connectedWaypoints.Contains(this))
                    waypoint.connectedWaypoints.Add(this);
            }
        }

        // Method to remove connection
        public void RemoveConnection(Waypoint waypoint)
        {
            if (connectedWaypoints.Contains(waypoint))
            {
                connectedWaypoints.Remove(waypoint);
                waypoint.connectedWaypoints.Remove(this);
            }
        }

        // Get distance to another waypoint
        public float GetDistanceTo(Waypoint other)
        {
            return Vector3.Distance(transform.position, other.transform.position);
        }

        // Visual debugging in Scene view
        void OnDrawGizmos()
        {
            if (showConnections)
            {
                // Draw waypoint
                Gizmos.color = waypointColor;
                Gizmos.DrawWireSphere(transform.position, waypointRadius);

                // Draw connections
                Gizmos.color = connectionColor;
                foreach (var connected in connectedWaypoints)
                {
                    if (connected != null)
                    {
                        Gizmos.DrawLine(transform.position, connected.transform.position);
                        // Draw arrow direction
                        Vector3 direction = (connected.transform.position - transform.position).normalized;
                        Vector3 arrowHead = connected.transform.position - direction * 0.5f;
                        Gizmos.DrawLine(connected.transform.position, arrowHead + Vector3.up * 0.2f);
                        Gizmos.DrawLine(connected.transform.position, arrowHead + Vector3.right * 0.2f);
                    }
                }
            }
        }

        // Editor helper method to show waypoint info
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, waypointRadius + 0.1f);
        }

        public int getFloorLevel()
        {
            return floorLevel;
        }

        public int getTargetLevel()
        {
            return targetLevel;
        }
        
        public void SetWaypointId(string id)
        {
            waypointId = id;
        }
        
        public void SetDescription(string desc)
        {
            description = desc;
        }

        public void SetFloorLevel(int floor)
        {
            floorLevel = floor;
        }
    }
}