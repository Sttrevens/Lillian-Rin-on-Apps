using UnityEngine;

public class AnimateMaterial : MonoBehaviour
{
    public float speed = 1.0f;
    public float maxOffset = 0.6f;
    public float minOffset = -0.4f;
    private Material material;
    private float currentOffset;

    // Start is called before the first frame update
    void Start()
    {
        // Get the material of the object
        material = GetComponent<Renderer>().material;

        // Initialize currentOffset to maxOffset
        currentOffset = maxOffset;
    }

    // Update is called once per frame
    void Update()
    {
        // Calculate the new offset
        currentOffset -= Time.deltaTime * speed;

        // Reset the offset if it's less than minOffset
        if (currentOffset < minOffset)
        {
            currentOffset = maxOffset;
        }

        // Apply the offset to the material's main texture
        material.SetTextureOffset("_MainTex", new Vector2(0, currentOffset));
    }
}
