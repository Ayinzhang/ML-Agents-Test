using UnityEngine;

[RequireComponent(typeof(PlayerAgent))]
public class PacmanCNNDebug : MonoBehaviour
{
    public PlayerAgent agent;
    public int cnnWidth = 21, cnnHeight = 27;
    public int channels = 4;
    public bool showDebug = true;

    private Texture2D debugTexture;

    void Start()
    {
        if (agent == null) agent = GetComponent<PlayerAgent>();
        debugTexture = new Texture2D(cnnWidth, cnnHeight, TextureFormat.RGB24, false);
    }

    void Update()
    {
        if (!showDebug || agent.manager == null || agent.enemys == null) return;

        for (int y = 0; y < cnnHeight; y++)
        {
            int mapY = Mathf.Clamp(y * PlayerAgent.MAP_HEIGHT / cnnHeight, 0, PlayerAgent.MAP_HEIGHT - 1);
            for (int x = 0; x < cnnWidth; x++)
            {
                int mapX = Mathf.Clamp(x * PlayerAgent.MAP_WIDTH / cnnWidth, 0, PlayerAgent.MAP_WIDTH - 1);

                float r = agent.manager.mapData[mapX, mapY] == 1 ? 1f : 0f; // wall
                float g = agent.manager.mapData[mapX, mapY] == 0 ? 1f : 0f; // dot
                float b = 0f;
                foreach (var e in agent.enemys)
                    if (e != null && e.curPos.x == mapX && e.curPos.y == mapY)
                        b = 1f;
                float a = (agent.curPos.x == mapX && agent.curPos.y == mapY) ? 1f : 0f; // pacman
                debugTexture.SetPixel(x, y, new Color(r, g, b, a));
            }
        }
        debugTexture.Apply();
    }

    void OnGUI()
    {
        if (showDebug)
        {
            GUI.DrawTexture(new Rect(10, 10, 5 * cnnWidth, 5 * cnnHeight), debugTexture);
        }
    }
}
