using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    private Dictionary<string, HorseController> horses = new Dictionary<string, HorseController>();
    private Transform[] lanePositions;
    private Sprite grassSprite;
    
    private string[] countries = {
        "usa", "indonesia", "brazil", "mexico", "pakistan",
        "philippines", "russia", "vietnam", "bangladesh", "egypt", "thailand"
    };
    
    private const float FLAG_WIDTH  = 0.55f;
    private const float FLAG_HEIGHT = 0.37f;

    void Awake()
    {
        Instance = this;
        grassSprite = Resources.Load<Sprite>("Sprites/grass");
    }
    
    void Start()
    {
        CreateScene();
        SpawnAllHorses();
    }
    
    void CreateScene()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            cam = camObj.AddComponent<Camera>();
            camObj.AddComponent<AudioListener>();
        }
        cam.orthographic = true;
        cam.orthographicSize = 6;
        cam.backgroundColor = new Color(0.02f, 0.02f, 0.1f);
        cam.transform.position = new Vector3(0, 0, -10);
        
        // Background cỏ chiếm 2/3 khung hình, dịch xuống chừa chỗ tên kênh TikTok
GameObject bg = new GameObject("Background");
SpriteRenderer bgSR = bg.AddComponent<SpriteRenderer>();
bgSR.sprite = grassSprite;
float camHeight = Camera.main.orthographicSize * 2f;
float camWidth = camHeight * Camera.main.aspect;
float spriteWidth = grassSprite.bounds.size.x;
float spriteHeight = grassSprite.bounds.size.y;
bg.transform.localScale = new Vector3(camWidth / spriteWidth, (camHeight * 2f / 3f) / spriteHeight, 1f);
bg.transform.position = new Vector3(0, camHeight * 0.1f, 2);
        
        CreateQuad("FinishLine", new Vector3(8, 0, -1), new Vector3(0.2f, 12, 1), Color.yellow);
        CreateQuad("StartLine", new Vector3(-7, 0, -1), new Vector3(0.2f, 12, 1), Color.green);
        
        float startY = 5f;
        float spacing = 1f;
        lanePositions = new Transform[11];
        
        for (int i = 0; i < 11; i++)
        {
            GameObject lane = CreateQuad($"Lane_{i+1}", new Vector3(0, startY - (i * spacing), -0.5f), new Vector3(16, 0.05f, 1), new Color(1, 1, 1, 0.3f));
            lanePositions[i] = lane.transform;
        }
    }
    
    GameObject CreateQuad(string name, Vector3 pos, Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Quad);
        obj.name = name;
        obj.transform.position = pos;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().material.color = color;
        return obj;
    }
    
    void SpawnAllHorses()
    {
        for (int i = 0; i < countries.Length && i < lanePositions.Length; i++)
        {
            SpawnHorse(countries[i], lanePositions[i].position.y + 0.3f);
        }
        Debug.Log("11 ngua da vao duong dua!");
    }
    
    void SpawnHorse(string country, float yPos)
    {
        GameObject horseObj = new GameObject($"Horse_{country}");
        horseObj.transform.position = new Vector3(-5f, yPos, -2f);

        Sprite loadedFlag = Resources.Load<Sprite>($"Flags/{country}");

        GameObject flag = new GameObject("Flag");
        flag.transform.SetParent(horseObj.transform);
        flag.transform.localPosition = new Vector3(-1.0f, 0f, -1.9f);
        SpriteRenderer flagSR = flag.AddComponent<SpriteRenderer>();

        if (loadedFlag != null)
        {
            flagSR.sprite = loadedFlag;
            float pixelsPerUnit = loadedFlag.pixelsPerUnit;
            float texW = loadedFlag.rect.width  / pixelsPerUnit;
            float texH = loadedFlag.rect.height / pixelsPerUnit;
            flag.transform.localScale = new Vector3(FLAG_WIDTH / texW, FLAG_HEIGHT / texH, 1f);
        }
        else
        {
            flagSR.sprite = CreateRoundedRect(64, 48, 8);
            flagSR.color = GetColor(country);
            flag.transform.localScale = new Vector3(FLAG_WIDTH, FLAG_HEIGHT, 1f);
        }

        GameObject flagBorder = new GameObject("FlagBorder");
        flagBorder.transform.SetParent(horseObj.transform);
        flagBorder.transform.localPosition = new Vector3(-1.0f, 0f, -0.05f);
        flagBorder.transform.localScale = new Vector3(FLAG_WIDTH + 0.04f, FLAG_HEIGHT + 0.04f, 1f);
        SpriteRenderer borderSR = flagBorder.AddComponent<SpriteRenderer>();
        borderSR.sprite = CreateRoundedRect(64, 48, 8);
        borderSR.color = Color.white;

        HorseController hc = horseObj.AddComponent<HorseController>();
        horses.Add(country, hc);
    }
    
    Color GetColor(string country)
    {
        return country switch
        {
            "usa" => new Color(0f, 0.16f, 0.41f),
            "indonesia" => Color.red,
            "brazil" => new Color(1f, 0.87f, 0f),
            "vietnam" => new Color(0.85f, 0.15f, 0.11f),
            "thailand" => new Color(0.89f, 0f, 0.35f),
            "philippines" => new Color(0f, 0.22f, 0.66f),
            "russia" => new Color(0f, 0.75f, 1f),
            "mexico" => new Color(0.89f, 0.29f, 0.12f),
            "pakistan" => new Color(0.01f, 0.25f, 0.11f),
            "bangladesh" => new Color(0f, 0.42f, 0.31f),
            "egypt" => new Color(0.81f, 0.07f, 0.15f),
            _ => Color.gray
        };
    }
    
    Sprite CreateRoundedRect(int width, int height, int radius)
    {
        Texture2D tex = new Texture2D(width, height);
        Color[] pixels = new Color[width * height];
        
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                bool inCorner = false;
                
                if (x < radius && y > height - radius)
                    inCorner = (Vector2.Distance(new Vector2(x, y), new Vector2(radius, height - radius)) > radius);
                else if (x > width - radius && y > height - radius)
                    inCorner = (Vector2.Distance(new Vector2(x, y), new Vector2(width - radius, height - radius)) > radius);
                else if (x < radius && y < radius)
                    inCorner = (Vector2.Distance(new Vector2(x, y), new Vector2(radius, radius)) > radius);
                else if (x > width - radius && y < radius)
                    inCorner = (Vector2.Distance(new Vector2(x, y), new Vector2(width - radius, radius)) > radius);
                
                if (inCorner)
                    pixels[y * width + x] = Color.clear;
                else
                    pixels[y * width + x] = Color.white;
            }
        }
        
        tex.SetPixels(pixels);
        tex.Apply();
        tex.filterMode = FilterMode.Point;
        return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f));
    }
    
    public void BoostCountry(string country, float amount)
    {
        if (horses.ContainsKey(country))
        {
            horses[country].Boost(amount);
        }
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) BoostCountry("vietnam", 0.2f);
        if (Input.GetKeyDown(KeyCode.Alpha2)) BoostCountry("usa", 0.2f);
        if (Input.GetKeyDown(KeyCode.Alpha3)) BoostCountry("indonesia", 0.2f);
        if (Input.GetKeyDown(KeyCode.Alpha4)) BoostCountry("brazil", 0.2f);
        if (Input.GetKeyDown(KeyCode.Alpha5)) BoostCountry("mexico", 0.2f);
        if (Input.GetKeyDown(KeyCode.Alpha6)) BoostCountry("pakistan", 0.2f);
        if (Input.GetKeyDown(KeyCode.Alpha7)) BoostCountry("philippines", 0.2f);
        if (Input.GetKeyDown(KeyCode.Alpha8)) BoostCountry("russia", 0.2f);
        if (Input.GetKeyDown(KeyCode.Alpha9)) BoostCountry("bangladesh", 0.2f);
        if (Input.GetKeyDown(KeyCode.Alpha0)) BoostCountry("egypt", 0.2f);
        if (Input.GetKeyDown(KeyCode.Space)) BoostCountry("thailand", 0.2f);
    }
}