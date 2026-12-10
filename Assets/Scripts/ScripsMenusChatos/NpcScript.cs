using UnityEngine;

public class NpcScript : MonoBehaviour
{
    public AudioClip Dialogo;
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Bati em algo");
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("tocando dialogo");
            SoundFxManager.instance.PlaySoundClip(Dialogo, this.transform, GameManagerScript.instance.SoundFxVolume, 1f, 1f);
        }
    }
}
