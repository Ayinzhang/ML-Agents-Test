using System.Collections.Generic;
using Unity.MLAgents.Integrations.Match3;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Manager manager;
    public enum Type { Blinky, Pinky, Inky, Clyde };
    public Type type;
    public Vector2Int curPos;

    PlayerAgent playerAgent;
    Enemy tmpEnemy;
    Vector2Int playerPos, tmpPos;
    Vector2Int[] dp = { new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(1, 0), new Vector2Int(-1, 0) };

    void Start()
    {
        playerAgent = manager.player.GetComponent<PlayerAgent>();
        tmpEnemy = manager.blinky.GetComponent<Enemy>();
    }

    public void Tick()
    {
        playerPos = playerAgent.curPos;
        switch (type)
        {
            case Type.Blinky:
                curPos = FindNext(playerPos);
                break;
            case Type.Pinky:
                curPos = FindNext(playerPos + 4 * playerAgent.curDir);
                break;
            case Type.Inky:
                curPos = FindNext(2 * (playerPos + 2 * playerAgent.curDir - tmpEnemy.curPos) + tmpEnemy.curPos);
                break;
            case Type.Clyde:
                if (Vector2Int.Distance(curPos, playerPos) > 8)
                    curPos = FindNext(playerPos);
                else
                    curPos = FindNext(new Vector2Int(19, 25));
                break;
        }
        transform.localPosition = new Vector3(0.5f * (-21 / 2 + curPos.x), 0.5f * (-27 / 2 + curPos.y), 0f);
    }

    Vector2Int FindNext(Vector2Int tarPos)
    {
        int num = 114514, tmp = 0; Vector2Int tmpPos = curPos;
        Dictionary<Vector2Int, bool> b = new(); b.Add(curPos, true);
        Queue<Vector3Int> q = new(); q.Enqueue(new Vector3Int(curPos.x, curPos.y, -1));
        while (q.Count > 0)
        {
            Vector3Int info = q.Dequeue();
            Vector2Int pos = new Vector2Int(info.x, info.y); int index = info.z;
            for (int i = 0; i < 4; i++)
            {
                Vector2Int nextPos = pos + dp[i];
                nextPos.x = (nextPos.x + 21) % 21; nextPos.y = (nextPos.y + 27) % 27;
                if (manager.mapData[nextPos.x, nextPos.y] == 1 || b.ContainsKey(nextPos)) continue;
                int dist = Mathf.Abs(nextPos.x - tarPos.x) + Mathf.Abs(nextPos.y - tarPos.y);
                b.Add(nextPos, true); q.Enqueue(new Vector3Int(nextPos.x, nextPos.y, index == -1 ? i : index));
                if (dist < num) { num = dist; tmp = index == -1 ? i : index; }
            }
            if (q.Count == 0)
            {
                var ans = curPos + dp[tmp];
                ans.x = (ans.x + 21) % 21; ans.y = (ans.y + 27) % 27;
                return ans;
            }
        }
        return curPos;
    }
}
