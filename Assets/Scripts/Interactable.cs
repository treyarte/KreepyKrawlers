using System;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] private float interactionRange = 2f;
    [SerializeField] private string interactionText = "Interact";

    public event EventHandler onIntact;
    public event EventHandler onPlayerInRange;
    public event EventHandler onPlayerOutOfRange;

    private bool isPlayerInRange = false;

    public void Interact()
    {
        onIntact?.Invoke(this, EventArgs.Empty);
    }

    public bool IsPlayerInRange(Vector3 playerPos)
    {
        float distance = Vector3.Distance(transform.position, playerPos);
        return distance <= interactionRange;
    }
    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }

}
