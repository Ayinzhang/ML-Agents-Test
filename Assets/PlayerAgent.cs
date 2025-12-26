using System.Collections.Generic;
using Unity.MLAgents;
using UnityEngine;

public class PlayerAgent : Agent
{
    public Manager manager;
    public float speed = 0.5f, hor, ver;
    public Vector2Int curPos, curDir;

    int tmp;
    List<bool> dots = new(); List<Enemy> enemys = new();
    Vector2Int[] enemyPos = { new Vector2Int(1, 1), new Vector2Int(1, 25), new Vector2Int(19, 1), new Vector2Int(19, 25) };
    Vector2Int[] dp = { new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(1, 0), new Vector2Int(-1, 0) };
    Dictionary<Vector2Int, int> mp = new();

    public override void OnEpisodeBegin()
    {
        tmp = 0; curPos = new Vector2Int(7, 13);
        transform.localPosition = new Vector3(-1.5f, 0, 0);

        manager.ResetMap();
        int cnt = 0; mp.Clear(); dots.Clear(); enemys.Clear();
        for (int i = 0; i < 27; i++)
            for (int j = 0; j < 21; j++)
                if (manager.mapData[j, i] == 0)
                {
                    dots.Add(true);
                    mp.Add(new Vector2Int(j, i), cnt++);
                }

        var enemyObjs = new GameObject[] { manager.blinky, manager.pinky, manager.inky, manager.clyde };
        // Fisher-Yates洗牌算法
        for (int i = 3; i > 0; i--)
        {
            int randIndex = Random.Range(0, i + 1);
            Vector2Int temp = enemyPos[i];
            enemyPos[i] = enemyPos[randIndex];
            enemyPos[randIndex] = temp;
        }
        for (int i = 0; i < 4; i++) 
        {
            Enemy enemy = enemyObjs[i].GetComponent<Enemy>(); enemys.Add(enemy); enemy.curPos = enemyPos[i];
            enemy.transform.localPosition = new Vector3(0.5f * (-21 / 2 + enemy.curPos.x), 0.5f * (-27 / 2 + enemy.curPos.y), 0f);
        }
    }

    public override void CollectObservations(Unity.MLAgents.Sensors.VectorSensor sensor)
    {
        sensor.AddObservation(curPos);
        for(int i = 0; i < 4; i++) sensor.AddObservation(enemys[i].curPos);

        int groupCount = 28, dotsPerGroup = 8;
        for (int group = 0; group < groupCount; group++)
        {
            uint bitMask = 0;
            for (int i = 0; i < dotsPerGroup; i++)
            {
                int dotIndex = group * dotsPerGroup + i;
                if (dots[dotIndex]) bitMask |= (1u << i);
            }

            float encodedValue = bitMask / 255f;
            sensor.AddObservation(encodedValue);
        }
    }

    public override void Heuristic(in Unity.MLAgents.Actuators.ActionBuffers actionsOut)
    {
        var continuousActionsOut = actionsOut.ContinuousActions;
        continuousActionsOut[0] = Input.GetAxis("Horizontal");
        continuousActionsOut[1] = Input.GetAxis("Vertical");
    }

    public override void OnActionReceived(Unity.MLAgents.Actuators.ActionBuffers actionBuffers)
    {
        var moveAction = actionBuffers.ContinuousActions;
        hor = moveAction[0]; ver = moveAction[1];

        Vector2Int moveDirection = Vector2Int.zero;
        if (Mathf.Abs(hor) > Mathf.Abs(ver))
        {
            if (hor > 0) moveDirection = Vector2Int.right;
            else if (hor < 0) moveDirection = Vector2Int.left;
        }
        else if (ver > 0) moveDirection = Vector2Int.up;
        else if (ver < 0) moveDirection = Vector2Int.down;

        if (moveDirection == Vector2Int.zero) return;
        else curDir = moveDirection;

        Vector2Int tarPos = curPos + moveDirection;
        tarPos.x = (tarPos.x + 21) % 21; tarPos.y = (tarPos.y + 27) % 27;
        switch (manager.mapData[tarPos.x, tarPos.y])
        {
            case 0:
                manager.mapData[tarPos.x, tarPos.y] = 2;
                manager.spriteRenders[tarPos.x + 21 * tarPos.y].transform.localScale = Vector3.zero;
                dots[mp[tarPos]] = false; AddReward(1f);
                curPos = tarPos;
                transform.localPosition = new Vector3(0.5f * (-21 / 2 + curPos.x), 0.5f * (-27 / 2 + curPos.y), 0f);
                break;
            case 2:
                curPos = tarPos;
                transform.localPosition = new Vector3(0.5f * (-21 / 2 + curPos.x), 0.5f * (-27 / 2 + curPos.y), 0f);
                break;
        }

        if (++tmp > 1) tmp = 0;
        else for (int i = 0; i < enemys.Count; i++) enemys[i].Tick();

        for (int i = 0; i < 4; i++)
            if (curPos == enemys[i].curPos) EndEpisode();
    }
}
