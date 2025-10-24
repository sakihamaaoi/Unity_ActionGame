using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    public GameObject heartPrefab;        // ハート1個分のプレハブ
    public Transform heartContainer;      // ハートを並べる親オブジェクト（HeartPanel）
    public Sprite fullHeart;              // 満タンハート画像
    public Sprite emptyHeart;             // 空のハート画像
    public HealthManager healthManager;   // 体力を管理するスクリプト

    private Image[] hearts;

    void Start()
    {
        // 初期化：現在の最大体力ぶんのハートを生成
        hearts = new Image[healthManager.maxHealth];

        for (int i = 0; i < healthManager.maxHealth; i++)
        {
            GameObject heartObj = Instantiate(heartPrefab, heartContainer);
            hearts[i] = heartObj.GetComponent<Image>();
        }

        UpdateHearts();
    }

    void Update()
    {
        UpdateHearts();
    }

    void UpdateHearts()
    {
        int currentHealth = healthManager.GetCurrentHealth();

        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < currentHealth)
                hearts[i].sprite = fullHeart;
            else
                hearts[i].sprite = emptyHeart;
        }
    }
}
