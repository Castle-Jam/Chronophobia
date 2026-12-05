using UnityEngine;
using UnityEngine.Tilemaps;

namespace Player
{
  public class BreakableFloorCheckers : MonoBehaviour
  {
    void OnTriggerEnter2D(Collider2D other)
    {
      if (!other.gameObject.CompareTag("B")) return;
      other.gameObject.GetComponent<TilemapRenderer>().enabled = false;
      other.gameObject.GetComponent<TilemapCollider2D>().enabled = false;
      Destroy(other.gameObject.GetComponent<Rigidbody2D>());
    }
  }
}