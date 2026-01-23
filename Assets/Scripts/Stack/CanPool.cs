using UnityEngine;
using System.Collections.Generic;
public class CanPool : MonoBehaviour
{
    public static CanPool Instance;
    
    [SerializeField]  GameObject Prefab;

    [SerializeField] int maxElements;

    Stack<GameObject> pool = new Stack<GameObject>();



    void Awake()
    {
        if (CanPool.Instance == null)
        {
            CanPool.Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        

        for ( int i = 0; i < maxElements; i++)
        { 
            GameObject can = Instantiate(Prefab);
            can.SetActive(false);
            pool.Push(can);
            //para colocar las latas y que no se vean al inicio del juego
        }
    }

    public GameObject PopObject() 
    {
        GameObject objectToReturn = null;
        if (pool.Count != 0)
        {
            objectToReturn = pool.Pop();
        }
        else
        {
            objectToReturn = Instantiate(Prefab);
            objectToReturn.SetActive(false);
        }

        return objectToReturn;
    }
    //si hay objetos en el pool los usa, si no crea objetos nuevos

    public void PushObject(GameObject obj)
    {
        obj.SetActive(false);
        pool.Push(obj);

    }
    //para meter las latas en el pool

}
