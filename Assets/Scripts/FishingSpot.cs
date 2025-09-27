using UnityEngine;

public class FishingSpot : MonoBehaviour
{
    [Header("Fishing Spot Settings")]
    public string spotName = "Peaceful Pond";
    public float fishingDuration = 3f;
    
    private void Start()
    {
        gameObject.layer = LayerMask.NameToLayer("FishingSpots");
    }
}
