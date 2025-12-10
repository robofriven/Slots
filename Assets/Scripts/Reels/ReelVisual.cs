using UnityEngine;

public class ReelVisual : MonoBehaviour
{
    [SerializeField] private float radius = 0.15f;
    [SerializeField] private Vector2 quadSize = new Vector2(0.048f, 0.048f);

    [Header("Quad Prefab (optional)")]
    [SerializeField] private GameObject quadPrefab;

    // Build visuals from the runtime reel model.
    public void BuildReelVisuals(ReelModel reel)
    {
        if (reel == null)
            throw new System.ArgumentNullException(nameof(reel));

        var strip = reel.strip;

        if (strip == null)
            throw new System.ArgumentNullException(nameof(strip), "Reel.Strip cannot be null");

        if (strip.Count == 0)
            throw new System.ArgumentException("ReelStrip cannot be empty", nameof(strip));


        // Remove previous visuals
        for (int i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);

        int quadCount = strip.Count;
        float angleStep = 360f / quadCount;
        float halfWidth = quadSize.x * 0.5f;

        for (int i = 0; i < quadCount; i++)
        {
            var symbol = strip[i];
            float angle = i * angleStep;
            float rad = angle * Mathf.Deg2Rad;

            // Circular position
            Vector3 pos = new Vector3(
                0f,
                Mathf.Sin(rad) * radius,
                Mathf.Cos(rad) * radius
            );

            GameObject quad;

            if (quadPrefab != null)
            {
                quad = Instantiate(quadPrefab, transform);

                // Apply symbol texture
                var renderer = quad.GetComponent<Renderer>();
                var mat = new Material(renderer.sharedMaterial);
                renderer.material = mat;
                mat.mainTexture = symbol.Texture;
            }
            else
            {
                quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                quad.transform.SetParent(transform, false);

                // Apply texture if the quad has a Renderer
                var renderer = quad.GetComponent<Renderer>();
                if (renderer != null)
                {
                    var mat = new Material(renderer.sharedMaterial);
                    renderer.material = mat;
                    mat.mainTexture = symbol.Texture;
                }
            }

            // Move into position
            quad.transform.localPosition = pos;

            // Orientation
            Vector3 outward = pos.normalized;
            Vector3 tangent = Vector3.Cross(outward, Vector3.right).normalized;
            quad.transform.localRotation = Quaternion.LookRotation(-outward, tangent);

            // Slight outward offset so the quad surface sits correctly
            quad.transform.localPosition += outward * halfWidth;

            // Size
            quad.transform.localScale = new Vector3(quadSize.x, quadSize.y, 1f);
        }
    }
}
