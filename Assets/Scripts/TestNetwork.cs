using PurrNet;
using UnityEngine;

public class Testnetwork : NetworkIdentity
{
    [SerializeField] private SyncVar<int> _health = new(100, ownerAuth:true);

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

    protected override void OnSpawned()
    {
        base.OnSpawned();

        enabled = isOwner;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            TakeDamage(10);
        }
    }

    private NetworkIdentity prefab;
    private void TestSpawn()
    {
        var newSpawned = Instantiate(prefab);
        newSpawned.GiveOwnership(localPlayer);
    }

    private void TakeDamage(int damage)
    {
        _health.value -= damage;

        if (_health.value <= 0) {
            _health.value = 0;
            Destroy(gameObject);
        }
    }
}
