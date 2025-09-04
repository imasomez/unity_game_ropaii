using System.Threading.Tasks;
using Bazaar.Data;
using Bazaar.Poolakey;
using Bazaar.Poolakey.Data;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;  // اضافه کن

public class PurchaseHandler : MonoBehaviour
{
    [SerializeField] private string appKey = "";
    private Payment _payment;

    public static PurchaseHandler Instance { get; private set; }

    [Header("UI Elements")]
    public GameObject result_panel;
    public TextMeshProUGUI messageText;  // این رو در inspector وصل کن

    private async void Start()
    {
        Instance = this;  // فراموش نکن که اینو اضافه کنی
        bool connected = await Init();
        ShowMessage("Connection to Bazaar: " + (connected ? "Successful" : "Failed"));

    }

    private async Task<bool> Init()
    {
        var securityCheck = SecurityCheck.Enable(appKey);
        var paymentConfiguration = new PaymentConfiguration(securityCheck);
        _payment = new Payment(paymentConfiguration);

        var result = await _payment.Connect();
        return result.status == Status.Success;
    }

    public async void BuyProduct(string productId , float Life_Count)
    {
        var result = await _payment.Purchase(productId);

        if (result.status == Status.Success)
        {
            Debug.Log("Purchase successful. Purchase ID: " + result.data.purchaseToken);


            var consumeResult = await _payment.Consume(result.data.purchaseToken);

            if (consumeResult.status == Status.Success)
            {
                ShowMessage("consumeResult is successful ");
                // خرید موفق
                GameManager.Instance.OnLifePurchased();



                PlayerPrefs.SetFloat("PurchaseLifes", Life_Count);

                // حالا برگرد به بازی
                GameManager.Instance.ReturnToGame();
            }
            else
            {
                ShowMessage("consumeResult is not successful ");
            }
        }
        else
        {
            ShowMessage("Purchase failed. Status: " + result.status);

        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("Menu");
        }
    }

    private void OnApplicationQuit()
    {
        _payment?.Disconnect();
    }

    private void ShowMessage(string msg)
    {
        if (messageText != null)
        {
            result_panel.SetActive(true);
            messageText.text = msg;
        }
        else
        {
            Debug.LogWarning("messageText is not assigned!");
        }
    }


    public void GO_Back ()
    {
        SceneManager.LoadScene("Menu");
    }
}
