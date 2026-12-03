using System;
using UnityEngine;

[Serializable]
public class UnitAnimations
{
    public Sprite[] Idle;
    public Sprite[] Run;
    public Sprite[] Attack;
    public Sprite Portrait;
    public float FramesPerSecond = 10f;
}

public class SpriteAnimator
{
    private SpriteRenderer spriteRenderer;
    private Sprite[] frames;
    private float framesPerSecond;
    private bool loop;
    private float timer;
    private int frame;

    public bool Finished { get; private set; }
    public bool IsBusy { get { return !loop && !Finished; } }

    public void Attach(GameObject view)
    {
        spriteRenderer = view.GetComponentInChildren<SpriteRenderer>();
        frames = null;
        Finished = true;
    }

    public void Play(Sprite[] clip, float fps)
    {
        if (clip == frames && loop)
            return;
        Begin(clip, fps, true);
    }

    public void PlayOnce(Sprite[] clip, float fps)
    {
        Begin(clip, fps, false);
    }

    public void Tick(float deltaTime)
    {
        if (spriteRenderer == null || frames == null || frames.Length == 0 || Finished)
            return;

        timer += deltaTime;
        float frameTime = 1f / framesPerSecond;
        int previousFrame = frame;

        while (timer >= frameTime)
        {
            timer -= frameTime;
            frame++;

            if (frame >= frames.Length)
            {
                if (loop)
                {
                    frame = 0;
                }
                else
                {
                    frame = frames.Length - 1;
                    Finished = true;
                    break;
                }
            }
        }

        if (frame != previousFrame)                 
            spriteRenderer.sprite = frames[frame];
    }

    private void Begin(Sprite[] clip, float fps, bool loop)
    {
        frames = clip;
        framesPerSecond = Mathf.Max(1f, fps);
        this.loop = loop;
        timer = 0f;
        frame = 0;

        Finished = frames == null || frames.Length == 0;

        if (!Finished && spriteRenderer != null)
            spriteRenderer.sprite = frames[0];
    }
}