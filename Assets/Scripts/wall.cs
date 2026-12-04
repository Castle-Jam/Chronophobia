using UnityEngine;

public class wall : MonoBehaviour
{
    [SerializeField] private int requiredCollectable = 2;
    private int collected;

    public void AddCollected()
    {
        collected++;

        if(collected >= requiredCollectable)
        {
            gameObject.SetActive(false);
        }
    }

}
