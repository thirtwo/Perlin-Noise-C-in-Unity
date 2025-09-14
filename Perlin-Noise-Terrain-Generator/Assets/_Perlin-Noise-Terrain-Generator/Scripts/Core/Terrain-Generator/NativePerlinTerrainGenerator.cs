using thirtwo.NativeBridge.PerlinNoise;

namespace thirtwo.Core.MeshGenerator
{
    public sealed class NativePerlinTerrainGenerator : PerlinNoiseTerrainBase
    {
        #region Standart Unity Callbacks
        private void Awake()
        {
            PerlinNoiseBridge.InitPerlin();
        }
        #endregion

        #region Perlin Noise Terrain Base Methods
        protected override float GetPerlinNoise(float x, float y, float z)
        {
            return PerlinNoiseBridge.GetPerlinNoise(x, y, z);
        }
        #endregion
    }
}
