using UnityEngine;
using System.Collections.Generic;

public class Manager : MonoBehaviour
{
    public GameObject square, player, blinky, pinky, inky, clyde;
    public int[,] mapData = new int[width, height];
    public List<SpriteRenderer> spriteRenders = new();
    public List<GameObject> dotObjects = new(); // 存储豆子对象

    const int width = 21, height = 27;
    List<string> rawData = new()
    {
        "111111111111111111111",
        "100000000010000000001",
        "101110111010111011101",
        "101110111010111011101",
        "101110111010111011101",
        "100000000000000000001",
        "101110101111101011101",
        "101110101111101011101",
        "100000100010001000001",
        "111110111010111011111",
        "111110100000001011111",
        "111110101111101011111",
        "111110101111101011111",
        "000000001111100000000",
    };

    void Awake()
    {
        player.GetComponent<PlayerAgent>().manager = this;
        blinky.GetComponent<Enemy>().manager = this;
        pinky.GetComponent<Enemy>().manager = this;
        inky.GetComponent<Enemy>().manager = this;
        clyde.GetComponent<Enemy>().manager = this;

        // 创建对称地图
        for (int i = rawData.Count - 2; i >= 0; i--)
            rawData.Add(rawData[i]);

        spriteRenders.Clear();
        dotObjects.Clear();

        // 创建墙壁和豆子的GameObject
        for (int row = 0; row < height; row++)
        {
            string rowData = rawData[row];
            for (int col = 0; col < width; col++)
            {
                float posX = 0.5f * (-width / 2 + col);
                float posY = 0.5f * (-height / 2 + row);
                Vector3 spawnPosition = new Vector3(posX, posY, 0f);

                GameObject obj = Instantiate(square, transform);
                obj.transform.localPosition = spawnPosition;
                SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();

                // 根据地图数据设置对象
                if (rowData[col] == '0') // 豆子
                {
                    obj.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
                    sr.color = Color.yellow;
                    obj.name = $"Dot_{col}_{row}";
                    dotObjects.Add(obj);
                }
                else if (rowData[col] == '1') // 墙壁
                {
                    obj.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                    sr.color = Color.white;
                    obj.name = $"Wall_{col}_{row}";
                }
                else // 空路径
                {
                    obj.transform.localScale = Vector3.zero;
                    obj.name = $"Empty_{col}_{row}";
                }

                spriteRenders.Add(sr);
                mapData[col, row] = rowData[col] - '0';
            }
        }

        // 设置玩家和幽灵的标签
        player.name = "Player";
        blinky.name = "Blinky";
        pinky.name = "Pinky";
        inky.name = "Inky";
        clyde.name = "Clyde";
    }

    public void ResetMap()
    {
        for (int i = 0; i < spriteRenders.Count; i++)
        {
            if (spriteRenders[i].transform.localScale == Vector3.zero)
            {
                spriteRenders[i].transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
                spriteRenders[i].color = Color.yellow;

                int row = i / width, col = i % width;
                if (mapData[col, row] == 2) mapData[col, row] = 0;
            }
        }
    }
}