using UnityEngine;

public class TestScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Cello World");
        Debug.Log("Squimbley Bollporous");
        Debug.LogWarning("Ey i'm a warning ya 'ere!");
        Debug.LogError("Eyy what da hell man!");
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, 8);
        transform.Translate(8, 0, 0);
    }
}
