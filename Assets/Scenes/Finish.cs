using UnityEngine;

public class Finish : MonoBehaviour
{
    [SerializeField] private GameObject finishPanel;
    [SerializeField] private GameObject deactivateText;
    [SerializeField] private GameObject deactivateText1;
    [SerializeField] private GameObject deactivateText2;
    [SerializeField] private GameObject BlockChar;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            finishPanel.SetActive(true);
            deactivateText.SetActive(false);
            deactivateText1.SetActive(false);
            deactivateText2.SetActive(false);
            BlockChar.SetActive(true);
        }
    }
}
