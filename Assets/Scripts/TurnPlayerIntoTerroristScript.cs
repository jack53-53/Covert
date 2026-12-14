using System.Collections;
using TMPro;
using UnityEngine;

public class TurnPlayerIntoTerroristScript : MonoBehaviour
{
    public AudioClip Narracao;
    public ScriptSairDeCasa SC;
    public TextMeshProUGUI wheretoWriteTheSHit;
    public float CoolDownEntreLetras;
    private string TEXTO = "Identifying... Identification complete. Welcome. You have three reminders set for today. Reminder number one: it has been 3 days since you were fired. Reminder number two: The world you know is manipulated by corporation and politics, fake news are an issue and security is an illusion for control. Reminder number three: Destroy the fake news machine and save the town people from him. New destination unlocked. Go to WORKPLACE. Please head out to the main door quickly, remember the manual and to press 'C' to use your suit increased cognitivity habilities, press 'F' to toggle your flashlight, have a very bad day.";
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.GetComponent<playerscript>() != null)
        {
            SoundFxManager.instance.PlaySoundClip(Narracao, other.transform, GameManagerScript.instance.SoundFxVolume, 1f, 1f);
            SC.PdSair = true;
            playerscript ps = other.gameObject.GetComponent<playerscript>();
            AudioSource AS = other.gameObject.GetComponent<AudioSource>();
            AS.Stop();
            ps.StartCoroutine(ps.Escreve(TEXTO, CoolDownEntreLetras));
            Destroy(this.gameObject);
        }
    }
}
