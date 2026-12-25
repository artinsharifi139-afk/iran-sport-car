
using UnityEngine;

public class CharacterCustomization : MonoBehaviour
{
    public GameObject[] outfits;

    private int selectedOutfit = 0;

    void Start()
    {
        SelectOutfit(0);
    }

    public void SelectOutfit(int index)
    {
        if (outfits == null ||
            index < 0 ||
            index >= outfits.Length)
            return;

        for (int i = 0; i < outfits.Length; i++)
        {
            if (outfits[i] != null)
                outfits[i].SetActive(i == index);
        }

        selectedOutfit = index;

        Debug.Log("Outfit Selected: " + index);
    }

    public int GetSelectedOutfit()
    {
        return selectedOutfit;
    }
}
