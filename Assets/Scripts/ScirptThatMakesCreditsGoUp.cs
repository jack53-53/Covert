using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class ScirptThatMakesCreditsGoUp : MonoBehaviour
{
    public float Velocidade;
    public float TempoPraTerminar;
    public float TempoPraEsperar;
    public float TempoPraEsperar2;
    public AudioSource OST;
    public AudioClip TrilhaSonora;
    private bool JaCarregouMenu = false;
    public GameObject Logo;
    public string texto = "\r\r\n\r\n\r\n\r\n\r\n\r\n\r\n\r\n\r\n\r\n\r\n\r\nA GAME BY\r\n\r\n\r\n\r\n\r\n\r\nFELLIPE MARTINS\r\nGame Designer\r\nGame Director\r\nProgramming\r\nMusic & Sound Design\r\nLevel Design\r\n\r\nPEDRO MARTINS\r\n3D Modeling\r\nAnimation\r\nVoice Acting\r\nMusic & Sound Design\r\n\r\nJAMILA MENDES\r\nNarrative & Storytelling\r\nGraphic Design\r\nMusic & Sound Design\r\nVoice Acting\r\n\r\nVITÓRIA MOTORNYUK\r\nUI/UX\r\nTexture Artist\r\nArt Lead\r\nGraphic Design\r\n\r\nCATARINA COSTA\r\nArt\r\nConcept Artist\r\nPoster\r\nLevel Design\r\n\r\n\r\n\r\n\r\n\r\nSpecial thanks to:\r\n\r\nTomás Oliveira\r\nTomás Celestino\r\nAlváro Jesus\r\nSamuel Castro\r\nRicardo Ulici\r\nIsabel Barata\r\nHelena Loureiro\r\nJoana Cunha\r\nRodrigo Alexandre Martins Neto\r\nRicardo Valentin Ulici\r\nDarya S\r\nAndre Menezes\r\n\r\n\r\n\r\n\r\n\r\n\r\n\r\n\r\n\r\n...And You!";

    private void Start()
    {
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        
    }
    private void Update()
    {
        RectTransform RT = this.gameObject.GetComponent<RectTransform>();
        if (TempoPraEsperar < 0)
        {
            TextMeshProUGUI hugu = this.gameObject.GetComponent<TextMeshProUGUI>();
            if (hugu.text != texto)
            {
                Logo.SetActive(true);
                OST.clip = TrilhaSonora;
                OST.loop = true;
                hugu.text = texto;
            }
            if (TempoPraEsperar2 < 0)
            {
                if (OST.enabled && OST.gameObject.activeInHierarchy && !OST.isPlaying)
                {
                    OST.Play();
                }
                RT.position = new Vector3(RT.position.x, RT.position.y + Velocidade * Time.deltaTime, RT.position.z);
            }
        }

        TempoPraTerminar -= Time.deltaTime;
        TempoPraEsperar -= Time.deltaTime;
        TempoPraEsperar2 -= Time.deltaTime;
    
        if (TempoPraTerminar <= 0 && !JaCarregouMenu)
        {
            JaCarregouMenu = true;
            SceneManager.LoadScene("MenuPrincipal");
        }
    }
}
