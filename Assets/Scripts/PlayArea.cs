using UnityEngine;

public class PlayArea
{
    public Rect Visible { get; private set; } 
    public Rect Playable { get; private set; } 

    public PlayArea(Camera camera, float bottomBarScreenFraction)
    {
        float height = camera.orthographicSize * 2f;
        float width = height * camera.aspect;
        Vector2 center = camera.transform.position;

        Visible = new Rect(center.x - width / 2f, center.y - height / 2f, width, height);

        float barHeight = height * bottomBarScreenFraction;
        Playable = new Rect(Visible.xMin, Visible.yMin + barHeight, width, height - barHeight);
    }

    public Vector2 RandomPointOutside(float margin)
    {
        Rect area = new Rect(Visible.xMin - margin, Visible.yMin - margin,
                             Visible.width + margin * 2f, Visible.height + margin * 2f);

        float perimeter = (area.width + area.height) * 2f;
        float distance = Random.value * perimeter;

        if (distance < area.width)                                  
            return new Vector2(area.xMin + distance, area.yMax);
        distance -= area.width;

        if (distance < area.height)                                
            return new Vector2(area.xMax, area.yMax - distance);
        distance -= area.height;

        if (distance < area.width)                                  
            return new Vector2(area.xMax - distance, area.yMin);
        distance -= area.width;

        return new Vector2(area.xMin, area.yMin + distance);        
    }
}