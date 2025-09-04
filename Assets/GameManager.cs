using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class PlayerData
{
    public int score;
    public Vector3 position;
    public bool boughtLife;
}


public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public PlayerData playerData = new PlayerData();


    public bool Check_the_player_prfes = false;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // حفظ در بین صحنه‌ها
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void OnPlayerDeath(int currentScore, Vector3 currentPosition)
    {
        playerData.score = currentScore;
        playerData.position = currentPosition;
        playerData.boughtLife = false; // اول فرض کن جون نخریدیم

        // برو به شاپ
        SceneManager.LoadScene("Shop");
    }

    public void OnLifePurchased()
    {
        playerData.boughtLife = true;
    }

    public void ReturnToGame()
    {
        if (playerData.boughtLife)
        {
            // بارگذاری مجدد صحنه بازی یا برگشت به بازی
            SceneManager.LoadScene("Game");
        }
    }
}
