using UnityEngine;

public class CandeyDestroyer : MonoBehaviour
{
    public CandeyManager candeyManager;
    public int reward;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Candy"))
        {
            candeyManager.AddCandy(reward);
            Destroy(other.gameObject);
        }
    }
}
