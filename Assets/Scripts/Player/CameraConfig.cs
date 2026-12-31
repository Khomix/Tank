using UnityEngine;

/// <summary>All settings for the third-person follow camera.</summary>
[CreateAssetMenu(fileName = "CameraConfig", menuName = "Tank/Configs/Camera")]
public class CameraConfig : ScriptableObject
{
    [Header("Third-person position")]
    public Vector3 offset = new Vector3(0f, 8f, -12f);
    public float lookHeight = 1f;
    public bool followRotation = true;

    [Header("Test controls")]
    public bool allowOrbitAndZoom = true;
    public float orbitSensitivity = 0.25f;
    public float zoomSensitivity = 1.5f;
    public float minDistance = 5f;
    public float maxDistance = 30f;
    public float minPitch = 8f;
    public float maxPitch = 75f;
}
