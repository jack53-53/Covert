using UnityEngine;

public class NpcScript : MonoBehaviour
{
    public AudioClip Dialogo;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SoundFxManager.instance.PlaySoundClip(Dialogo, this.transform, GameManagerScript.instance.SoundFxVolume, 1f, 1f);
        }
    }
}
