using UnityEngine;

public class CameraViewport : MonoBehaviour
{
    float targetAspect = 16.0f / 9.0f;
    private int previousWidth;
    private int previousHeight;
    void Start()
    {
        UpdateAspectRatio();
    }

    void Update() 
    {
        if (Screen.width != previousWidth || Screen.height != previousHeight)
        {
            UpdateAspectRatio();
        }
    }

    void UpdateAspectRatio()
    {
        previousWidth = Screen.width;
        previousHeight = Screen.height;
        
        float windowAspect = 
            (float)Screen.width / (float)Screen.height;
        
        float scaleHeight = windowAspect / targetAspect;
        
        Camera camera = GetComponent<Camera>();

        if (scaleHeight < 1.0f)
        {
            Rect rect = camera.rect;

            rect.width = 1.0f;
            rect.height = scaleHeight;
            rect.x = 0;
            rect.y = (1.0f - scaleHeight) / 2.0f;

            camera.rect = rect;
        }
        else
        {
            float scaleWidth = 1.0f / scaleHeight;

            Rect rect = camera.rect;

            rect.width = scaleWidth;
            rect.height = 1.0f;
            rect.x = (1.0f - scaleWidth) / 2.0f;
            rect.y = 0;

            camera.rect = rect;
        }
    }

}
