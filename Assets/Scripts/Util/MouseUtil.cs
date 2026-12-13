using UnityEngine;

public static class MouseUtil
{
    private static Camera cachedCamera;

    // Unity's == null is true once the old camera is destroyed by a scene reload,
    // so this re-fetches Camera.main instead of holding on to a dead reference.
    private static Camera MainCamera
    {
        get
        {
            if (cachedCamera == null) cachedCamera = Camera.main;
            return cachedCamera;
        }
    }

    public static Vector3 GetMousePositionInWorldSpace(float zValue = 0f)
    {
        Camera camera = MainCamera;
        if (camera == null) return Vector3.zero;

        Plane dragPlane = new(camera.transform.forward, new Vector3(0, 0, zValue));
        Ray ray = camera.ScreenPointToRay(Input.mousePosition);
        return dragPlane.Raycast(ray, out float distance) ? ray.GetPoint(distance) : Vector3.zero;
    }
}
