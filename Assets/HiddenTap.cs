using UnityEngine;

public class HiddenTap : MonoBehaviour
{
    [Header("Cheat Settings")]
    public int tapLimit = 5;
    public int rewardAmount = 50;
    public float timeWindow = 2f;

    private int tapCount = 0;
    private float countdown = 0f;
    public BallController ballController;
    void Update()
    {
        if (countdown > 0f)
            countdown -= Time.deltaTime;
        else
            tapCount = 0;

        if (Input.GetMouseButtonDown(0))
        {
            Vector2 tap = Camera.main.ScreenToViewportPoint(Input.mousePosition);

            if (tap.x < 0.2f && tap.y > 0.8f)
            {
                tapCount++;
                countdown = timeWindow;

                if (tapCount >= tapLimit)
                {
                    GiveReward();
                    tapCount = 0;
                }
            }
        }
    }

    void GiveReward()
    {
        ballController.coinCount += 1 ;
        //Debug.Log($"🎁 Hidden reward: +{rewardAmount} coins!");
    }
}
