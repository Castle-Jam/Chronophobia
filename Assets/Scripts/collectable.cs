using UnityEditor.AssetImporters;
using UnityEngine;
using UnityEngine.Events;

public class collectable : MonoBehaviour
{
    [SerializeField] private UnityEvent onCollected;

    private bool collected;

    public void Collect(GameObject player)
    {
        
        collected = true;
        onCollected.Invoke();
        Destroy(gameObject);
    }
}
