using UnityEngine;
using UnityEngine.EventSystems;

public class PlacementSystem : IUpdatable
{
    private const float MinRandomDistance = 1f;
    private const float MaxRandomDistance = 5f;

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

    public void PlaceAllRandom()
    {
        if (gameFlow.Phase != GamePhase.Preparation)
            return;

        for (int i = 0; i < troopTypes.Length; i++)
        {
            TroopConfig troop = troopTypes[i];

            while (inventory.GetCount(troop) > 0)
            {
                Vector2 position;
                if (!TryFindRandomSpot(troop, out position))
                    break;

                troops.Place(troop, position);
            }
        }
    }

    private bool TryFindRandomSpot(TroopConfig troop, out Vector2 position)
    {
        for (int attempt = 0; attempt < 30; attempt++)
        {
            float angle = Random.value * Mathf.PI * 2f;
            float distance = Random.Range(nexus.Radius + MinRandomDistance, nexus.Radius + MaxRandomDistance);
            position = nexus.Position + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;

            if (CanPlaceAt(troop, position))
                return true;
        }

        position = Vector2.zero;
        return false;
    }
}