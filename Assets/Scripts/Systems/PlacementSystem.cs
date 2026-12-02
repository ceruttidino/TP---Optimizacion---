using UnityEngine;
using UnityEngine.EventSystems;

public class PlacementSystem : IUpdatable
{
    private GameFlow gameFlow;
    private TroopSystem troops;
    private Inventory inventory;
    private Nexus nexus;
    private Camera camera;
    private TroopConfig[] troopTypes;
    private PlacementPreview preview;
    private PlayArea playArea;           

    private int selected = -1;

    public TroopConfig Selected { get { return selected >= 0 ? troopTypes[selected] : null; } }

    public PlacementSystem(GameFlow gameFlow, TroopSystem troops, Inventory inventory, Nexus nexus, Camera camera,
                           TroopConfig[] troopTypes, PlacementPreview preview, PlayArea playArea)
    {
        this.gameFlow = gameFlow;
        this.troops = troops;
        this.inventory = inventory;
        this.nexus = nexus;
        this.camera = camera;
        this.troopTypes = troopTypes;
        this.preview = preview;
        this.playArea = playArea;        
    }

    public void Select(int index)
    {
        selected = index;
    }

    public void Tick(float deltaTime)
    {
        if (gameFlow.Phase != GamePhase.Preparation)
        {
            preview.Hide();
            return;
        }

        ReadSelection();

        if (selected < 0 || IsPointerOverUI())
        {
            preview.Hide();
            return;
        }

        TroopConfig troop = troopTypes[selected];
        Vector2 position = camera.ScreenToWorldPoint(Input.mousePosition);
        bool canPlace = CanPlaceAt(troop, position);

        preview.Show(troop, position, canPlace);

        if (canPlace && Input.GetMouseButtonDown(0))
            troops.Place(troop, position);
    }

    private void ReadSelection()
    {
        for (int i = 0; i < troopTypes.Length && i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                Select(i);
        }
    }

    private bool CanPlaceAt(TroopConfig troop, Vector2 position)
    {
        if (inventory.GetCount(troop) <= 0)
            return false;

        if (!playArea.Playable.Contains(position))
            return false;

        if (Vector2.Distance(position, nexus.Position) < nexus.Radius + 0.5f)
            return false;

        return true;
    }

    private bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}