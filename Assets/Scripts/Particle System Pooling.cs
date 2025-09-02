using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ParticleSystemPooling : MonoBehaviour
{
    [SerializeField] private Material _defalutParticleSystem;

    public enum PoolType { Stack, LinkedList }

    public PoolType poolType;

    public bool collctionCheck = true;
    public int maxSize = 10;

    IObjectPool<ParticleSystem> m_Pool;

    public IObjectPool<ParticleSystem> Pool
    {
        get
        {
            if(m_Pool == null)
            {
               if(poolType == PoolType.Stack)
               m_Pool = new ObjectPool<ParticleSystem>(CreatePooledItem, OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collctionCheck, 10, maxSize);

               else
               m_Pool = new LinkedPool<ParticleSystem>(CreatePooledItem, OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, collctionCheck, maxSize);
            }
            return m_Pool;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            var ps = Pool.Get();
            OnGet(ps);
        }
    }

    ParticleSystem CreatePooledItem()
    {
        var go = new GameObject("Pooled Particle System");
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = 1;
        main.startLifetime = 1;
        main.loop = false;

        ps.GetComponent<ParticleSystemRenderer>().material = _defalutParticleSystem;

        var returnToPool = go.AddComponent<ReturnToPool>();
        returnToPool.pool = Pool;
        return ps;
    }
     void OnGet(ParticleSystem ps)
    {
        ps.gameObject.SetActive(true);

        Vector3 randomPos = new Vector3(Random.Range(-5f, 5f), 1f, Random.Range(-5f, 5f));
        ps.transform.position = randomPos;

        ps.Play();
        StartCoroutine(ReleaseWhenFinished(ps));
    }
    void OnReturnedToPool(ParticleSystem ps)
    {
        ps.gameObject.SetActive(false);
    }

    void OnTakeFromPool(ParticleSystem ps)
    {
        ps.gameObject.SetActive(true);
        ps.Play();
    }

    void OnDestroyPoolObject(ParticleSystem ps)
    {
        Destroy(ps.gameObject);
    }
    private IEnumerator ReleaseWhenFinished(ParticleSystem ps)
    {
        yield return new WaitUntil(() => !ps.IsAlive(true));
    }
}
