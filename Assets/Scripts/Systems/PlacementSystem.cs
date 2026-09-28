using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlacementSystem : IUpdatable
{
    private GameFlow flow;
    private TroopSystem troops;
    private Inventory inventory;
    private Nexus nexus;
    private Camera camera;
    private TroopConfig[] troopTypes;
    private PlacementPreview preview;

    private int selected = -1; // -1 = no hay nada seleccionado

    //la UI lo usa para marcar qué tropa está elegida
    public TroopConfig Selected { get { return selected >= 0 ? troopTypes[selected] : null; } }

    public PlacementSystem(GameFlow flow, TroopSystem troops, Inventory inventory, Nexus nexus, Camera camera, TroopConfig[] troopTypes, PlacementPreview preview)
    {
        this.flow = flow;
        this.troops = troops;
        this.inventory = inventory;
        this.nexus = nexus;
        this.camera = camera;
        this.troopTypes = troopTypes;
        this.preview = preview;
    }

    // lo llaman los botones de la barra de tropas
    public void Select(int index)
    {
        selected = index;
    }

    public void Tick(float deltaTime)
    {
        if (flow.Phase != GamePhase.Preparation)
        {
            preview.Hide();
            return;
        }

        ReadSelection();

        // Sin tropa elegida, o con el mouse encima de la UI: no mostrar nada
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

    // Las teclas 1/2/3 siguen funcionando como atajo
    private void ReadSelection()
    {
        for (int i = 0; i < troopTypes.Length && i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                Select(i);
        }
    }


    // una sola regla para "¿se puede poner acá?"
    private bool CanPlaceAt(TroopConfig troop, Vector2 position)
    {
        if (inventory.GetCount(troop) <= 0)
            return false; // no quedan de esta tropa

        if (Vector2.Distance(position, nexus.Position) < nexus.Radius + 0.5f)
            return false; // encima del nexo

        return true;
    }

    private bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}
