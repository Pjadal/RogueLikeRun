using PurrNet;
using UnityEngine;

public class Testnetwork : NetworkIdentity
{
    [SerializeField] private SyncVar<int> _health = new(100);

    [SerializeField] private int _localHealth = 100;

    /**
     * ServerRpc
     * Client (Server) -> Server
     * 
     * ObserversRpc
     * Server (Clients) -> All Clients
     * 
     * TargetRpc
     * Server (Client) -> Single Client
     */

    
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.A))
        {
            SetHealth(_localHealth - 10);
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            TakeDamage(10);
        }
    }

    [ObserversRpc(bufferLast:true)]
    private void SetHealth(int health)
    {
        _localHealth = health;
    }

    [ServerRpc]
    private void TakeDamage(int damage)
    {
        _health.value -= damage;
    }
}
