using UnityEngine;

// NUEVO: gira un objeto para que "mire" hacia una dirección
public static class Facing
{
    // Si tus sprites miran hacia ARRIBA dejalo en -90. Si miran hacia la DERECHA, poné 0.
    private const float SpriteAngleOffset = -90f;

    public static void Rotate(Transform target, Vector2 direction)
    {
        // Sin dirección (ya llegó o está encima) no giramos, si no se "resetea" a 0 grados
        if (direction.sqrMagnitude < 0.0001f)
            return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + SpriteAngleOffset;
        target.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}