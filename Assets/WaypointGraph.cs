using System.Collections.Generic;
using UnityEngine;

namespace WaypointNameSpace
{
    [System.Serializable]
    public class WaypointConnection
    {
        public string toWaypointId;
        public float cost;
        public Vector3 direction;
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
    }
}
