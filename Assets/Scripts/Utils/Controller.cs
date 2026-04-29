using UnityEngine;

public abstract class Controller<T> : MonoBehaviour where T : Controller<T>
{
    private static T _instance;

    public static T Get()
    {
        if (_instance == null)
        {
            _instance = FindAnyObjectByType<T>();
            if (_instance == null)
            {
                Debug.LogError($"No instance of {typeof(T).Name} found in the scene.");
            }
        }
            return _instance;
    }
}
