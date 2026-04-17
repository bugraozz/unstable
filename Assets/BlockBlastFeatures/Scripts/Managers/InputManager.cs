using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [SerializeField] BooleanVariable isInputEnabled;

    private void Start() 
    {
        isInputEnabled.Value = true;
    }
    
    void Update() 
    {
        if (isInputEnabled.Value) 
        {
            HandleClickOnBlock();
        }
    }

    private void HandleClickOnBlock() 
    {
        // Check if pointer exists (mouse, touch, pen)
        if (Pointer.current == null) return;

        // Check for press
        if (Pointer.current.press.wasPressedThisFrame) 
        {
            // Get position
            Vector2 position = Pointer.current.position.ReadValue();

            // Skip if over UI
            if (UnityEngine.EventSystems.EventSystem.current != null && 
                UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()) 
            {
                return;
            }
            
            // For perfect Perspective 2D clicking, solve the 3D ray on the Z=0 plane.
            Ray ray = Camera.main.ScreenPointToRay(position);
            Plane xyPlane = new Plane(Vector3.forward, Vector3.zero);
            
            if (xyPlane.Raycast(ray, out float dist))
            {
                Vector3 worldPos = ray.GetPoint(dist);
                Collider2D hitCollider = Physics2D.OverlapPoint(worldPos);
                
                if (hitCollider != null) 
                {
                    Debug.Log("InputManager: OverlapPoint hit " + hitCollider.name);
                    Block block = hitCollider.GetComponent<Block>() ?? hitCollider.GetComponentInParent<Block>();
                    if (block != null && block is ITappable tappableBlock) 
                    {
                        Debug.Log("InputManager: Block is valid and ITappable. Calling OnTap.");
                        tappableBlock.OnTap();
                    } 
                    else 
                    {
                        Debug.Log("InputManager: Hit object is not a Block or not ITappable.");
                    }
                } 
                else 
                {
                    Debug.Log("InputManager: OverlapPoint fired but hit nothing. Calculated world Z=0 pos: " + ray.GetPoint(dist));
                }
            }
        }
    }

    public void DisableInput() 
    {
        enabled = false;
    }
}
