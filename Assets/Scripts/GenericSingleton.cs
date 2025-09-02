using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GenericSingleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static GameState _instance;

    private static bool isApplicationQuitting = false;

    protected virtual bool ShouldBeDestroyedOnLoad => false;

    public static GameState Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<GameState>(FindObjectsInactive.Include);
                if (_instance == null && !isApplicationQuitting)
                {
                    GameObject singletonObject = new GameObject();
                    _instance = singletonObject.AddComponent<GameState>();
                    singletonObject.name = typeof(GameState).ToString() + " (Singleton)";
                }
            }
            return _instance;
        }
    }

    protected virtual void Awake()
    {
        if (_instance == null)
        {
            _instance = this as GameState;
            if (!ShouldBeDestroyedOnLoad)
            {
                DontDestroyOnLoad(gameObject);
            }
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    protected virtual void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }
    protected virtual void OnApplicationQuit()
    {
        isApplicationQuitting = true;
    }
}
