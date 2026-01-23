using UnityEngine;

public class CanReturner : MonoBehaviour
{
    [SerializeField] float destroyTime = 4f;
    [SerializeField] float currentTime;

    void Update()
    {
        currentTime += Time.deltaTime;
        if (currentTime > destroyTime)
        {
            currentTime = 0f;
            CanPool.Instance.PushObject(gameObject);
        }
    }
}
