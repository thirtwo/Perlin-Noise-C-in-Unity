using UnityEngine;
using thirtwo.Core.Data;

namespace thirtwo.Core.MeshGenerator
{
    public abstract class PerlinNoiseTerrainBase : MonoBehaviour, ITerrainGenerator
    {
        #region Variables
        [SerializeField] protected TerrainDataSO terrainDataSO;
        #endregion

        #region Editor Only
#if UNITY_EDITOR
        [ContextMenu("Generate Terrain")]
        private void GenerateTerrainWithTimeCalculation()
        {
            var time = Time.realtimeSinceStartup;
            GenerateTerrain();
            time = Time.realtimeSinceStartup - time;
            Debug.Log($"Terrain generated in {this.GetType().Name} class, {time} ms");
        }
#endif
        #endregion

        #region Perlin Noise Terrain Base Methods
        protected abstract float GetPerlinNoise(float x, float y, float z);
        #endregion

        #region ITerrainGenerator Implementation
        public virtual void GenerateTerrain()
        {
            var size = terrainDataSO.PerlinData.VolumeSize;
            var noiseScale = terrainDataSO.PerlinData.Scale;
            var threshold = terrainDataSO.PerlinData.Threshold;

            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
                {
                    for (int z = 0; z < size; z++)
                    {

                        float noiseValue =
                            GetPerlinNoise(
                                x * noiseScale,
                                y * noiseScale,
                                z * noiseScale);
                        if (noiseValue >= threshold)
                        {
                            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
                            block.transform.position = new Vector3(x, y, z);
                        }
                    }
                }
            }
        }
        #endregion
    }
}
