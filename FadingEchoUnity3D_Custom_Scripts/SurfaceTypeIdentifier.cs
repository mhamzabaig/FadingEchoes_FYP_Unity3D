using UnityEngine;

public enum SurfaceType
{
    Grass,
    Mud,
    Water,
    IronFloor,
    WoodenFloor
}

public class SurfaceTypeIdentifier : MonoBehaviour
{
    public SurfaceType surfaceType;
}
