using UnityEngine;

public class HorseController : MonoBehaviour
{
    private float currentDistance = 0f;
    private float startPosX = -5f;
    private float finishLineX = 8f;

    private SpriteRenderer spriteRenderer;
    private Sprite[] frames;
    private int currentFrame = 0;
    private float frameTimer = 0f;
    private const float FRAME_RATE = 1f / 15f;

    void Start()
    {
        startPosX = transform.position.x;
        SetupSprite();
        LoadFrames();
    }

    void SetupSprite()
    {
        GameObject spriteObj = new GameObject("HorseSprite");
        spriteObj.transform.SetParent(transform);
        spriteObj.transform.localPosition = Vector3.zero;
        spriteObj.transform.localScale = new Vector3(0.07f, 0.07f, 1f);

        spriteRenderer = spriteObj.AddComponent<SpriteRenderer>();
        spriteRenderer.sortingOrder = 5;
    }

    void LoadFrames()
    {
        frames = new Sprite[15];
        int loaded = 0;

        for (int i = 0; i < 15; i++)
        {
            string frameName = $"Horse/gif-horse-102.gif_frame_{i:D5}";
            Texture2D tex = Resources.Load<Texture2D>(frameName);

            if (tex != null)
            {
                Texture2D readable = MakeReadable(tex);
                Texture2D cleanTex = RemoveWhiteBackground(readable);
                frames[i] = Sprite.Create(cleanTex,
                    new Rect(0, 0, cleanTex.width, cleanTex.height),
                    new Vector2(0.5f, 0.3f));
                loaded++;
            }
            else
            {
                Debug.LogWarning($"Không tìm thấy: {frameName}");
            }
        }

        Debug.Log($"Loaded {loaded}/15 frames");
        if (frames[0] != null)
            spriteRenderer.sprite = frames[0];
    }

    Texture2D MakeReadable(Texture2D source)
    {
        RenderTexture rt = RenderTexture.GetTemporary(source.width, source.height, 0,
            RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
        Graphics.Blit(source, rt);
        RenderTexture prev = RenderTexture.active;
        RenderTexture.active = rt;
        Texture2D result = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
        result.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
        result.Apply();
        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);
        return result;
    }

    Texture2D RemoveWhiteBackground(Texture2D source)
    {
        Color[] pixels = source.GetPixels();
        for (int i = 0; i < pixels.Length; i++)
        {
            Color c = pixels[i];
            // Chỉ xóa pixel trắng/gần trắng (nền) — ngưỡng cao 0.78
            // Ngựa nâu có brightness ~0.35, an toàn
            if (c.r > 0.78f && c.g > 0.78f && c.b > 0.78f)
                pixels[i] = Color.clear;
        }
        source.SetPixels(pixels);
        source.Apply();
        return source;
    }

    void Update()
    {
        if (frames == null || frames.Length == 0) return;

        frameTimer += Time.deltaTime;
        if (frameTimer >= FRAME_RATE)
        {
            frameTimer -= FRAME_RATE;
            currentFrame = (currentFrame + 1) % frames.Length;
            if (frames[currentFrame] != null)
                spriteRenderer.sprite = frames[currentFrame];
        }
    }

    public void Boost(float distance)
    {
        currentDistance += distance;
        transform.position = new Vector3(
            startPosX + currentDistance,
            transform.position.y,
            transform.position.z);

        if (currentDistance >= finishLineX - startPosX)
            Debug.Log($"🏆 {gameObject.name} VỀ ĐÍCH!");
    }
}