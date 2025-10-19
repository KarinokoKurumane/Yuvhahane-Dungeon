using System.Collections;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new(0, 0, -10f);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(FindPlayer());
    }

    private void LateUpdate()
    {
        if (target != null)
        {
            transform.position = target.position + offset;
        }
    }

    private IEnumerator FindPlayer()
    {
        while (GameObject.FindWithTag("Player") == null)
            yield return null;

        target = GameObject.FindWithTag("Player").transform;

    }
}
