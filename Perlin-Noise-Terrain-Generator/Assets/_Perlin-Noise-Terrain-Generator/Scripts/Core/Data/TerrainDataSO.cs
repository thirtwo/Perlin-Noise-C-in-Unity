using UnityEngine;
namespace thirtwo.Core.Data
{
    [CreateAssetMenu(fileName = "TerrainDataSO", menuName = "Scriptable Objects/TerrainGenerator/TerrainDataSO")]
    public class TerrainDataSO : ScriptableObject
    {
        [Header("Terrain Settings")]
        public Terrain PerlinData;
    }
}
