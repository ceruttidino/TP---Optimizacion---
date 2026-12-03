using UnityEngine;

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
        if (timer > 0f && strength < this.strength)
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
            camera.position = basePosition;
            return;
        }

        float fade = timer / duration;
        Vector2 offset = Random.insideUnitCircle * strength * fade;
        camera.position = basePosition + new Vector3(offset.x, offset.y, 0f);
    }
}