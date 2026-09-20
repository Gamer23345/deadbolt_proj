using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] Camera camera;
    Vector3 pos = new Vector3();
    
    public void SetPosition(Vector3 newPos)
    {
        pos = newPos;
        camera.transform.position = pos;
    }

    public bool CastRay(Vector2 pos, out RaycastHit hit)
    {
        Ray clickRay = camera.ScreenPointToRay(pos);
        return Physics.Raycast(clickRay, out hit);
    }
}
