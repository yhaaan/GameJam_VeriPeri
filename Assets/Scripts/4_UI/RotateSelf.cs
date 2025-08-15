using UnityEngine;

/// <summary>
/// 오브젝트를 천천히 대각선 방향 축으로 회전시킵니다.
/// 기본 축은 (1,1,0)이며, speed(도/초)로 회전합니다.
/// </summary>
public class RotateSelf : MonoBehaviour
{
    public float speed = 20f;

    public Vector3 axis = new Vector3(1f, 1f, 0f);

    public Space space = Space.Self;

    private Vector3 _axisNormalized;

    private void Awake()
    {
        if (axis == Vector3.zero)
            axis = new Vector3(1f, 1f, 0f);
        _axisNormalized = axis.normalized;
    }

    private void Update()
    {
        // axis 방향으로 speed * dt 만큼 회전
        transform.Rotate(_axisNormalized, speed * Time.deltaTime, space);
    }
}
