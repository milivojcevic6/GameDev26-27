using Unity.Cinemachine;
using UnityEngine;

// =====================================================================
//  CameraZone  (rubric B2 - second Cinemachine camera with a blend)
// ---------------------------------------------------------------------
//  A trigger volume. While the player is inside, we raise the priority
//  of a second Cinemachine Camera. The CinemachineBrain on the Main
//  Camera notices the higher priority and BLENDS to it (Default Blend
//  on the Brain decides how long). Walk out -> it blends back.
//
//  That's it: no camera math, just priorities.
// =====================================================================
[RequireComponent(typeof(Collider))]
public class CameraZone : MonoBehaviour
{
    [SerializeField] private CinemachineCamera zoneCamera;
    [SerializeField] private int activePriority = 20;   // higher than the follow cam (10)
    [SerializeField] private int idlePriority = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) zoneCamera.Priority = activePriority;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) zoneCamera.Priority = idlePriority;
    }
}
