using UnityEngine;
using UnityEngine.InputSystem; // Added namespace

public class DragManager : MonoBehaviour
{
    [SerializeField] private GridManager gridManager;
    [SerializeField] private BalanceSceneManager balanceManager;
    [SerializeField] private ShapeSpawner shapeSpawner;
    [SerializeField] private float dragScale = 1.0f; 
    [SerializeField] private Vector3 dragOffset = Vector3.zero; 
    [SerializeField] private BooleanVariable isInputEnabled; 

    private Shape currentShape;
    private Vector3 originalPos;
    private Vector3 touchOffset;
    private Vector3 originalScale;

    private void Update()
    {
        // Check for pointer existence (mouse/touch)
        if (Pointer.current == null) return;

        // NEW: Check if input is enabled
        if (isInputEnabled != null && !isInputEnabled.Value)
        {
            if (currentShape != null) HandleInputUp(); // Force release if disabled mid-drag
            return;
        }

        if (Pointer.current.press.wasPressedThisFrame)
        {
            HandleInputDown();
        }
        else if (Pointer.current.press.isPressed && currentShape != null)
        {
            HandleInputDrag();
        }
        else if (Pointer.current.press.wasReleasedThisFrame && currentShape != null)
        {
            HandleInputUp();
        }
    }

    private void HandleInputDown()
    {
        // Skip if over UI
        if (UnityEngine.EventSystems.EventSystem.current != null && 
            UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()) 
        {
            return;
        }

        // Use a Plane at Z=0 to accurately find the mouse world position in 3D/2D
        Ray ray = Camera.main.ScreenPointToRay(Pointer.current.position.ReadValue());
        Plane xyPlane = new Plane(Vector3.forward, Vector3.zero);
        if (xyPlane.Raycast(ray, out float dist))
        {
            Vector3 mousePos = ray.GetPoint(dist);
            
            // For perfectly accurate 2D physics clicking, overlap the point mathematically rather than raycasting
            Collider2D hitCollider = Physics2D.OverlapPoint(mousePos);

            if (hitCollider != null)
            {
            Debug.Log($"[DragManager] OverlapPoint hit: {hitCollider.name} on Layer: {hitCollider.gameObject.layer}");
            
            // IMPROVED: Use GetComponentInParent to catch cases where collider is on a child object
            Block block = hitCollider.GetComponent<Block>() ?? hitCollider.GetComponentInParent<Block>();
            
            if (block != null)
            {
                Shape shape = block.GetComponentInParent<Shape>();
                
                if (shape != null && !shape.IsPlaced)
                {
                    currentShape = shape;
                    
                    // NEW: Unparent from tray to avoid local scale/position inheritance issues
                    shape.transform.SetParent(null);
                    
                    originalPos = shape.transform.position;
                    originalScale = shape.transform.localScale;
                    
                    touchOffset = shape.transform.position - mousePos;
                    
                    shape.transform.localScale = Vector3.one * dragScale;
                    
                    // CRITICAL: If shape already has a Rigidbody2D (re-dragging a dropped block),
                    // set it to Kinematic so it doesn't fall while being dragged.
                    Rigidbody2D existingRb = shape.GetComponent<Rigidbody2D>();
                    if (existingRb != null)
                    {
                        existingRb.bodyType = RigidbodyType2D.Kinematic;
                        existingRb.linearVelocity = Vector2.zero;
                        existingRb.angularVelocity = 0f;
                    }
                }
            }
        } // closes hit.collider
        } // closes xyPlane.Raycast
    } // closes HandleInputDown

    private void HandleInputDrag()
    {
        Ray ray = Camera.main.ScreenPointToRay(Pointer.current.position.ReadValue());
        Plane xyPlane = new Plane(Vector3.forward, Vector3.zero);
        if (xyPlane.Raycast(ray, out float dist))
        {
            Vector3 mousePos = ray.GetPoint(dist);
            
            // Keep Z at 0 for proper 2D physics.
            mousePos.z = 0f; 
            
            currentShape.transform.position = mousePos + touchOffset + dragOffset;
            
            // Freeze rigidbodies to kinematic while dragging
            Rigidbody2D existingRb = currentShape.GetComponent<Rigidbody2D>();
            if (existingRb != null && existingRb.bodyType != RigidbodyType2D.Kinematic)
            {
                 existingRb.bodyType = RigidbodyType2D.Kinematic;
                 existingRb.linearVelocity = Vector2.zero;
                 existingRb.angularVelocity = 0f;
            }
        }
    }

    private void HandleInputUp()
    {
        currentShape.transform.localScale = originalScale;
        
        // CRITICAL: Reset Z to 0 so 2D physics works correctly after drop
        Vector3 dropPos = currentShape.transform.position;
        dropPos.z = 0f;
        currentShape.transform.position = dropPos;

        Vector2Int gridPos;
        if (gridManager != null && gridManager.IsValidPlacement(currentShape, currentShape.transform.position, out gridPos))
        {
            gridManager.PlaceShape(currentShape, gridPos);
            shapeSpawner.OnShapePlaced(currentShape);
            
            Destroy(currentShape.gameObject); 
        }
        else if (balanceManager != null)
        {
            balanceManager.OnShapeDropped(currentShape, currentShape.transform.position);
        }
        else
        {
            currentShape.transform.position = originalPos;
        }

        currentShape = null;
    }
}
