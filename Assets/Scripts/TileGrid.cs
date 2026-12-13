using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class TileGrid : MonoBehaviour
{
    public GameObject tilePrefab;  
    public int countX = 10;       
    public int countZ = 10;        
    public float tileSize = 2f;    

    [ContextMenu("Build Grid")]
    void BuildGrid()
    {
#if UNITY_EDITOR
        
        for (int i = transform.childCount - 1; i >= 0; i--)
            Undo.DestroyObjectImmediate(transform.GetChild(i).gameObject);

        for (int x = 0; x < countX; x++)
        {
            for (int z = 0; z < countZ; z++)
            {
                var tile = (GameObject)PrefabUtility.InstantiatePrefab(tilePrefab, transform);
                tile.transform.localPosition = new Vector3(x * tileSize, 0, z * tileSize);
                tile.name = $"Floor_{x}_{z}";
                Undo.RegisterCreatedObjectUndo(tile, "Build Grid");
            }
        }
#endif
    }
}