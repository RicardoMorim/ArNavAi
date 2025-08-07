using System.Collections.Generic;
using UnityEngine;

namespace WaypointNameSpace
{
    [System.Serializable]
    public class WaypointConnection
    {
        public string toWaypointId;
        public float distance;
        public float angleFromNorth; // 0°=North, 90°=East, etc.
        public string description;

        [System.NonSerialized]
        public Vector3 direction; // Will be calculated at runtime
        public bool IsVertical =>
            Mathf.Approximately(angleFromNorth, WaypointGraphManager.UP_ANGLE)
            || Mathf.Approximately(angleFromNorth, WaypointGraphManager.DOWN_ANGLE);
    }

    [System.Serializable]
    public class WaypointGraphNode
    {
        public string id;
        public string qrCodeValue;
        public Vector3 position;
        public List<WaypointConnection> connections = new List<WaypointConnection>();
        public string name;
        public string description;

        public WaypointConnection GetConnectionTo(string waypointId)
        {
            return connections.Find(c => c.toWaypointId == waypointId);
        }
    }
}
