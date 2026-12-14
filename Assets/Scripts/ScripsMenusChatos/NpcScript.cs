using Unity.VisualScripting;
using UnityEngine;

public class NpcScript : MonoBehaviour
{
    public AudioClip Dialogo;
    public float CL = 3f;
    private float _CL;

    private void Start()
    {
        _CL = CL;
    }

    private void FixedUpdate()
    {
        _CL -= Time.deltaTime;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && _CL < 0)
        {
            SoundFxManager.instance.PlaySoundClip(Dialogo, this.transform, GameManagerScript.instance.SoundFxVolume, 1f, 1f);
            _CL = CL;
        }
    }
}
