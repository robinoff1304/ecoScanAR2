using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class AnimalSelectionManager : MonoBehaviour
{
    public static string SelectedAnimal;

    public GameObject menuCanvas;
    public GameObject placementHint;

    [System.Serializable]
    public class AnimalButton
    {
        public string animalName;
        public Button button;
    }

    public List<AnimalButton> animalButtons;

    public void SelectAnimal(string animalName)
    {
        SelectedAnimal = animalName;

        Debug.Log("Gewählt: " + animalName);

        // Passenden Button deaktivieren
        foreach (AnimalButton animal in animalButtons)
        {
            if (animal.animalName == animalName)
            {
                animal.button.interactable = false;

                // Alle Images des Buttons (inkl. Kinder) grau färben
                RawImage[] rawImages = animal.button.GetComponentsInChildren<RawImage>();

                foreach (RawImage rawImage in rawImages)
                {
                    rawImage.color = Color.gray;
                }

                break;
            }
        }

        menuCanvas.SetActive(false);
        placementHint.SetActive(true);
    }
}