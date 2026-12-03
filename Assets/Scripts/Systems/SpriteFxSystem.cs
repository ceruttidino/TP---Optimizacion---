using UnityEngine;

public interface IGroundDust
{
    void Puff(Vector2 position);
}

// Efectos de sprite reutilizados. Cada sheet comparte textura y material,
// así que todas las copias en pantalla entran en un solo batch.
public class SpriteFxSystem : IUpdatable, IGroundDust
{
    private const int Capacity = 40;
    private const int DustKind = 0;
    private const int SparkKind = 1;
    private const int BlastKind = 2;

    private class Slot
    {
        public SpriteRenderer View;
        public Sprite[] Frames;
        public int Count;
        public int Kind;
        public float Fps;
        public float Age;
        public float Life;
        public float Scale0;
        public float Scale1;
        public bool Used;
    }

    private class Loop
    {
        public SpriteRenderer View;
        public Vector3 Origin;
        public float Phase;
    }

    private VisualSettings settings;
    private Camera camera;
    private Slot[] slots;
    private Loop[] loops;
    private float time;

    public SpriteFxSystem(VisualSettings settings, Transform parent, Transform campfires, Camera camera)
    {
        this.settings = settings;
        this.camera = camera;
        slots = new Slot[Capacity];

        for (int i = 0; i < slots.Length; i++)
        {
            slots[i] = new Slot();
            slots[i].View = CreateRenderer(parent, "Fx", 0);
            slots[i].View.enabled = false;
        }

        BuildFires(campfires, parent);
    }

    public void Puff(Vector2 position)
    {
        if (settings == null || !IsVisible(position))
            return;

        float fps = settings.FramesPerSecond > 0f ? settings.FramesPerSecond : 16f;
        Play(settings.Dust, DustKind, position + Vector2.down * 0.12f, 0.45f, 0.45f, fps, 10, -2);
    }

    public void Spark(Vector2 position)
    {
        if (settings == null)
            return;

        Play(settings.Explosion, SparkKind, position, 0.5f, 0.5f, 22f, 10, 4);
    }

    public void Blast(Vector2 position)
    {
        if (settings == null || settings.Explosion == null)
            return;

        Play(settings.Explosion, BlastKind, position, 1f, 1.15f, 18f, settings.Explosion.Length, 5);
    }

    public void Ring(Vector2 position)
    {
        if (settings == null)
            return;

        Play(settings.Dust, SparkKind, position, 0.25f, 2.4f, 2.5f, 1, 3);
    }

    public void Clear()
    {
        for (int i = 0; i < slots.Length; i++)
            Release(slots[i]);
    }

    public void Tick(float deltaTime)
    {
        time += deltaTime;
        TickLoops();

        for (int i = 0; i < slots.Length; i++)
        {
            Slot slot = slots[i];
            if (!slot.Used)
                continue;

            slot.Age += deltaTime;
            if (slot.Age >= slot.Life)
            {
                Release(slot);
                continue;
            }

            float t = slot.Age / slot.Life;
            int frame = Mathf.Min(slot.Count - 1, (int)(slot.Age * slot.Fps));
            slot.View.sprite = slot.Frames[frame];

            float scale = Mathf.Lerp(slot.Scale0, slot.Scale1, t);
            Transform view = slot.View.transform;
            Vector3 size = view.localScale;
            float sign = size.x < 0f ? -1f : 1f;
            view.localScale = new Vector3(sign * scale, scale, 1f);

            Color color = slot.View.color;
            color.a = t < 0.65f ? 1f : 1f - (t - 0.65f) / 0.35f;
            slot.View.color = color;
        }
    }

    private void Play(Sprite[] frames, int kind, Vector2 position, float scale0, float scale1, float fps, int count, int order)
    {
        if (frames == null || frames.Length == 0 || count <= 0)
            return;

        Slot slot = Rent(kind);
        if (slot == null)
            return;

        count = Mathf.Min(count, frames.Length);
        slot.Used = true;
        slot.Frames = frames;
        slot.Count = count;
        slot.Kind = kind;
        slot.Fps = fps;
        slot.Age = 0f;
        slot.Life = Mathf.Max(0.05f, count / Mathf.Max(1f, fps));
        slot.Scale0 = scale0;
        slot.Scale1 = scale1;

        SpriteRenderer view = slot.View;
        view.sprite = frames[0];
        view.sortingOrder = order;
        view.color = Color.white;
        view.enabled = true;

        Transform transform = view.transform;
        transform.position = position;
        float flip = Random.value < 0.5f ? -scale0 : scale0;
        transform.localScale = new Vector3(flip, scale0, 1f);
        transform.rotation = Quaternion.identity;
    }

    private Slot Rent(int kind)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (!slots[i].Used)
                return slots[i];
        }

        int victim = -1;
        float oldest = -1f;
        for (int i = 0; i < slots.Length; i++)
        {
            if (kind != BlastKind && slots[i].Kind == BlastKind)
                continue;

            if (slots[i].Age > oldest)
            {
                oldest = slots[i].Age;
                victim = i;
            }
        }

        return victim >= 0 ? slots[victim] : null;
    }

    private void Release(Slot slot)
    {
        slot.Used = false;
        slot.View.enabled = false;
    }

    private void BuildFires(Transform campfires, Transform parent)
    {
        if (campfires == null || settings == null || settings.Fire == null || settings.Fire.Length == 0)
        {
            loops = new Loop[0];
            return;
        }

        UnityEngine.Rendering.Universal.Light2D[] lights = campfires.GetComponentsInChildren<UnityEngine.Rendering.Universal.Light2D>(true);
        loops = new Loop[lights.Length];

        for (int i = 0; i < lights.Length; i++)
        {
            SpriteRenderer view = CreateRenderer(parent, "Fire", 1);
            view.sprite = settings.Fire[0];
            view.transform.position = lights[i].transform.position + Vector3.up * 0.15f;
            view.transform.localScale = new Vector3(0.75f, 0.75f, 1f);

            Loop loop = new Loop();
            loop.View = view;
            loop.Origin = view.transform.position;
            loop.Phase = i * 1.7f;
            loops[i] = loop;
        }
    }

    private void TickLoops()
    {
        if (loops.Length == 0 || settings.Fire == null || settings.Fire.Length == 0)
            return;

        int length = settings.Fire.Length;
        for (int i = 0; i < loops.Length; i++)
        {
            Loop loop = loops[i];
            int frame = ((int)((time + loop.Phase) * 12f)) % length;
            if (frame < 0)
                frame += length;

            loop.View.sprite = settings.Fire[frame];

            float bob = Mathf.Sin((time + loop.Phase) * 8f) * 0.03f;
            loop.View.transform.position = loop.Origin + Vector3.up * bob;
        }
    }

    private bool IsVisible(Vector2 position)
    {
        if (camera == null)
            return true;

        Vector3 view = camera.WorldToViewportPoint(position);
        return view.z > 0f && view.x > -0.05f && view.x < 1.05f && view.y > -0.05f && view.y < 1.05f;
    }

    private static SpriteRenderer CreateRenderer(Transform parent, string name, int order)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);

        SpriteRenderer renderer = obj.AddComponent<SpriteRenderer>();
        renderer.sortingOrder = order;
        return renderer;
    }
}
