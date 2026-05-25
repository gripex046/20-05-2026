using UnityEngine;
using UnityEngine.UI;

public class Coin : MonoBehaviour
{
    [SerializeField] private Text _coinsText;
    private int _coins;

    private void Awake()
    {
        _coins = PlayerPrefs.GetInt("Coins", 0);
        UpdateUI();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("CoinsTag"))
        {
            AddCoins(1);
            Destroy(other.gameObject);
        }
    }

    public void AddCoins(int amount)
    {
        _coins += amount;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (_coinsText != null)
            _coinsText.text = _coins.ToString();
    }
}
