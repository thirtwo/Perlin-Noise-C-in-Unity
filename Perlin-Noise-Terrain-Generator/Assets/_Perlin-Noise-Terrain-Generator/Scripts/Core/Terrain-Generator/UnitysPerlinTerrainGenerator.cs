using thirtwo.NativeBridge.PerlinNoise;
using UnityEngine;

namespace thirtwo.Core.MeshGenerator
{
    public sealed class UnitysPerlinTerrainGenerator : PerlinNoiseTerrainBase
    {
        #region Perlin Noise Terrain Base Methods
        protected override float GetPerlinNoise(float x, float y, float z)
        {
            float xy = Mathf.PerlinNoise(x, y);
            float yz = Mathf.PerlinNoise(y, z);
            float xz = Mathf.PerlinNoise(x, z);

            float yx = Mathf.PerlinNoise(y, x);
            float zy = Mathf.PerlinNoise(z, y);
            float zx = Mathf.PerlinNoise(z, x);

            float xyz = xy + yz + xz + yx + zy + zx;
            return xyz / 6f;
        }
        #endregion
    }
}
