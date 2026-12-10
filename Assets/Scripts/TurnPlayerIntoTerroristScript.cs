using UnityEngine;

public class TurnPlayerIntoTerroristScript : MonoBehaviour
{
    public AudioClip Narracao;
    public ScriptSairDeCasa SC;
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.GetComponent<playerscript>() != null)
        {
            SoundFxManager.instance.PlaySoundClip(Narracao, other.transform, GameManagerScript.instance.SoundFxVolume, 1f, 1f);
            SC.PdSair = true;
            Destroy(this.gameObject);
        }
    }
}
