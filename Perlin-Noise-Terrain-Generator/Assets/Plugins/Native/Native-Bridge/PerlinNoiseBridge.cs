using System.Runtime.InteropServices;

namespace thirtwo.NativeBridge.PerlinNoise
{
    public static class PerlinNoiseBridge
    {
        [DllImport("SimplePerlinNoise")]
        private static extern void init_perlin();

        [DllImport("SimplePerlinNoise")]
        private static extern float perlin_noise(float x, float y, float z);


        public static void InitPerlin() => init_perlin();

        public static float GetPerlinNoise(float x, float y, float z) => perlin_noise(x, y, z);
    }
}
