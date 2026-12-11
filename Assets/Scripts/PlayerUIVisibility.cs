using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PlayerUIVisibility : MonoBehaviour
{
    public Canvas playerCanvas;

    void Update()
    {
        bool illuminated = false;

        GameObject[] bullets =
            GameObject.FindGameObjectsWithTag("Bullet");

        foreach (GameObject bullet in bullets)
        {
            Light2D bulletLight =
                bullet.GetComponentInChildren<Light2D>();

            if (bulletLight == null || !bulletLight.isActiveAndEnabled)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                bulletLight.transform.position
            );

            if (distance <= bulletLight.pointLightOuterRadius)
            {
                illuminated = true;
                break;
            }
        }

        playerCanvas.enabled = illuminated;
    }
}