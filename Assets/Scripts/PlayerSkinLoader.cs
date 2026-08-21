using UnityEngine;

public class PlayerSkinLoader : MonoBehaviour
{
    // IMPORTANT: Drag the exact same sprites here, in the exact same order as the menu!
    public Sprite[] skins;

    void Start()
    {
        // Read the memory. If it doesn't exist, default to 0.
        int savedIndex = PlayerPrefs.GetInt("SelectedSkin", 0);

        // Change the Sprite Renderer to the saved skin
        GetComponent<SpriteRenderer>().sprite = skins[savedIndex];
    }
}