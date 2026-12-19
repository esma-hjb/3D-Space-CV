using UnityEngine;

public class SpaceCVPoint : MonoBehaviour
{
    [Header("Bölüm Bağlantısı")]
    public int sectionIndex;
    public CVManager manager;

    [Header("Dönüş Ayarı")]
    public float rotateSpeed = 15f;

    private void Awake()
    {
        // 1. Önce ana objede veya alt objelerde kalmış tüm eski / büyük Collider'ları temizle
        Collider[] oldColliders = GetComponentsInChildren<Collider>(true);
        foreach (Collider col in oldColliders)
        {
            Destroy(col);
        }

        // 2. Sadece gerçekten görünen 3D şekillerin (MeshFilter) üzerine birebir oturan MeshCollider ekle
        MeshFilter[] meshFilters = GetComponentsInChildren<MeshFilter>(true);
        foreach (MeshFilter mf in meshFilters)
        {
            if (mf.sharedMesh != null)
            {
                MeshCollider mc = mf.gameObject.AddComponent<MeshCollider>();
                mc.sharedMesh = mf.sharedMesh;
                mc.convex = false;
            }
        }
    }

    private void Update()
    {
        // Uzay havası için objeyi kendi ekseninde yavaşça döndür
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
    }
}