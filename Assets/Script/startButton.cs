using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// ライブラリの追加
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class startButton : MonoBehaviour {	
    //　スタートボタンを押したら実行する
    public AudioClip sound;
    private AudioSource audioSource;

    private void Start()
    {
        // AudioSourceがなければ追加
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

	// StartGame関数 (Selectシーンへ遷移)
    public void StartGame() 
    {
        // コルーチンを開始し、音を鳴らしてからシーン遷移を遅延させる
        StartCoroutine(LoadSceneWithSound("Select"));
    }    

    // ステージ1へ遷移
    public void LoadStage1()
    {
        StartCoroutine(LoadSceneWithSound("Stage1"));
    }

    // ステージ2へ遷移
    public void LoadStage2()
    {
        StartCoroutine(LoadSceneWithSound("StageX"));
    }

    // ステージ3へ遷移
    public void LoadStage3()
    {
        StartCoroutine(LoadSceneWithSound("StageY"));
    }

    private IEnumerator LoadSceneWithSound(string sceneName)
    {
        if (sound != null)
        {
            // ここでAudioSource経由で鳴らす
            audioSource.clip = sound;
            audioSource.Play();

            // 音が再生し終わるまで待つ
            yield return new WaitForSeconds(0.2f);
        }

        SceneManager.LoadScene(sceneName);
    }
}
