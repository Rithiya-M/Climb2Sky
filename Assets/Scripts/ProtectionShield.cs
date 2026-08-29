using UnityEngine;

public class ProtectionShield : MonoBehaviour
{
    [Header("Weapon Settings")]
    public GameObject shieldVisual; // Assign shield sprite child object
    public float activeDuration = 3f; // Weapon stays active for 3 seconds
    public float cooldownTime = 5f;

    private bool isActive = false;
    private bool isCoolingDown = false;

    void Start()
    {
        if (shieldVisual != null) shieldVisual.SetActive(false);
    }

    void Update()
    {
        // Activate weapon with Spacebar or UI Button
        if (Input.GetKeyDown(KeyCode.Space) && !isActive && !isCoolingDown)
        {
            StartCoroutine(ActivateWeapon());
        }
    }

    private System.Collections.IEnumerator ActivateWeapon()
    {
        isActive = true;
        if (shieldVisual != null) shieldVisual.SetActive(true);

        yield return new WaitForSeconds(activeDuration);

        if (shieldVisual != null) shieldVisual.SetActive(false);
        isActive = false;

        // Cooldown period before reusing
        isCoolingDown = true;
        yield return new WaitForSeconds(cooldownTime);
        isCoolingDown = false;
    }
}