using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Vector3 orig_rot;

    private void Start()
    {
        orig_rot = transform.rotation.eulerAngles;
    }

    private void LateUpdate()
    {
        transform.LookAt(Camera.main.transform.position);

        Vector3 rot = transform.rotation.eulerAngles;
        rot.x = orig_rot.x; // Looks better
        transform.rotation = Quaternion.Euler(rot);
    }
}
