// using DG.Tweening;
using UnityEngine;
using System;

[CreateAssetMenu(fileName = "Faller", menuName = "Scriptable Objects/Block Faller")]
public class BlockFaller : ScriptableObject 
{

    [SerializeField] private float duration;
    [SerializeField] private AnimationCurve curve; // Kept for interface compatibility, but might be unused in simple lerp for now

    public void Fall(Transform transform, int targetY, Action onCompleteCallback) 
    {
        // Use a MonoBehaviour to run the coroutine, or if this is a templated faller, we need a runner.
        // Since this is a ScriptableObject, we can't start coroutines on it directly.
        // We will pass the runner (the Block). 
        // But the signature is fixed. We might need to assume 'transform' is on a Monobehaviour.
        
        MonoBehaviour runner = transform.GetComponent<MonoBehaviour>();
        if (runner != null)
        {
            runner.StartCoroutine(SimpleTween.Move(transform, new Vector3(transform.position.x, targetY, transform.position.z), duration, onCompleteCallback));
        }
    }
}
