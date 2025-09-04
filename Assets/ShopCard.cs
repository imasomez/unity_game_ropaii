using UnityEngine;
using UnityEngine.UI;

public class ShopCard : MonoBehaviour
{
    [Header("Product Settings")]
    public string productId;

    [Header("UI Elements")]
    public Button buyButton;

    public float Add_Life = 0;

    private void Start()
    {
        if (buyButton != null)
        {
            buyButton.onClick.AddListener(OnBuyClicked);
        }
        else
        {
            Debug.LogWarning("Buy Button is not assigned on " + gameObject.name);
        }
    }

    private void OnBuyClicked()
    {
        if (PurchaseHandler.Instance != null)
        {
            PurchaseHandler.Instance.BuyProduct(productId , Add_Life);
        }
        else
        {
            Debug.LogError("PurchaseHandler is not ready.");
        }
    }
}
