using UnityEngine;

[CreateAssetMenu(fileName = "ShipSelection", menuName = "Ship/Selection")]
public class ShipSelection : ScriptableObject
{
    [SerializeField] private ShipData defaultShip;

    public ShipData SelectedShip { get; private set; }

    private void OnEnable()
    {
        SelectedShip = defaultShip;
    }

    public void Select(ShipData ship)
    {
        SelectedShip = ship;
    }
}
