using UnityEngine;

public class ScriptThatMakesShitBounce : MonoBehaviour
{
    public float Forca;
    public AudioClip[] gritos;
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.GetComponent<Rigidbody>() != null)
        {
            Rigidbody RB = collision.gameObject.GetComponent<Rigidbody>();
            RB.AddForce(new Vector3(Forca * UnityEngine.Random.Range(-1f, 1f),Forca * UnityEngine.Random.Range(0.5f, 1.5f), Forca * UnityEngine.Random.Range(-1f, 1f)), ForceMode.Acceleration);
            if (collision.gameObject.CompareTag("Enemy"))
            {
                SoundFxManager.instance.PlaySoundClip(gritos[Random.Range(0, gritos.Length)], collision.gameObject.transform, GameManagerScript.instance.SoundFxVolume, 0.5f, 1.5f);
            }
        }
    }
}
