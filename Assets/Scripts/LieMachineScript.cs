using UnityEngine;

public class LieMachineScript : MonoBehaviour
{
    public AudioClip[] Audios;
    public float ChanceDeTocar;
    public float TempoEntreCadaJogada;
    private float _TempoEntreCadaJogada;
    public AudioClip SomQuebrar;

    private void Awake()
    {
        _TempoEntreCadaJogada = TempoEntreCadaJogada;
    }

    private void Update()
    {
        if(_TempoEntreCadaJogada <= 0)
        {
            _TempoEntreCadaJogada = TempoEntreCadaJogada;
            if(UnityEngine.Random.Range(0, 100) >= ChanceDeTocar)
            {
                SoundFxManager.instance.PlaySoundClip(Audios[Random.Range(0, Audios.Length)], this.transform, GameManagerScript.instance.SoundFxVolume, 1f, 1f);
            }
        }
        _TempoEntreCadaJogada -= Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            SoundFxManager.instance.PlaySoundClip(SomQuebrar, this.transform, GameManagerScript.instance.SoundFxVolume, 1f, 1f);
            Transform[] Criancas = GetComponentsInChildren<Transform>();
            for (int i = 0; i < Criancas.Length; i++)
            {
                Criancas[i].gameObject.SetActive(false);
            }
            AudioSource[] Sons = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);

            for (int i = 0; i < Sons.Length; i++)
            {
                if (Sons[i].clip != null && Sons[i].clip.name == "freesound_community-clat-96058")
                {
                    continue;
                }

                Sons[i].enabled = false;
            }
        }
    }
}
