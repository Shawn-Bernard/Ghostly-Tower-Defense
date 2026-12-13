using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Waypoint Event", menuName = "Events/Waypoint Event")]
public class WaypointEvent : ScriptableObject
{
    public Func<int, Vector2> onGetWaypoint;

    /// <summary>
    /// Ghost will raise this event with their current index and will return a value/vector2
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public Vector2 GetWaypoint(int index) => onGetWaypoint?.Invoke(index) ?? Vector2.zero;
}
