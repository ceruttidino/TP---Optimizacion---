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

    private int selected = -1; // -1 = no hay nada seleccionado

    //la UI lo usa para marcar qué tropa está elegida
    public TroopConfig Selected { get { return selected >= 0 ? troopTypes[selected] : null; } }

    public PlacementSystem(GameFlow flow, TroopSystem troops, Inventory inventory, Nexus nexus, Camera camera, TroopConfig[] troopTypes)
    {
        this.flow = flow;
        this.troops = troops;
        this.inventory = inventory;
        this.nexus = nexus;
        this.camera = camera;
        this.troopTypes = troopTypes;
    }

    // lo llaman los botones de la barra de tropas
    public void Select(int index)
    {
        selected = index;
    }

    public void Tick(float deltaTime)
    {
        // Solo se colocan tropas en la fase de preparación
        if (flow.Phase != GamePhase.Preparation)
            return;

        ReadSelection();

        if (selected >= 0 && Input.GetMouseButtonDown(0))
            TryPlace();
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

    private void TryPlace()
    {
        //si el click fue sobre un botón de la UI, no poner una tropa ahí abajo
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        Vector2 position = camera.ScreenToWorldPoint(Input.mousePosition);

        if (Vector2.Distance(position, nexus.Position) < nexus.Radius + 0.5f)
            return;

        TroopConfig troop = troopTypes[selected];
        if (inventory.GetCount(troop) <= 0)
            return; // no quedan de esta tropa

        troops.Place(troop, position);
    }
}
