using UnityEngine;
using UnityEngine.SceneManagement;

public class GoToEndingScript : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene("Creditos");
        }
    }
}
