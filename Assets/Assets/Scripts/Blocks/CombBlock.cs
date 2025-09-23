using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;

public class CombBlock : MonoBehaviour
{
    [Header("Tile References")]
    [SerializeField] private TileBase firstLayerTile;  
    [SerializeField] private TileBase secondLayerTile; 
    
    private Tilemap tilemap;
    private GameConfig gameConfig;
    private bool hasPlayerContact = false;
    
    void Start()
    {
        tilemap = GetComponent<Tilemap>();
        gameConfig = GameManager.I.config;
        
        
        InitializeTileLayers();
    }
    
    private void InitializeTileLayers()
    {
        
        BoundsInt bounds = tilemap.cellBounds;
        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                if (tilemap.HasTile(pos))
                {
                    
                    tilemap.SetTile(pos, firstLayerTile);
                }
            }
        }
        
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        var playerController = collision.gameObject.GetComponent<PlayerController>();
        var playerRb = collision.rigidbody;
        
        if (playerController == null || playerRb == null) return;
        if (hasPlayerContact) return;
        
        hasPlayerContact = true;
        StartCoroutine(ResetContactFlag());
        
        float impactForce = collision.relativeVelocity.magnitude;
        float breakThreshold = GetBreakThreshold();
        
        
        if (impactForce >= breakThreshold)
        {
            ContactPoint2D contact = collision.GetContact(0);
            BreakTileAtContact(contact, collision.gameObject.transform.position);
        }
        else
        {
            playerController.Bounce(collision.GetContact(0).normal, false);
        }
    }
    
    private IEnumerator ResetContactFlag()
    {
        yield return new WaitForSeconds(0.1f);
        hasPlayerContact = false;
    }
    
    private float GetBreakThreshold()
    {
        if (gameConfig == null) return 3.75f;
        return gameConfig.maxMoveSpeed * gameConfig.blockBreakSpeedFactor;
    }
    
    private void BreakTileAtContact(ContactPoint2D contact, Vector3 playerPosition)
    {
        Vector3 contactPoint = contact.point;
        Vector3 normal = contact.normal;
        
        Vector3[] searchPositions = {
            contactPoint,
            contactPoint - (Vector3)(normal * 0.1f),
            contactPoint - (Vector3)(normal * 0.2f),
            playerPosition,
            contactPoint + Vector3.up * 0.1f,
            contactPoint + Vector3.down * 0.1f,
            contactPoint + Vector3.left * 0.1f,
            contactPoint + Vector3.right * 0.1f
        };
        
        foreach (Vector3 searchPos in searchPositions)
        {
            Vector3Int cellPosition = tilemap.WorldToCell(searchPos);
            
            if (tilemap.HasTile(cellPosition))
            {
                TileBase currentTile = tilemap.GetTile(cellPosition);
                
                if (currentTile == firstLayerTile)
                {
                 
                    tilemap.SetTile(cellPosition, secondLayerTile);
                }
                else if (currentTile == secondLayerTile)
                {
                   
                    tilemap.SetTile(cellPosition, null);
                    return;
                }
                else
                {
                   
                    tilemap.SetTile(cellPosition, null);
                    return;
                }
            }
        }
        
    }
}
