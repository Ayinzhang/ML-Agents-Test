using UnityEngine;
using System.Collections.Generic;

public class Manager : MonoBehaviour
{
    public GameObject square, player, blinky, pinky, inky, clyde;
    public int[,] mapData = new int[width, height];
    public List<SpriteRenderer> spriteRenders = new();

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

    void OnEnable()
    {
        player.GetComponent<PlayerAgent>().manager = this;
        blinky.GetComponent<Enemy>().manager = this; pinky.GetComponent<Enemy>().manager = this;
        inky.GetComponent<Enemy>().manager = this; clyde.GetComponent<Enemy>().manager = this;
        for (int i = rawData.Count - 2; i >= 0; i--) rawData.Add(rawData[i]);

        spriteRenders.Clear(); int cnt = 0;
        for (int row = 0; row < height; row++)
        {
            string rowData = rawData[row];
            for (int col = 0; col < width; col++)
            {
                float posX = 0.5f * (-width / 2 + col);
                float posY = 0.5f * (-height / 2 + row);
                Vector3 spawnPosition = new Vector3(posX, posY, 0f);

                GameObject obj = Instantiate(square, transform); obj.transform.localPosition = spawnPosition;
                SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();

                if (rowData[col] == '0')
                {
                    obj.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
                    sr.color = Color.yellow; cnt++;
                }
                else { obj.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f); sr.color = Color.white; }
                spriteRenders.Add(sr); mapData[col, row] = rowData[col] - '0';
            }
        }
    }

    public void ResetMap()
    {
        for(int i = 0; i < spriteRenders.Count; i++)
            if (spriteRenders[i].transform.localScale == Vector3.zero)
                spriteRenders[i].transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);

        for (int row = 0; row < height; row++)
            for (int col = 0; col < width; col++)
                if (mapData[col, row] == 2) mapData[col, row] = 0;
    }
}
