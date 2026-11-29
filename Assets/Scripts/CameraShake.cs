using UnityEngine;

// NUEVO: sacude la cámara un ratito y la devuelve a su lugar
public class CameraShake : IUpdatable
{
    private Transform camera;
    private Vector3 basePosition;
    private float strength;
    private float duration;
    private float timer;

    public CameraShake(Transform camera)
    {
        this.camera = camera;
        basePosition = camera.position;
    }

    public void Shake(float strength, float duration)
    {
        // Si ya hay un sacudón más fuerte en curso, no lo pisamos con uno más débil
        if (timer > 0f && strength < strength)
            return;

        this.strength = strength;
        this.duration = duration;
        timer = duration;
    }

    public void Tick(float deltaTime)
    {
        if (timer <= 0f)
            return;

        timer -= deltaTime;
        if (timer <= 0f)
        {
            camera.position = basePosition; // terminó: vuelve exacto a su lugar
            return;
        }

        // Cada frame se corre a un punto al azar; el sacudón se va apagando con el tiempo
        float fade = timer / duration;
        Vector2 offset = Random.insideUnitCircle * strength * fade;
        camera.position = basePosition + new Vector3(offset.x, offset.y, 0f);
    }
}