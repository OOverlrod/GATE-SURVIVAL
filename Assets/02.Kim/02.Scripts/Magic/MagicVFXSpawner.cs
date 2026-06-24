using Seokmin;
using UnityEngine;

public class MagicVFXSpawner : MonoBehaviour
{
    [Header("지점 마법 SO 데이터")]
    [SerializeField] private MagicData currentMagicDataSO;

    [Header("이펙트 프리팹")]
    [SerializeField] private GameObject vfxPrefab;

    [SerializeField] private float destroyDelay;

    private GameObject currentVfx;

    private void Awake()
    {
        SyncDestroyDelay();
    }

    private void SyncDestroyDelay()
    {
        if (currentMagicDataSO != null)
        {
            destroyDelay = currentMagicDataSO.lifeTime;
        }
    }
    public void Play()
    {
        if (vfxPrefab == null) return;

        ClearCurrentVfx();

        currentVfx = Instantiate (vfxPrefab, transform.position, transform.rotation, transform);

        Destroy(currentVfx, destroyDelay);
    }
    private void ClearCurrentVfx()
    {
        if (currentVfx != null)
        {
            Destroy(currentVfx);
            currentVfx = null;
        }

        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }

    private void OnDisable()
    {
        ClearCurrentVfx();
        //if (currentVfx != null)
        //{
        //    Destroy(currentVfx);

        //    currentVfx = null;
        //}
    }
}