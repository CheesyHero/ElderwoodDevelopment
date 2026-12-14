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

        if (!Physics.Raycast(ray, out RaycastHit hit))
            return transform.position;

        if (!PlayerHandZone.NextCard)
            return hit.point;

        switch (PlayerHandZone.NextCard.lastCommand.targetType)
        {
            case E_CommandTargetType.TargetActiveUnit:
                if (hit.transform.TryGetComponent<HexWalker>(out var walker))
                    return walker.transform.position;
                break;

            case E_CommandTargetType.targetTile:
                if (hit.transform.TryGetComponent<HexTile>(out var tile))
                    return tile.WalkPoint;
                break;

            case E_CommandTargetType.targetBase:
                if (hit.transform.TryGetComponent<TeamBase>(out var teamBase))
                    return teamBase.WalkPoint;
                break;
        }

        return hit.point;
    }
}
