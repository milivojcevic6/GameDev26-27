using System.Collections.Generic;
using UnityEngine;

// =====================================================================
//  PressurePlate  (rubric M4)
// ---------------------------------------------------------------------
//  The plate's collider is a TRIGGER: things pass through it, but Unity
//  tells us when they enter / leave. Remember: at least one of the two
//  objects needs a Rigidbody or these events never fire (our blocks
//  have one, so we're fine).
//
//  Only objects tagged "Pushable" count - standing on it yourself
//  does nothing. You have to bring a block!
// =====================================================================
public class PressurePlate : MonoBehaviour
{
    [SerializeField] private string blockTag = "Pushable";
    [SerializeField] private Color idleColor = new Color(0.6f, 0.15f, 0.15f);
    [SerializeField] private Color pressedColor = new Color(0.2f, 0.8f, 0.2f);

    // Other scripts can READ this, but only the plate itself can change it.
    public bool IsPressed { get; private set; }

    // We remember WHICH blocks are on the plate, not just "yes/no".
    // Two blocks on the plate, one leaves -> still pressed.
    private readonly List<Collider> blocksOnPlate = new List<Collider>();
    private Renderer rend;

    private void Awake()
    {
        rend = GetComponent<Renderer>();
        UpdateColor();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(blockTag) && !blocksOnPlate.Contains(other))
            blocksOnPlate.Add(other);
    }

    private void OnTriggerExit(Collider other)
    {
        blocksOnPlate.Remove(other);
    }

    private void Update()
    {
        // GOTCHA we hit while testing: if a block is DESTROYED while sitting
        // on the plate (press R to respawn), Unity never calls OnTriggerExit!
        // The plate would stay pressed forever. So every frame we throw out
        // blocks that no longer exist ("== null" is true for destroyed objects).
        blocksOnPlate.RemoveAll(block => block == null || !block.gameObject.activeInHierarchy);

        bool pressed = blocksOnPlate.Count > 0;
        if (pressed != IsPressed)
        {
            IsPressed = pressed;
            UpdateColor();
        }
    }

    private void UpdateColor()
    {
        // .material makes a per-object copy, so each plate can have its own colour.
        if (rend != null)
            rend.material.color = IsPressed ? pressedColor : idleColor;
    }
}
