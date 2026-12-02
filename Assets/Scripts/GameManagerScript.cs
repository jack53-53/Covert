using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
    public static GameManagerScript instance { get; private set; }
    public float SoundVolume;
    public float SoundFxVolume;
    public float SoundMusicVolume;
    public float Sensitivity;
<<<<<<< Updated upstream
    public string Cena;
=======
    public int PistolMaxAmmoLast;
    public int RifleMaxAmmoLast;
    public int GranedaMaxAmmoLast;
    public int RocketMaxAmmoLast;
    public int DoideraMaxAmmoLast;
    public int LastHP = 100;
    public int PistolMagLast;
    public int RifleMagLast;
    public int GranedaMagLast;
    public int RocketMagLast;
    public int DoideraMagLast;
>>>>>>> Stashed changes
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }
    private void Start()
    {
        DontDestroyOnLoad(gameObject);
    }
}
