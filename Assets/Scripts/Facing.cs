using UnityEngine;

public static class Facing
{
    private const float SpriteAngleOffset = -90f;

    public static void Rotate(Transform target, Vector2 direction)
    {

        if (direction.sqrMagnitude < 0.0001f)
            return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + SpriteAngleOffset;
        target.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    public static void FaceHorizontally(Transform view, Vector2 direction)
    {
        if (direction.x > -0.01f && direction.x < 0.01f)
            return;                                         

        float sign = direction.x < 0f ? -1f : 1f;
        Vector3 scale = view.localScale;

        if (Mathf.Sign(scale.x) == sign)
            return;                                         

        scale.x = Mathf.Abs(scale.x) * sign;
        view.localScale = scale;
    }
}