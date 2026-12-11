using UnityEngine;

public class TargetingReticle : MonoBehaviour
{
    public GameObject handle;

    // Update is called once per frame
    void Update()
    {
        if (!handle) return;

        handle.SetActive(PlayerHandZone.NextCard != null);

        if (handle.activeSelf)
            transform.position = RayCastPoint();
    }

    Vector3 RayCastPoint()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if(Physics.Raycast(ray, out RaycastHit hit))
        {
            return hit.point;
        }

        return transform.position;
    }
}
