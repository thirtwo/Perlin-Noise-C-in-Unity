using UnityEngine;

namespace thirtwo.Core.Data
{
    [System.Serializable]
    public class Terrain
    {
        [field: Header("Perlin Settings")]
        [field: SerializeField] public int VolumeSize { get; set; } = 256;
        [field: SerializeField] public float Scale { get; set; } = 20.0f;
        [field: Range(0, 1)]
        [field: SerializeField] public float Threshold { get; set; } = 0.5f;

    }
}
