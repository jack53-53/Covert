using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadNextSceneScript : MonoBehaviour
{
    public TextMeshProUGUI Texto;
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("BATI");
        if (other.gameObject.CompareTag("Player"))
        {
            //Texto = other.gameObject.GetComponent<TextMeshProUGUI>();
            Texto.text = "LOADING...";
            playerscript PS = other.gameObject.GetComponent<playerscript>();
            GameManagerScript.instance.PistolMaxAmmoLast = PS._pistolMAX;
            GameManagerScript.instance.RifleMaxAmmoLast = PS._rifleMAX;
            GameManagerScript.instance.GranedaMaxAmmoLast = PS._granadaMAX;
            GameManagerScript.instance.RocketMaxAmmoLast = PS._rocketMAX;
            GameManagerScript.instance.DoideraMaxAmmoLast = PS._doideraMAX;
            GameManagerScript.instance.LastHP = PS.HP;
            GameManagerScript.instance.PistolMagLast = PS._pistolMAG;
            GameManagerScript.instance.RifleMagLast = PS._rifleMAG;
            GameManagerScript.instance.RocketMagLast = PS._rocketMAG;
            GameManagerScript.instance.GranedaMagLast = PS._granadaMAG;
            GameManagerScript.instance.DoideraMagLast = PS._doideraMAG;
            GameManagerScript.instance.lastTorch = PS.Lanterna.activeSelf;
            GameManagerScript.instance.LastScene = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene("EasterEgg");
            //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}
