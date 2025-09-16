using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public PlayerManager playerManager;   // 플레이어 관리
    // 이후: FlagManager, QuestManager, InventoryManager 등도 여기서 참조 가능

    private void Awake()
    {
        // 싱글톤 설정
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // 씬 이동해도 유지
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 초기화
        if (playerManager == null) playerManager = new PlayerManager();
    }
}
