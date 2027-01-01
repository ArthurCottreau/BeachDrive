using UnityEngine;

public class Singleton : MonoBehaviour
{
    public static Singleton instance { get; private set; }

    public AudioManager AudioManager { get; private set; }

    private void Awake()
    {
        // Checks if theres more than one Singleton object and deletes it if that's the case
        int numGameObject = FindObjectsByType<Singleton>(FindObjectsSortMode.None).Length;
        if (numGameObject > 1)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        AudioManager = GetComponentInChildren<AudioManager>();

        DontDestroyOnLoad(this);
    }
}
