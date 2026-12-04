using UnityEngine;

public class DontDestroyOnLoad : MonoBehaviour
{
    [SerializeField] Object _ddolObject;
    void Start()
    {
        DontDestroyOnLoad(this);
        DontDestroyOnLoad(_ddolObject);
    }

}
