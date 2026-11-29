using UnityEngine;

public class Rotating : MonoBehaviour
{

    public Transform floatingImage;                                                         // Image above box
    public float spinSpeed = 25f;
    [Min(0f)] public float floatHeight = 0.15f;                                             // Float height
    [Min(0f)] public float floatSpeed = 1.5f;

    private Vector3 imageStartPosition;                                                     // Image start position
    private float animationTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (floatingImage != null) imageStartPosition = floatingImage.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        if (floatingImage == null) return;                                                  // Cancel out if image isn't there

        animationTime += Time.deltaTime;                                                    // Use delta time
        floatingImage.localPosition = imageStartPosition +
            Vector3.up * Mathf.Sin(animationTime * floatSpeed) * floatHeight;               // Calculate floating pace
        floatingImage.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
    }
}
