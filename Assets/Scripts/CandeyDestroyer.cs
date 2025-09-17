using UnityEngine;

public class CandeyDestroyer : MonoBehaviour
{
    public CandeyManager candeyManager;
    public int reward;
    public GameObject effectPrefab;
    public Vector3 effectRotation;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Candy"))
        {
            candeyManager.AddCandy(reward);
            Destroy(other.gameObject);
            if (effectPrefab != null)
            {
                Instantiate(effectPrefab,other.transform.position,Quaternion.Euler(effectRotation));
            }
        }
    }
}
