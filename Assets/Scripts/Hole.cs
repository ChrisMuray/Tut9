using UnityEngine;

public class Hole : MonoBehaviour
{
    public bool occupied;

    [SerializeField] private SpriteRenderer occupiedImage;


    private void Awake()
    {
        occupiedImage.enabled = false;
    }

    public void SetOccupied(bool occ)
    {
        occupied = occ;
        occupiedImage.enabled = occupied;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Hide hide))
        {
            hide.HideInHole(this);
        }
    }
}
