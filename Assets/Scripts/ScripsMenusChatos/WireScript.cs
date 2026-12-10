
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class WireScript : MonoBehaviour
{
    public Transform Pole1;
    public Transform Pole2;

    [Range(0, 10)]//trava a setting de 0 a 10
    public float Sag = 2f;

    public int Segments = 20;

    private LineRenderer LR;

    void Start()
    {
        LR = GetComponent<LineRenderer>();
        LR.positionCount = Segments + 1;

        Vector3 StartPos = Pole1.position;
        Vector3 EndPos = Pole2.position;

        for (int i = 0; i <= Segments; i++)
        {
            float t = (float)i / Segments;

            Vector3 Point = Vector3.Lerp(StartPos, EndPos, t);

            Point.y -= Mathf.Sin(t * Mathf.PI) * Sag;

            LR.SetPosition(i, Point);
        }
    }
}
