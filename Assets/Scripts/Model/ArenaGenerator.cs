using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ArenaGenerator : MonoBehaviour
{
    private Tilemap tilemap;
    private Transform borderHandler;
    private Tile[] groundTiles;

    private int width = 30;
    private int height = 30;

    private bool isNeededToGenerate = true;

    public void InitializeGenerator(GameObject tileHandler, Transform borderHandler)
    {
        this.borderHandler = borderHandler;
        tilemap = tileHandler.GetComponent<Tilemap>();
        tilemap.transform.position = new Vector3(-width / 2f, -height / 2f, 0);

        groundTiles = Resources.LoadAll<Tile>("Tilesets/GroundTileSet_Arena");
    }

    public async Task GenerateArena()
    {
        while (isNeededToGenerate)
        {
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    tilemap.SetTile(new Vector3Int(x, y, 0), groundTiles[Random.Range(0, groundTiles.Length)]);
                }
            }

            GenerateWorldBounds();
            isNeededToGenerate = false;

            await Task.Yield();
        }
    }

    private void GenerateWorldBounds(float thickness = 1f, float padding = 0f)
    {
        Vector3 tilemap_position = tilemap.transform.position;
        float left = tilemap_position.x - padding;
        float right = tilemap_position.x + width + padding;
        float bottom = tilemap_position.y - padding;
        float top = tilemap_position.y + height + padding;

        float wallWidth = right - left;
        float wallHeight = top - bottom;

        CreateWall("LeftWall", new Vector2(left - thickness / 2f, bottom + wallHeight / 2f), new Vector2(thickness, wallHeight));
        CreateWall("RightWall", new Vector2(right + thickness / 2f, bottom + wallHeight / 2f), new Vector2(thickness, wallHeight));
        CreateWall("TopWall", new Vector2(left + wallWidth / 2f, top + thickness / 2f), new Vector2(wallWidth + thickness * 2f, thickness));
        CreateWall("BottomWall", new Vector2(left + wallWidth / 2f, bottom - thickness / 2f), new Vector2(wallWidth + thickness * 2f, thickness));
    }

    private void CreateWall(string name, Vector2 center, Vector2 size)
    {
        GameObject wall = new GameObject(name);
        wall.transform.SetParent(borderHandler, false);
        wall.transform.position = center;
        wall.layer = LayerMask.NameToLayer("Borders");
        var collider = wall.AddComponent<BoxCollider2D>();
        collider.size = size;
        collider.isTrigger = false;
    }

}