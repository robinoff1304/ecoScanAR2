using UnityEngine;

public class AnimalDisplayManager : MonoBehaviour
{ 

    [Header("Tiermodelle")]
    public GameObject lion;
    public GameObject penguin;
    public GameObject panda;
    public GameObject dolphin;
    public GameObject camel;

    public string currentAnimal = "";

    private void Start()
    {
        HideAllAnimals();
    }

    private void Update()
    {
        if (AnimalSelectionManager.SelectedAnimal != currentAnimal)
        {
            ShowSelectedAnimal();
        }
    }

    private void ShowSelectedAnimal()
    {
        currentAnimal = AnimalSelectionManager.SelectedAnimal;

        HideAllAnimals();

        switch (currentAnimal)
        {
            case "Lion":
                lion.SetActive(true);
                break;

            case "Penguin":
                penguin.SetActive(true);
                break;

            case "Panda":
                panda.SetActive(true);
                break;

            case "Dolphin":
                dolphin.SetActive(true);
                break;

            case "Camel":
                camel.SetActive(true);
                break;
        }

        Debug.Log("Angezeigtes Tier: " + currentAnimal);
    }

    private void HideAllAnimals()
    {
        lion.SetActive(false);
        penguin.SetActive(false);
        panda.SetActive(false);
        dolphin.SetActive(false);
        camel.SetActive(false);
    }
    public void ResetAnimals()
    {
        HideAllAnimals();
        currentAnimal = "";
    }


}