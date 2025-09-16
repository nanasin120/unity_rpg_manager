using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneManagerCustom : MonoBehaviour
{
    public static SceneManagerCustom instance;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    [Header("Loading UI")]
    public GameObject loadingPanel;
    public Slider progressBar;

    [Header("Player Start Position")]
    public Transform defaultStartPos;

    // 씬 로딩
    public void LoadScene(string sceneName, Vector3? startPos = null)
    {
        StartCoroutine(LoadSceneCoroutine(sceneName, startPos));
    }

    private IEnumerator LoadSceneCoroutine(string sceneName, Vector3? startPos)
    {
        loadingPanel.SetActive(true);

        AsyncOperation operation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            if(progressBar != null)
                progressBar.value = progress;

            // 씬 로딩 완료 시
            if (operation.progress >= 0.9f)
            {
                operation.allowSceneActivation = true;
            }

            yield return null;
        }

        loadingPanel.SetActive(false);

        // 플레이어 위치 초기화
        if(PlayerManager.instance != null)
        {
            if(startPos.HasValue)
                PlayerManager.instance.transform.position = startPos.Value;
            else if(defaultStartPos != null)
                PlayerManager.instance.transform.position = defaultStartPos.position;
        }

        // 씬 로딩 후 초기화 이벤트
        OnSceneLoaded();
    }

    private void OnSceneLoaded()
    {
        // BGM 자동 재생 예시
        if(AudioManager.instance != null)
        {
            // 씬 이름에 따라 BGM 선택
            switch(SceneManager.GetActiveScene().name)
            {
                case "Town":
                    AudioManager.instance.PlayBGM("TownTheme");
                    break;
                case "Forest":
                    AudioManager.instance.PlayBGM("ForestTheme");
                    break;
            }
        }

        // 필요하면 FlagManager, QuestManager 초기화 등 추가
        Debug.Log($"Scene '{SceneManager.GetActiveScene().name}' loaded.");
    }

    // 현재 씬 재시작
    public void ReloadScene()
    {
        LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}
