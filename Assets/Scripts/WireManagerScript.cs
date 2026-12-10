using UnityEngine;

public class WireManagerScript : MonoBehaviour
{

    public Transform PoleParent;
    public Material WireMaterial;
    public float WireWidth = 0.03f;

    [ContextMenu("Generate Wires")]
    public void GenerateWires()
    {
        // Remove previously generated wires
        Transform old = transform.Find("GeneratedWires");

        if (old != null)
            DestroyImmediate(old.gameObject);

        GameObject container = new GameObject("GeneratedWires");
        container.transform.SetParent(transform);

        // Go through every pole except the last
        for (int p = 0; p < PoleParent.childCount - 1; p++)
        {
            Transform Pole1 = PoleParent.GetChild(p);
            Transform Pole2 = PoleParent.GetChild(p + 1);

            // Connect all 9 points
            for (int i = 0; i < 9; i++)
            {
                Transform Point1 = Pole1.Find("Connection_" + i);
                Transform Point2 = Pole2.Find("Connection_" + i);

                if (Point1 == null || Point2 == null)
                {
                    Debug.LogWarning("Missing connection " + i);
                    continue;
                }

                GameObject Wire = new GameObject(
                    "Wire_" + p + "_" + i
                );

                Wire.transform.SetParent(container.transform);

                LineRenderer LR = Wire.AddComponent<LineRenderer>();

                LR.useWorldSpace = true;
                LR.positionCount = 2;

                LR.SetPosition(0, Point1.position);
                LR.SetPosition(1, Point2.position);

                LR.startWidth = WireWidth;
                LR.endWidth = WireWidth;

                LR.material = WireMaterial;
            }
        }

        Debug.Log("Wires generated!");
    }
}
