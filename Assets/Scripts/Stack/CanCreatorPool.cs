using System.Linq.Expressions;
using UnityEngine;

public class CanCreatorPool : MonoBehaviour
{
    [SerializeField]float timeSpawn;
    [SerializeField]
    float currentTime;
    [SerializeField] GameObject canPrefab;

    void Update()
    {
        currentTime += Time.deltaTime;

        if (currentTime > timeSpawn)
        {
            GameObject lata = CanPool.Instance.PopObject();
            lata.transform.position = Vector3.zero;
            lata.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
            lata.SetActive(true);
            currentTime = 0f;

        }
    }
}
