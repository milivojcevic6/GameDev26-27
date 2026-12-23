using UnityEngine;

// Rotates a crate and pulses its colour.
// Tutorial 3, fixed version. See solution/walkthrough.md, fix 1.
[RequireComponent(typeof(Renderer))]
public class Spinner : MonoBehaviour
{
    public float speed = 30f;

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static MaterialPropertyBlock block;

    Renderer rend;
    float phase;

    void Awake()
    {
        // Fix 1a: look the Renderer up once instead of every frame.
        rend = GetComponent<Renderer>();

        // Cache the per-object part of the colour so Update does no maths on transform.
        phase = transform.position.x * 0.01f;
    }

    void Update()
    {
        transform.Rotate(0f, speed * Time.deltaTime, 0f);

        float t = Mathf.PingPong(Time.time * 0.2f + phase, 1f);

        // Fix 1b: a MaterialPropertyBlock changes the colour without creating
        // a material instance per crate, so the SRP Batcher can still batch them.
        if (block == null) block = new MaterialPropertyBlock();
        rend.GetPropertyBlock(block);
        block.SetColor(BaseColorId, Color.Lerp(Color.white, new Color(1f, 0.8f, 0.55f), t));
        rend.SetPropertyBlock(block);

        // Fix 1c: the debugLabel string was rebuilt every frame on every crate.
        // It was never read anywhere, so it is gone.
    }
}
