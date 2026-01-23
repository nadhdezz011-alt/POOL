using UnityEngine;

public class CanDestroy : MonoBehaviour
{
   [SerializeField] float destroyTime = 4f;
    
    
    void Update()
    {
        destroyTime -= Time.deltaTime;
        if (destroyTime <= 0f)
        {
            Destroy(gameObject);
        }
    }
}
