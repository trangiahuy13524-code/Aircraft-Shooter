using System;
using UnityEngine;
using UnityEngine.UI;

public class ShipPicker : MonoBehaviour
{
    [SerializeField] private ShipData[] ships;
    [SerializeField] private ShipSelection selection;
    [SerializeField] private Image icon;
    [SerializeField] private Text shipName;
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;

    private int selectedIndex;

    private void OnEnable()
    {
        selectedIndex = Array.IndexOf(ships, selection.SelectedShip);
        previousButton.onClick.AddListener(SelectPrevious);
        nextButton.onClick.AddListener(SelectNext);
        DisplaySelection();
    }

    private void OnDisable()
    {
        previousButton.onClick.RemoveListener(SelectPrevious);
        nextButton.onClick.RemoveListener(SelectNext);
    }

    private void SelectPrevious()
    {
        selectedIndex = (selectedIndex + ships.Length - 1) % ships.Length;
        DisplaySelection();
    }

    private void SelectNext()
    {
        selectedIndex = (selectedIndex + 1) % ships.Length;
        DisplaySelection();
    }

    private void DisplaySelection()
    {
        ShipData ship = ships[selectedIndex];
        selection.Select(ship);
        icon.sprite = ship.Icon;
        shipName.text = $"{ship.name}   /   {selectedIndex + 1:00} - {ships.Length:00}";
    }
}
