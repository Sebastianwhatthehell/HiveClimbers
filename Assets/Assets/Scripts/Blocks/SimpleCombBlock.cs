using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;

public class SimpleCombBlock : MonoBehaviour
{
    private Tilemap tilemap;
    private GameConfig gameConfig;
    private bool hasPlayerContact = false;
    
    void Start()
    {
        tilemap = GetComponent<Tilemap>();
        gameConfig = GameManager.I.config;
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
            DestroyTileAtContact(contact, collision.gameObject.transform.position);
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
    
    private void DestroyTileAtContact(ContactPoint2D contact, Vector3 playerPosition)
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
               
                tilemap.SetTile(cellPosition, null);
                return;
            }
        }
        
    }
}
