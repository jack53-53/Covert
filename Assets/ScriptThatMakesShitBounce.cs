using UnityEngine;

public class ScriptThatMakesShitBounce : MonoBehaviour
{
    public float Forca;
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.GetComponent<Rigidbody>() != null)
        {
            Rigidbody RB = collision.gameObject.GetComponent<Rigidbody>();
            RB.AddForce(new Vector3(0,Forca,0), ForceMode.Acceleration);
        }
    }
}
