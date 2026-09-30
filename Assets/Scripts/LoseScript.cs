using UnityEngine;

public class LoseScript : MonoBehaviour
{
    [SerializeField] private GameObject loseText;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            loseText.SetActive(true);
            Time.timeScale = 0.0f;
        }
    }
}
