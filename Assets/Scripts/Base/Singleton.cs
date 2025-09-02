using System.Collections;
using System.Collections.Generic;
using UnityEngine;


    public class Singleton<T>: MonoBehaviour where T: Component
    {
        protected static T _instance;
        public static T instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = (T)FindObjectOfType(typeof(T));
                    if (_instance == null)
                    {
                        SetUpInstance();
                    }
                }
                return _instance;
            }
        }

        public virtual void Awake()
        {
            RemoveOther();
        }

        private static void SetUpInstance()
        {
            GameObject gameObject = new GameObject();
            gameObject.name = typeof(T).Name;
            _instance = gameObject.AddComponent<T>();
        }

        private void RemoveOther()
        {
            if( _instance == null ) 
            {
                _instance = this as T;
            }
            else
            {
                Destroy(gameObject);
            }
        }

    }




