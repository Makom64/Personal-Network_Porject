using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class Coin : NetworkBehaviour
{
    [SerializeField] private float _lifeTime;
    [SerializeField] private float _rotateAngle;

    private WaitForSeconds _dispawnSeconds;
    private Coroutine _dispawnRoutine;

    private void Awake()
    {
        _dispawnSeconds = new WaitForSeconds(_lifeTime);
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, _rotateAngle * Time.deltaTime);
    }

    public override void OnNetworkSpawn()
    {
        StartCoinLifeTime();
    }

    private void StartCoinLifeTime()
    {
        if (!IsServer) return;
        _dispawnRoutine = StartCoroutine(DispawnRoutine());
    }

    private IEnumerator DispawnRoutine()
    {
        yield return _dispawnSeconds;
        NetworkObject.Despawn();
    }
}
