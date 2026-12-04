using Player;
using UnityEngine;

namespace SceneManagment
{
    // Put this on a GameObject with Collider2D at the end of a level.
    // When a player touches it, the next scene in the build list loads.
    // geilon
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class LevelExit : MonoBehaviour
    {
        private bool _triggered;

        private void Awake()
        {
            // The player moves without a Rigidbody2D, so the exit needs one
            GetComponent<Collider2D>().isTrigger = true;
            GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_triggered || other.GetComponent<PlayerMovement>() == null) return;
            _triggered = true;
            SceneLoader.LoadNext();
        }
    }
}
