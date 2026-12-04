using UnityEngine;

// =====================================================================
//  BlockSpawner  (rubric B3 - Instantiate / Destroy at runtime)
// ---------------------------------------------------------------------
//  Pushed your block into a corner where you can't get it out?
//  Press R: we Destroy the old block and Instantiate a fresh one
//  from the prefab at the spawn point. Classic puzzle "reset".
// =====================================================================
public class BlockSpawner : MonoBehaviour
{
    [SerializeField] private GameObject blockPrefab;   // the PushableBlock prefab
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private GameObject currentBlock;  // the block already in the level
    [SerializeField] private KeyCode respawnKey = KeyCode.R;

    private void Update()
    {
        if (!Input.GetKeyDown(respawnKey)) return;

        if (currentBlock != null)
            Destroy(currentBlock);

        currentBlock = Instantiate(blockPrefab, spawnPoint.position, spawnPoint.rotation);
        Debug.Log("Spawned a fresh block.");
    }
}
