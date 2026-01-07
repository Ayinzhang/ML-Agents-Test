using System.Collections.Generic;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using UnityEngine;

public class PlayerAgent : Agent
{
    public Manager manager;
    public Vector2Int curPos, curDir;
    public int moveAction;

    public List<Enemy> enemys = new();
    public Vector2Int[] enemyPos = { new Vector2Int(1, 1), new Vector2Int(1, 25), new Vector2Int(19, 1), new Vector2Int(19, 25) };
    Vector2Int[] dp = { new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(1, 0), new Vector2Int(-1, 0) };

    public const int MAP_WIDTH = 21;
    public const int MAP_HEIGHT = 27;

    int tmp, steps, wallsHit, dotsEaten, ul, ur, dl, dr;

    Dictionary<Vector2Int, int> dis = new();

    void Start()
    {
        dis.Clear();

        for (int sy = 0; sy < MAP_HEIGHT; sy++)
        {
            for (int sx = 0; sx < MAP_WIDTH; sx++)
            {
                if (manager.mapData[sx, sy] == 1) continue;

                Vector2Int start = new(sx, sy);
                int sid = sx + sy * MAP_WIDTH;

                Queue<Vector2Int> q = new();
                Dictionary<Vector2Int, int> dist = new();

                q.Enqueue(start); dist[start] = 0;

                while (q.Count > 0)
                {
                    Vector2Int cur = q.Dequeue();
                    int d = dist[cur];

                    int tid = cur.x + cur.y * MAP_WIDTH;
                    dis[new Vector2Int(sid, tid)] = d;

                    foreach (var dir in dp)
                    {
                        Vector2Int next = cur + dir;

                        next.x = (next.x + MAP_WIDTH) % MAP_WIDTH;
                        next.y = (next.y + MAP_HEIGHT) % MAP_HEIGHT;

                        if (manager.mapData[next.x, next.y] == 1) continue;

                        if (dist.ContainsKey(next)) continue;

                        dist[next] = d + 1; q.Enqueue(next);
                    }
                }
            }
        }
    }

    public override void OnEpisodeBegin()
    {
        tmp = steps = wallsHit = dotsEaten = 0; ul = ur = dl = dr = 49; manager.ResetMap(); enemys.Clear();
        curPos = new Vector2Int(7, 13); transform.localPosition = new Vector3(-1.5f, 0, 0);
        manager.mapData[curPos.x, curPos.y] = 2; 
        manager.spriteRenders[curPos.x + MAP_WIDTH * curPos.y].transform.localScale = Vector3.zero;
        AddReward(++dotsEaten / 214f);

        var enemyObjs = new GameObject[] { manager.blinky, manager.pinky, manager.inky, manager.clyde };
        for (int i = 3; i >= 0; i--)
        {
            int randIndex = Random.Range(0, i + 1);
            var tmpPos = enemyPos[i];
            enemyPos[i] = enemyPos[randIndex];
            enemyPos[randIndex] = tmpPos;
        }

        for (int i = 0; i < 4; i++)
        {
            var enemy = enemyObjs[i].GetComponent<Enemy>();
            enemys.Add(enemy);
            enemy.curPos = enemyPos[i];
            enemy.transform.localPosition = new Vector3(0.5f * (-MAP_WIDTH / 2 + enemy.curPos.x), 0.5f * (-MAP_HEIGHT / 2 + enemy.curPos.y), 0f);
        }
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var discreteActionsOut = actionsOut.DiscreteActions;
        discreteActionsOut[0] = 0;
        if (Input.GetKey(KeyCode.W)) discreteActionsOut[0] = 1;
        if (Input.GetKey(KeyCode.S)) discreteActionsOut[0] = 2;
        if (Input.GetKey(KeyCode.A)) discreteActionsOut[0] = 3;
        if (Input.GetKey(KeyCode.D)) discreteActionsOut[0] = 4;
    }

    public override void OnActionReceived(ActionBuffers actionsOut)
    {
        steps++; moveAction = actionsOut.DiscreteActions[0];

        Vector2Int moveDir = Vector2Int.zero;
        switch (moveAction)
        {
            case 1: moveDir = Vector2Int.up; break;
            case 2: moveDir = Vector2Int.down; break;
            case 3: moveDir = Vector2Int.left; break;
            case 4: moveDir = Vector2Int.right; break;
        }

        if (moveDir == Vector2Int.zero) return;
        curDir = moveDir;

        Vector2Int tarPos = curPos + moveDir;
        tarPos.x = (tarPos.x + MAP_WIDTH) % MAP_WIDTH;
        tarPos.y = (tarPos.y + MAP_HEIGHT) % MAP_HEIGHT;

        switch (manager.mapData[tarPos.x, tarPos.y])
        {
            case 0: // dot
                manager.mapData[tarPos.x, tarPos.y] = 2;
                manager.spriteRenders[tarPos.x + MAP_WIDTH * tarPos.y].transform.localScale = Vector3.zero;
                curPos = tarPos;
                transform.localPosition = new Vector3(0.5f * (-MAP_WIDTH / 2 + curPos.x), 0.5f * (-MAP_HEIGHT / 2 + curPos.y), 0f);
                AddReward(++dotsEaten / 214f);
                if (dotsEaten == 214) EndPacmanEpisode(10f);
                else if (curPos.x * 2 + 1 < MAP_WIDTH && curPos.y * 2 + 1 < MAP_HEIGHT) AddReward(--dl == 0 ? 5 : dl == 5 ? 2 : dl == 10 ? 1 : 0);
                else if (curPos.x * 2 + 1 > MAP_WIDTH && curPos.y * 2 + 1 < MAP_HEIGHT) AddReward(--dr == 0 ? 5 : dr == 5 ? 2 : dr == 10 ? 1 : 0);
                else if (curPos.x * 2 + 1 < MAP_WIDTH && curPos.y * 2 + 1 > MAP_HEIGHT) AddReward(--ul == 0 ? 5 : ul == 5 ? 2 : ul == 10 ? 1 : 0);
                else if (curPos.x * 2 + 1 > MAP_WIDTH && curPos.y * 2 + 1 > MAP_HEIGHT) AddReward(--ur == 0 ? 5 : ur == 5 ? 2 : ur == 10 ? 1 : 0);
                break;

            case 1: // wall
                wallsHit++;
                AddReward(-0.01f);
                break;

            case 2: // empty
                curPos = tarPos;
                transform.localPosition = new Vector3(0.5f * (-MAP_WIDTH / 2 + curPos.x), 0.5f * (-MAP_HEIGHT / 2 + curPos.y), 0f);
                break;
        }

        if (++tmp > dotsEaten / 100 + 1) tmp = 0;
        else for (int i = 0; i < enemys.Count; i++) enemys[i].Tick();

        int minGhostDist = 114514;
        for (int i = 0; i < enemys.Count; i++)
        {
            int aid = curPos.x + curPos.y * MAP_WIDTH, bid = enemys[i].curPos.x + enemys[i].curPos.y * MAP_WIDTH;
            if (!dis.TryGetValue(new Vector2Int(aid, bid), out int dist)) dist = 114514;
            if (dist == 0) EndPacmanEpisode();
            else if (dist < minGhostDist) minGhostDist = dist;
        }
        AddReward(-0.01f * Mathf.Max(0, 3 - minGhostDist));
    }

    public void EndPacmanEpisode(float v = 0)
    {
        var statsRecorder = Academy.Instance.StatsRecorder;
        statsRecorder.Add("Pacman/DotsEaten", dotsEaten);
        statsRecorder.Add("Pacman/WallHitRate", (float)wallsHit / steps);
        AddReward(v); EndEpisode();
    }
}
