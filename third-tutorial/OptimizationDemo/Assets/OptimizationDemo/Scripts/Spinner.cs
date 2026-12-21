using UnityEngine;

// Rotates a crate and pulses its colour.
// Tutorial 3: profile this script. Is it written the way it should be?
public class Spinner : MonoBehaviour
{
    public float speed = 30f;
    public string debugLabel;

    void Update()
    {
        Renderer rend = GetComponent<Renderer>();

        transform.Rotate(0f, speed * Time.deltaTime, 0f);

        float t = Mathf.PingPong(Time.time * 0.2f + transform.position.x * 0.01f, 1f);
        rend.material.color = Color.Lerp(Color.white, new Color(1f, 0.8f, 0.55f), t);

        debugLabel = "Crate " + name + " t=" + t.ToString("F2");
    }
}
