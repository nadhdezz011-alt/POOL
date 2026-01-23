using UnityEngine;

public class CanCreator : MonoBehaviour
{
    [SerializeField] 
    float timeSpawn;
    [SerializeField]
    float currentTime;
    [SerializeField] GameObject canPrefab;
    
    void Update()
    {
        currentTime += Time.deltaTime;

        if (currentTime >= timeSpawn)
        {
            Instantiate(canPrefab);
            currentTime = 0f;

        }
    }
}
