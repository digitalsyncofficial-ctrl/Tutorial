using UnityEngine;

public class PivotMelee : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 180f;

    void Update()
    {
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }
}
