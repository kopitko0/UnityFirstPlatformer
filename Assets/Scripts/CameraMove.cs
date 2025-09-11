using UnityEngine;


public class CameraMove : MonoBehaviour
{
    [SerializeField] GameObject target;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Vector3 targetPos = target.transform.position;
        targetPos.z = transform.position.z;
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * 2);
    }
}
