using UnityEngine;
using UnityEngine.UI;

public class CameraLockButtonColor : MonoBehaviour
{
    public Color unlockedColor = Color.lawnGreen;
    public Color lockedColor = Color.indianRed;

    public Image image;

    // Update is called once per frame
    void Update()
    {
        if (!image) return;

        image.color = CameraController.CamLock ? lockedColor : unlockedColor;
    }
}
