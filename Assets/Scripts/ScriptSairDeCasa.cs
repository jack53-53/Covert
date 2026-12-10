using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScriptSairDeCasa : MonoBehaviour
{
    public TextMeshProUGUI Texto;
    public bool PdSair;
    private void OnTriggerEnter(Collider other)
    {
        if(other.GetComponent<playerscript>() != null)
        {
            if (PdSair)
            {
                if (Texto != null)
                {
                    Texto.text = "LOADING...";
                }
                GameManagerScript.instance.LastScene = SceneManager.GetActiveScene().buildIndex;
                Debug.Log(GameManagerScript.instance.LastScene);
                SceneManager.LoadScene("EasterEgg");
                //SceneManager.LoadScene("Level1Torre");
            }

        }
    }
}
