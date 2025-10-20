using UnityEngine;

public class Seeker : MonoBehaviour
{
    public Vector3 Direction;

    private void Update()
    {
        transform.localPosition += Direction * Time.deltaTime;
    }
}
