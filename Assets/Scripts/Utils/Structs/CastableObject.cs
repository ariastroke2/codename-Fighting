using UnityEngine;

// Object data that can be casted and its transforms ; for use in lists
[System.Serializable]
public struct CastableObject
{
    public string name;

    public GameObject obj;
    public Vector3 offset;
    public Vector3 scale;
    public Vector3 rotation;
}