using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager instance;

    public string playerName = "Hero";
    public Vector2 position = Vector2.zero;
    public Vector2 moveDirection = Vector2.zero;
    public int level = 1;
    public int exp = 0;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // 씬 전환 시 유지
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void MoveTo(Vector2 newPos)
    {
        position = newPos;
        Debug.Log($"Player moved to {position}");
    }

    public void AddExp(int amount)
    {
        exp += amount;
        Debug.Log($"Gained {amount} EXP. Total EXP: {exp}");

        if (exp >= 100)
        {
            level++;
            exp = 0;
            Debug.Log($"Level Up! Now level {level}");
        }
    }
}


