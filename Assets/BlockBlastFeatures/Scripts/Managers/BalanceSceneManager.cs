using UnityEngine;
using System.Collections.Generic;

public class BalanceSceneManager : MonoBehaviour
{
    [SerializeField] private ShapeSpawner shapeSpawner;
    
    private List<Block> activeBlocks = new List<Block>();
    private bool isGameOver = false;
    private PhysicsMaterial2D tetrisPhysicsMaterial;

    private void Start()
    {
        CreatePhysicsMaterial();
        SetupPlatformCollider();
    }

    private void CreatePhysicsMaterial()
    {
        tetrisPhysicsMaterial = new PhysicsMaterial2D("TetrisBalanceMaterial");
        tetrisPhysicsMaterial.friction = 0.8f;     // Yüksek sürtünme (kaymayı engeller)
        tetrisPhysicsMaterial.bounciness = 0.05f;  // Çok hafif bir zıplama/tokluk hissi
    }

    private void Update()
    {
        if (isGameOver) return;

        bool blockFell = false;
        
        for (int i = activeBlocks.Count - 1; i >= 0; i--)
        {
            if (activeBlocks[i] == null)
            {
                activeBlocks.RemoveAt(i);
                continue;
            }

            if (activeBlocks[i].transform.position.y < -10f)
            {
                blockFell = true;
                break;
            }
        }

        if (blockFell)
        {
            TriggerGameOver();
        }
    }

    private void TriggerGameOver()
    {
        isGameOver = true;
        Debug.Log("<color=red>GAME OVER! A block fell off the balance platform.</color>");
        
        if (shapeSpawner != null) shapeSpawner.gameObject.SetActive(false);

        var ui = Object.FindFirstObjectByType<InGameUIManager>();
        if (ui != null) ui.ShowGameOver();
    }

    /// <summary>
    /// Platformun collider'ını düzeltir. Mevcut collider'ları kaldırıp
    /// SteppedPlatform mesh'inin üst yüzeyine göre EdgeCollider2D + PolygonCollider2D oluşturur.
    /// </summary>
    private void SetupPlatformCollider()
    {
        GameObject platform = GameObject.Find("Platform");
        if (platform == null)
        {
            Debug.LogWarning("[BalanceSceneManager] Platform bulunamadı!");
            return;
        }

        // Z pozisyonunu 0'a çek (2D fizik tutarlılığı için)
        Vector3 pos = platform.transform.position;
        pos.z = 0f;
        platform.transform.position = pos;

        // SteppedPlatform child'ının Z'sini de 0'a çek
        Transform steppedPlatform = platform.transform.Find("SteppedPlatform");
        if (steppedPlatform != null)
        {
            Vector3 spPos = steppedPlatform.position;
            spPos.z = 0f;
            steppedPlatform.position = spPos;
            
            // Set platform color to white
            Renderer rend = steppedPlatform.GetComponent<Renderer>();
            if (rend != null)
            {
                // Instantiate a new material so it doesn't affect other objects using the same shared material
                Material mat = new Material(rend.sharedMaterial);
                mat.color = Color.white;
                rend.material = mat;
            }
        }

        // Mevcut tüm 2D collider'ları temizle
        foreach (var col in platform.GetComponents<Collider2D>())
        {
            Destroy(col);
        }

        // Mesh'ten collider oluştur
        MeshFilter meshFilter = platform.GetComponentInChildren<MeshFilter>();
        if (meshFilter != null && meshFilter.sharedMesh != null)
        {
            BuildColliderFromMesh(platform, meshFilter);
        }
        else
        {
            // Mesh yoksa varsayılan yatay düz collider oluştur
            BuildFallbackCollider(platform);
        }

        // Rigidbody2D'nin Dinamik (Dynamic) olduğundan emin ol
        Rigidbody2D rb = platform.GetComponent<Rigidbody2D>();
        if (rb == null) rb = platform.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.mass = 50f; // Eğilmeyi dengeli yapmak için yüksek ağırlık
        rb.angularDamping = 3f; // Yay salınımını biraz desteklemek için düşürüldü
        // Constraints'i kaldırıyoruz (titremeye yol açıyor)
        rb.constraints = RigidbodyConstraints2D.None;
        rb.sharedMaterial = tetrisPhysicsMaterial;
        
        // Pivot GameObject oluştur (platformu havada tutmak için)
        GameObject oldPivot = GameObject.Find("PlatformPivot");
        if (oldPivot != null) Destroy(oldPivot);
        
        GameObject pivot = new GameObject("PlatformPivot");
        pivot.transform.position = platform.transform.position;
        Rigidbody2D pivotRb = pivot.AddComponent<Rigidbody2D>();
        pivotRb.bodyType = RigidbodyType2D.Static;

        // Sadece dönmesini sağlamak ve havada asılı kalması için HingeJoint2D ekle
        HingeJoint2D hinge = platform.GetComponent<HingeJoint2D>();
        if (hinge == null) hinge = platform.AddComponent<HingeJoint2D>();
        
        hinge.connectedBody = pivotRb; // PIVOT'A BAĞLA
        
        // 1. Joint Limits (Maksimum devrilme sınırı)
        hinge.useLimits = true;
        JointAngleLimits2D limits = new JointAngleLimits2D();
        limits.min = -65f; // Sola maksimum açı
        limits.max = 65f;  // Sağa maksimum açı
        hinge.limits = limits;
        
        // 2. Ağırlık Merkezini (Center of Mass) aşağıya çekmek de terazi etkisi yaratır
        rb.centerOfMass = new Vector2(0f, -2f);
        
        Debug.Log("[BalanceSceneManager] Platform collider, HingeJoint ve Tetris fizikleri kurulumu tamamlandı.");
    }

    /// <summary>
    /// SteppedPlatform mesh'inin vertex'lerinden üst kenar silüetini çıkartarak
    /// PolygonCollider2D oluşturur.
    /// </summary>
    private void BuildColliderFromMesh(GameObject platform, MeshFilter meshFilter)
    {
        Mesh mesh = meshFilter.sharedMesh;
        Vector3[] vertices = mesh.vertices;
        Transform meshTransform = meshFilter.transform;

        // Mesh vertex'lerini world space'e çevir, sonra platform local space'e dönüştür
        System.Collections.Generic.List<Vector2> worldPoints2D = new System.Collections.Generic.List<Vector2>();
        
        float minY = float.MaxValue;
        float maxY = float.MinValue;

        for (int i = 0; i < vertices.Length; i++)
        {
            // Mesh local -> world
            Vector3 worldPt = meshTransform.TransformPoint(vertices[i]);
            // World -> platform local (2D olarak X,Y kullan)
            Vector3 localPt = platform.transform.InverseTransformPoint(worldPt);
            
            Vector2 pt2D = new Vector2(localPt.x, localPt.y);
            worldPoints2D.Add(pt2D);
            
            if (pt2D.y < minY) minY = pt2D.y;
            if (pt2D.y > maxY) maxY = pt2D.y;
        }

        // Benzersiz X değerlerini topla ve sırala
        System.Collections.Generic.SortedDictionary<float, float> topEdge = 
            new System.Collections.Generic.SortedDictionary<float, float>();
        System.Collections.Generic.SortedDictionary<float, float> bottomEdge = 
            new System.Collections.Generic.SortedDictionary<float, float>();

        // X değerlerini küçük kuantize adımlarla grupla (mesh vertex'leri tam olarak aynı X'te olmayabilir)
        float quantizeStep = 0.05f;

        foreach (var pt in worldPoints2D)
        {
            float qx = Mathf.Round(pt.x / quantizeStep) * quantizeStep;
            
            // Üst kenar: her X için en yüksek Y
            if (!topEdge.ContainsKey(qx) || pt.y > topEdge[qx])
                topEdge[qx] = pt.y;
            
            // Alt kenar: her X için en düşük Y
            if (!bottomEdge.ContainsKey(qx) || pt.y < bottomEdge[qx])
                bottomEdge[qx] = pt.y;
        }

        // Polygon collider oluştur: üst kenardan sağa git, alt kenardan sola dön
        System.Collections.Generic.List<Vector2> polygonPoints = new System.Collections.Generic.List<Vector2>();
        
        // Üst kenar (soldan sağa)
        foreach (var kvp in topEdge)
        {
            polygonPoints.Add(new Vector2(kvp.Key, kvp.Value));
        }
        
        // Alt kenar (sağdan sola)
        System.Collections.Generic.List<float> bottomKeys = new System.Collections.Generic.List<float>(bottomEdge.Keys);
        bottomKeys.Reverse();
        foreach (float key in bottomKeys)
        {
            polygonPoints.Add(new Vector2(key, bottomEdge[key]));
        }

        if (polygonPoints.Count >= 3)
        {
            PolygonCollider2D polyCol = platform.AddComponent<PolygonCollider2D>();
            polyCol.points = polygonPoints.ToArray();
            
            Debug.Log($"[BalanceSceneManager] Mesh-tabanlı PolygonCollider2D oluşturuldu: {polygonPoints.Count} nokta, " +
                      $"X aralığı: [{topEdge.Keys.GetEnumerator().Current}], Y aralığı: [{minY}, {maxY}]");
        }
        else
        {
            Debug.LogWarning("[BalanceSceneManager] Mesh'ten yeterli nokta çıkarılamadı, fallback collider kullanılıyor.");
            BuildFallbackCollider(platform);
        }
    }

    /// <summary>
    /// Mesh bulunamazsa renderer bounds'una göre basit bir BoxCollider2D oluşturur.
    /// </summary>
    private void BuildFallbackCollider(GameObject platform)
    {
        Renderer rend = platform.GetComponentInChildren<Renderer>();
        float width = 10f;
        float height = 1f;
        Vector2 offset = Vector2.zero;

        if (rend != null)
        {
            width = rend.bounds.size.x;
            height = rend.bounds.size.y;
            offset = (Vector2)(rend.bounds.center - platform.transform.position);
        }

        BoxCollider2D boxCol = platform.AddComponent<BoxCollider2D>();
        boxCol.size = new Vector2(width, height);
        boxCol.offset = offset;
        
        Debug.Log($"[BalanceSceneManager] Fallback BoxCollider2D oluşturuldu: size=({width}, {height}), offset={offset}");
    }

    public void OnShapeDropped(Shape shape, Vector3 worldPos)
    {
        shape.IsPlaced = true;
        
        // CRITICAL: Reset Z position to 0 for proper 2D physics
        Vector3 fixedPos = shape.transform.position;
        fixedPos.z = 0f;
        shape.transform.position = fixedPos;

        // Add Rigidbody to the SHAPE for compound physics
        Rigidbody2D rb = shape.gameObject.GetComponent<Rigidbody2D>();
        if (rb == null) rb = shape.gameObject.AddComponent<Rigidbody2D>();
        
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.mass = 1.0f;
        rb.gravityScale = 2.0f; // Slightly stronger gravity for satisfying drop feel
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        // Ensure each child block has a collider for compound collision
        foreach (var block in shape.GetBlocks())
        {
            EnsureBlockCollider(block);
            
            // Also fix Z on child blocks
            Vector3 blockPos = block.transform.localPosition;
            blockPos.z = 0f;
            block.transform.localPosition = blockPos;
            
            // Platformda duran blokları düşme takibi için listeye ekle
            activeBlocks.Add(block);
        }
        
        // Remove from spawner tracking
        if (shapeSpawner == null)
        {
            shapeSpawner = Object.FindFirstObjectByType<ShapeSpawner>();
        }

        if (shapeSpawner != null)
        {
            shapeSpawner.OnShapePlaced(shape);
        }
        
        // --- JUICE: Camera Shake on Drop ---
        StartCoroutine(CameraShakeCoroutine(0.15f, 0.2f));
        
        Debug.Log($"[BalanceSceneManager] Shape {shape.name} dropped at {fixedPos} with Compound Physics.");
    }

    private System.Collections.IEnumerator CameraShakeCoroutine(float duration, float magnitude)
    {
        Vector3 originalPos = Camera.main.transform.position;
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            Camera.main.transform.position = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);

            elapsed += Time.deltaTime;
            // Bir frame bekle
            yield return null;
        }

        Camera.main.transform.position = originalPos;
    }

    private void EnsureBlockCollider(Block block)
    {
        BoxCollider2D col = block.gameObject.GetComponent<BoxCollider2D>();
        if (col == null) col = block.gameObject.AddComponent<BoxCollider2D>();
        
        // Blok collider'ını sprite'ın gerçek boyutuna göre ayarla
        SpriteRenderer sr = block.GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            col.size = sr.sprite.bounds.size;
        }
        else
        {
            col.size = new Vector2(1f, 1f);
        }
        
        // IMPORTANT: Ensure the block itself DOES NOT have a Rigidbody
        Rigidbody2D rb = block.gameObject.GetComponent<Rigidbody2D>();
        if (rb != null) Destroy(rb);
        
        // CRITICAL: Make the block solid again so it interacts physically with the platform
        col.isTrigger = false;
        
        // Tetris sürtünme ve sekmelerini bloklara uygula
        col.sharedMaterial = tetrisPhysicsMaterial;
    }
}
