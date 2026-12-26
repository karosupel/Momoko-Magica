using UnityEngine;

public class ButterflyVisuals : AbilityVisual
{
    public GameObject explosionVFXPrefab;

    public void ShowExplosionVFX(Vector2 position, float range)
    {
        GameObject explosionVFX = Instantiate(explosionVFXPrefab, position, Quaternion.identity);
        explosionVFX.GetComponent<ExplosionVFXScript>().SetRadius(range);
        explosionVFX.SetActive(true);
        Destroy(explosionVFX, 10f);
    }
}
