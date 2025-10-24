using System.Collections;         
using UnityEngine;
using UnityEngine.SceneManagement; // シーン切り替えに必要

public class GameManager : MonoBehaviour
{
    // Inspectorから割り当てるUIパネル
    public GameObject gameOverPanel;

    // ゲームクリア用UIパネル
    public GameObject gameClearPanel; 


    public AudioClip sound;

    private AudioSource audioSource;

    // ゲーム開始時のシーン（ホーム画面）の名前をInspectorで設定
    public string homeSceneName = "Start"; 

    [Header("Next Stage Settings")]
    public string nextStageName; // 次のステージのシーン名 (Inspectorで設定)

    void Start()
    { 
        // AudioSourceを取得 or 追加
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // ゲーム開始時にパネルを非表示にする
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        if (gameClearPanel != null)
        {
            gameClearPanel.SetActive(false);
        }
    }

// ★ 死亡時に呼ばれるゲームオーバー処理 ★
    public void ShowGameOver()
    {
        // 1. ゲームオーバーパネルを表示
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        // 2. ゲームの一時停止
        Time.timeScale = 0f;
    }

    public void ShowGameClear()
    {
        // 1. ゲームクリアパネルを表示
        if (gameClearPanel != null)
        {
            gameClearPanel.SetActive(true);
        }

        // 2. ゲームの一時停止
        Time.timeScale = 0f;
    }
    
    // もう一度ボタン 
    public void RestartGame()
    {
        StartCoroutine(WithSoundAndAction(() =>
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }));
    }

    // ホームへ戻るボタン
    public void GoToHome()
    {
        StartCoroutine(WithSoundAndAction(() =>
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(homeSceneName);
        }));
    }

    // 次のステージへ進むボタン 
    public void GoToNextStage()
    {
        StartCoroutine(WithSoundAndAction(() =>
        {
            Time.timeScale = 1f;
            if (!string.IsNullOrEmpty(nextStageName))
                SceneManager.LoadScene(nextStageName);
            else
                Debug.LogError("Next stage name is not set in the Inspector!");
        }));
    }

    // 音を鳴らしてからアクション実行
    private IEnumerator WithSoundAndAction(System.Action afterSound)
    {
        if (sound != null)
        {
            audioSource.clip = sound;
            audioSource.Play();
            yield return new WaitForSecondsRealtime(0.2f); // ← 修正！
        }
        afterSound?.Invoke();
    }
}