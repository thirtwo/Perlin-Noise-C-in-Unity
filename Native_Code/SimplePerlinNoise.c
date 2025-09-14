#include <math.h>
#include <stdlib.h>

#define PERLIN_SIZE 256

static int permutationArray[PERLIN_SIZE * 2];
static unsigned int seed = 1;

static unsigned int custom_rand()
{
    seed = (seed * 1103515245 + 12345) & 0x7fffffff;
    return seed;
}

static float fade(float t)
{
    return t * t * t * (t * (t * 6 - 15) + 10);
}

static float lerp(float t, float a, float b)
{
    return a + t * (b - a);
}

static float grad(int hash, float x, float y, float z)
{
    int h = hash & 15;
    float u = h < 8 ? x : y;
    float v = h < 4 ? y : h == 12 || h == 14 ? x
                                             : z;
    return ((h & 1) == 0 ? u : -u) + ((h & 2) == 0 ? v : -v);
}

__declspec(dllexport) void init_perlin()
{
    for (int i = 0; i < PERLIN_SIZE; i++)
    {
        permutationArray[i] = i;
    }

    srand(custom_rand());

    // Shuffle Array
    for (int i = 0; i < PERLIN_SIZE; i++)
    {
        int j = rand() % PERLIN_SIZE;
        int temp = permutationArray[i];
        permutationArray[i] = permutationArray[j];
        permutationArray[j] = temp;
    }

    // Duplicate the array
    for (int i = 0; i < PERLIN_SIZE; i++)
    {
        permutationArray[PERLIN_SIZE + i] = permutationArray[i];
    }
}

__declspec(dllexport) float perlin_noise(float x, float y, float z)
{
    int X = (int)floor(x) & 255;
    int Y = (int)floor(y) & 255;
    int Z = (int)floor(z) & 255;

    x -= floor(x);
    y -= floor(y);
    z -= floor(z);

    float u = fade(x);
    float v = fade(y);
    float w = fade(z);

    int A = permutationArray[X] + Y;
    int AA = permutationArray[A] + Z;
    int AB = permutationArray[A + 1] + Z;
    int B = permutationArray[X + 1] + Y;
    int BA = permutationArray[B] + Z;
    int BB = permutationArray[B + 1] + Z;

    return lerp(
        w,
        lerp(
            v,
            lerp(
                u,
                grad(permutationArray[AA], x, y, z),
                grad(permutationArray[BA], x - 1, y, z)
            ),
            lerp(
                u,
                grad(permutationArray[AB], x, y - 1, z),
                grad(permutationArray[BB], x - 1, y - 1, z)
            )
        ),
        lerp(
            v,
            lerp(
                u,
                grad(permutationArray[AA + 1], x, y, z - 1),
                grad(permutationArray[BA + 1], x - 1, y, z - 1)
            ),
            lerp(
                u,
                grad(permutationArray[AB + 1], x, y - 1, z - 1),
                grad(permutationArray[BB + 1], x - 1, y - 1, z - 1)
            )
        )
    );
}