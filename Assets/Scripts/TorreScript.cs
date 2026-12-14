using UnityEngine;

public class TorreScript : MonoBehaviour
{
    public AudioSource AS;
    public float DistanciaPraDiminuirOSom;
    public float Distancia;
    public Transform PlayerTramsfpr;

    // Update is called once per frame
    void Update()
    {
        Distancia = Vector3.Distance(PlayerTramsfpr.position, this.gameObject.transform.position);
        if(Distancia < DistanciaPraDiminuirOSom)
        {
            AS.volume = Mathf.InverseLerp(0f, DistanciaPraDiminuirOSom, Distancia);
        }
    }
}
