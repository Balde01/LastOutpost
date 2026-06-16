using System.Collections;
using UnityEngine;

public class PooledVfx : MonoBehaviour
{
    private VfxObjectPool _pool;
    private Coroutine _disableCoroutine;

    public void Initialize(VfxObjectPool pool)
    {
        _pool = pool;
    }

    public void Play(Vector3 position, Quaternion rotation, float lifetime)
    {
        transform.SetPositionAndRotation(position, rotation);
        gameObject.SetActive(true);

        if (_disableCoroutine != null)
        {
            StopCoroutine(_disableCoroutine);
        }

        _disableCoroutine = StartCoroutine(ReturnAfterDelay(lifetime));
    }

    private IEnumerator ReturnAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        _disableCoroutine = null;

        if (_pool != null)
        {
            _pool.ReturnToPool(this);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    private void OnDisable()
    {
        if (_disableCoroutine != null)
        {
            StopCoroutine(_disableCoroutine);
            _disableCoroutine = null;
        }
    }
}
