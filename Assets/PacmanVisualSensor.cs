using Unity.MLAgents.Sensors;
using Unity.MLAgents.Sensors.Reflection;
using UnityEngine;

[RequireComponent(typeof(PlayerAgent))]
public class PacmanVisualSensor : SensorComponent
{
    public PlayerAgent agent;
    public int width = 21;
    public int height = 27;
    public int channels = 7;

    private void Awake()
    {
        if (agent == null) agent = GetComponent<PlayerAgent>();
    }

    public override ISensor[] CreateSensors()
    {
        return new ISensor[] { new InternalPacmanSensor(agent, width, height, channels) };
    }

    private class InternalPacmanSensor : ISensor
    {
        private readonly PlayerAgent agent;
        private readonly int width, height, channels;

        public InternalPacmanSensor(PlayerAgent agent, int width, int height, int channels)
        {
            this.agent = agent;
            this.width = width;
            this.height = height;
            this.channels = channels;
        }

        public int[] GetObservationShape() => new int[] { channels, height, width };
        public ObservationSpec GetObservationSpec() => ObservationSpec.Visual(channels, height, width);
        public CompressionSpec GetCompressionSpec() => CompressionSpec.Default();
        public string GetName() => "PacmanVisualSensor";
        public byte[] GetCompressedObservation() => null;
        public void Update() { }
        public void Reset() { }

        public int Write(ObservationWriter writer)
        {
            if (agent.manager == null || agent.enemys == null)
            {
                // 安全初始化，全置0
                for (int c = 0; c < channels; c++)
                    for (int y = 0; y < height; y++)
                        for (int x = 0; x < width; x++)
                            writer[c, y, x] = 0f;
                return width * height * channels;
            }

            for (int y = 0; y < height; y++)
            {
                int mapY = Mathf.Clamp(y * PlayerAgent.MAP_HEIGHT / height, 0, PlayerAgent.MAP_HEIGHT - 1);
                for (int x = 0; x < width; x++)
                {
                    int mapX = Mathf.Clamp(x * PlayerAgent.MAP_WIDTH / width, 0, PlayerAgent.MAP_WIDTH - 1);

                    // Channel 0: 墙壁
                    writer[0, y, x] = agent.manager.mapData[mapX, mapY] == 1 ? 1f : 0f;

                    // Channel 1: 豆子
                    writer[1, y, x] = agent.manager.mapData[mapX, mapY] == 0 ? 1f : 0f;

                    // Channels 2-5: 四个独立的幽灵通道 (关键修改)
                    writer[2, y, x] = 0f; writer[3, y, x] = 0f;
                    writer[4, y, x] = 0f;  writer[5, y, x] = 0f;

                    // 遍历幽灵列表，检查是否有幽灵位于当前(mapX, mapY)
                    for (int i = 0; i < agent.enemys.Count; i++)
                    {
                        var e = agent.enemys[i];
                        if (e.curPos.x == mapX && e.curPos.y == mapY) writer[2 + i, y, x] = 1f;
                    }

                    // Channel 6: 玩家自身
                    writer[6, y, x] = (agent.curPos.x == mapX && agent.curPos.y == mapY) ? 1f : 0f;
                }
            }

            return width * height * channels;
        }
    }
}
