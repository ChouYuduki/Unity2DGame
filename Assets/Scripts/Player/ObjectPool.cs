using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public abstract class ObjectPool<TPool, TObject>
    where TPool:ObjectPool<TPool, TObject>
    where TObject:PoolObject<TPool, TObject>,new()
{
    public GameObject prefab;
    public int initialCount = 1;
    protected List<TObject> m_Pool = new List<TObject>();

    protected TObject CreateNewObject()
    {
        TObject obj = new TObject();
        obj.pool = this as TPool;
        obj.instance = GameObject.Instantiate(prefab);
        obj.Init();
        return obj;
    }

    public virtual void Init()
    {
        for(int i = 0; i < initialCount; i++)
        {
            TObject obj = CreateNewObject();
            obj.inPool = true;
            obj.Sleep();

            m_Pool.Add(obj);
        }
    }

    public virtual void Push(TObject obj)
    {
        obj.inPool = true;
        obj.Sleep();
    }

    public virtual TObject Pop()
    {
        for(int i = 0; i < m_Pool.Count; i++)
        {
            TObject obj = m_Pool[i];
            if (obj.inPool)
            {
                obj.inPool = false;
                obj.WakeUp();
                return obj;
            }
        }

        TObject newObj = CreateNewObject();

        m_Pool.Add(newObj);

        newObj.inPool = false;
        newObj.WakeUp();

        return newObj;
    }


}

public abstract class PoolObject<TPool, TObject>
    where TPool: ObjectPool<TPool, TObject>
    where TObject: PoolObject<TPool, TObject>,new()
{
    public bool inPool;
    public GameObject instance;
    public TPool pool;

    public virtual void Init() { }
    public virtual void WakeUp() { }
    public virtual void Sleep() { }
    public virtual void ReturnToPool()
    {
        pool.Push(this as TObject);
    }
}
