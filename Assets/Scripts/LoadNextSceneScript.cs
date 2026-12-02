using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadNextSceneScript : MonoBehaviour
{
    public TextMeshProUGUI Texto;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Texto.text = "LOADING...";
            playerscript PS = other.gameObject.GetComponent<playerscript>();
            GameManagerScript.instance.PistolMaxAmmoLast = PS._pistolMAX;
            GameManagerScript.instance.RifleMaxAmmoLast = PS._rifleMAX;
            GameManagerScript.instance.GranedaMaxAmmoLast = PS._granadaMAX;
            GameManagerScript.instance.RocketMaxAmmoLast = PS._rocketMAX;
            GameManagerScript.instance.DoideraMaxAmmoLast = PS._doideraMAX;
            GameManagerScript.instance.LastHP = PS.HP;
            GameManagerScript.instance.PistolMagLast = PS._pistolMAG;
            GameManagerScript.instance.LastHP = PS._rifleMAG;
            GameManagerScript.instance.LastHP = PS._rocketMAG;
            GameManagerScript.instance.LastHP = PS._granadaMAG;
            GameManagerScript.instance.LastHP = PS._doideraMAG;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}
