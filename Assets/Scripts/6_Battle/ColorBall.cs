using UnityEngine;

public class ColorBall : MonoBehaviour
{
    private Color color;
    private float size;

    public void Init(Color c, float size)
    {
        // Set the color of the ball
        color = c;
        GetComponent<SpriteRenderer>().color = color;
        this.size = size;
    }
}
