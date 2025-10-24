using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    public bool enableAutoDestroy = true;       // 自動破壊するかどうか
    public float destroyAfterSeconds = 5f;      // 破壊までの秒数

    void Start()
    {
        if (enableAutoDestroy)
        {
            Destroy(gameObject, destroyAfterSeconds);
        }
    }
    
}
