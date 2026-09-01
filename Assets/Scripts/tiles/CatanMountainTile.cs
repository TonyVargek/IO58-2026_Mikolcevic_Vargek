using UnityEngine;

public class CatanMountainTile : MonoBehaviour
{
    [Min(0.01f)] public float hexRadius = 1f;

    [ContextMenu("Create Hex Collider")]
    public void CreateHexCollider()
    {
        var mc = GetComponent<MeshCollider>();
        if (mc == null) mc = gameObject.AddComponent<MeshCollider>();

        var m = new Mesh { name = "Catan Hex Collider" };
        var v = new Vector3[7];
        var tr = new int[18];
        v[0] = Vector3.zero;

        for (int i = 0; i < 6; i++)
        {
            float a = Mathf.Deg2Rad * (30f + i * 60f);
            v[i + 1] = new Vector3(
                Mathf.Cos(a) * hexRadius,
                0f,
                Mathf.Sin(a) * hexRadius
            );
        }

        for (int i = 0; i < 6; i++)
        {
            tr[i * 3] = 0;
            tr[i * 3 + 1] = i + 1;
            tr[i * 3 + 2] = (i + 1) % 6 + 1;
        }

        m.vertices = v;
        m.triangles = tr;
        m.RecalculateBounds();
        m.RecalculateNormals();

        mc.sharedMesh = null;
        mc.sharedMesh = m;
        mc.convex = false;
    }
}
