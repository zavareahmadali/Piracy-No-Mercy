using UnityEngine;

public class Despawner : MonoBehaviour
{
    [SerializeField] private float delay;
    
    void OnEnable()
    {
        CancelInvoke();
        Invoke(nameof(Despawn), delay);    
    }

    private void Despawn()
    {
        Spawner.instance.Despawn(gameObject);
    }
    
}
