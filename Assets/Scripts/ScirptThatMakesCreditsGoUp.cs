using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class ScirptThatMakesCreditsGoUp : MonoBehaviour
{
    public float Velocidade;
    public float TempoPraTerminar;
    public float TempoPraEsperar;

    private void Start()
    {
        UnityEngine.Cursor.lockState = CursorLockMode.None;
    }
    private void FixedUpdate()
    {
        RectTransform RT = this.gameObject.GetComponent<RectTransform>();
        if(TempoPraEsperar < 0)
        {
            RT.position = new Vector3(RT.position.x, RT.position.y + Velocidade, RT.position.z);
        }

        TempoPraTerminar -= Time.deltaTime;
        TempoPraEsperar -= Time.deltaTime;
        if (TempoPraTerminar <= 0)
        {
            SceneManager.LoadScene("MenuPrincipal");
        }
    }
}
