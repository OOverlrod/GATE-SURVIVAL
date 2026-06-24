using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class MagicPoolManager : MonoBehaviour
{
    public static MagicPoolManager Instance { get; private set; }

    private Dictionary<GameObject, Queue<GameObject>> poolDictionary = new();

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public GameObject GetMagic(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(prefab))
        {
            poolDictionary[prefab] = new Queue<GameObject>();
        }

        GameObject magicObj;

        if (poolDictionary[prefab].Count > 0)
        {
            magicObj = poolDictionary[prefab].Dequeue();
            magicObj.transform.SetParent(transform); // 추가 스크립트
            magicObj.transform.SetPositionAndRotation(position, rotation);
            magicObj.SetActive(true);
        }
        else
        {
            magicObj = Instantiate(prefab, position, rotation, transform);
        }

        return magicObj;
    }

    public void ReturnMagic(GameObject prefab, GameObject magicObj)
    {
        magicObj.SetActive(false);
        poolDictionary[prefab].Enqueue(magicObj);
    }

    public void ReturnMagicDelay(GameObject prefab, GameObject magicObj, float delay)
    {
        StartCoroutine(ReturnMagicDelayRoutine(prefab, magicObj));
    }

    private IEnumerator ReturnMagicDelayRoutine(GameObject prefab, GameObject magicObj)
    {
        yield return new WaitForSeconds(0.01f);

        ReturnMagic(prefab, magicObj);
    }
}