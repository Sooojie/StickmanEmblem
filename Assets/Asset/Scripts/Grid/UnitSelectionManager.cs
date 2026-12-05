using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public enum UnitActionMode
{
    None,
    Move,
    Attack
}

public class UnitSelectionManager : MonoBehaviour
{
    [Header("References")]
    public Grid grid;
    public Tilemap groundTilemap;
    public Tilemap highlightTilemap;
    public TileBase movementHighlight;
    public TileBase attackHighlight;

    public GridPathfinder pathfinder;
    public UnitStatsDisplay unitStatsDisplay;
    public BattleManager battleManager;

    private UnitController selectedUnit;
    public UnitController SelectedUnit => selectedUnit;
    private UnitActionMode currentMode = UnitActionMode.None;

   private void Update()
    {
    //only allow us to click if its our turn
        if (battleManager != null && !battleManager.IsPlayerTurn())
            return;

        if (Mouse.current == null ||
            !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        if (selectedUnit != null && selectedUnit.IsMoving)
            return;

        HandleMouseClick();
    }

    public void BeginMoveMode()
    {
        Debug.Log("BeginMoveMode called!");

        if (selectedUnit == null)
        {
            Debug.LogError("No selected unit found in UnitSelectionManager!");
            return;
        }

        if (!selectedUnit.CanMove())
        {
            Debug.Log("This unit has already moved or acted!");
            currentMode = UnitActionMode.None;
            ClearHighlights();
            return;
        }

        ClearHighlights();
        currentMode = UnitActionMode.Move;

        Debug.Log("Selected unit: " + selectedUnit.name);
        Debug.Log("Current Cell: " + selectedUnit.CurrentCell);
        Debug.Log("Movement Range: " + selectedUnit.movementRange);

        ShowMovementRange();
    }

    public void BeginAttackMode()
    {
        if (selectedUnit == null)
        {
            Debug.Log("No unit selected!");
            return;
        }

        if (!selectedUnit.CanAct())
        {
            Debug.Log("This unit has already acted!");
            return;
        }

        ClearHighlights();
        currentMode = UnitActionMode.Attack;

        ShowAttackTargets();
    }

    public void BeginItemMode()
    {
        currentMode = UnitActionMode.None;
        ClearHighlights();

        Debug.Log("Item usage will be implemented later.");
    }

    // Method: HandleMouseClick()
    // Read mouse position, click, and unit selection
    private void HandleMouseClick()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);

        Vector2 worldPoint = new Vector2(worldPosition.x, worldPosition.y);

        Collider2D hit = Physics2D.OverlapPoint(worldPoint);

        // Detect if object was hit
        if (hit != null)
        {
            UnitController unit = hit.GetComponent<UnitController>();
            
            // Detect if object had UnitController
            if (unit != null)
            {
                HandleUnitClick(unit);
                return;
            }
        }

        // Get position of unit
        if (selectedUnit == null) return;

        Vector3Int clickedCell = grid.WorldToCell(worldPosition);

        if (currentMode == UnitActionMode.Move)
        {
            TryMoveSelectedUnit(clickedCell);
        }
    }

    private void HandleUnitClick(UnitController clickedUnit)
    {
        if (currentMode == UnitActionMode.Attack && clickedUnit.IsEnemy())
        {
            TryAttackTarget(clickedUnit);
            return;
        }

        selectedUnit = clickedUnit;

        Unit unit = selectedUnit.GetComponent<Unit>();

        if (unit != null && unitStatsDisplay != null)
        {
            unitStatsDisplay.ShowUnit(unit);
        }

        ClearHighlights();

        if (!selectedUnit.IsEnemy() && currentMode == UnitActionMode.Move)
        {
            if (selectedUnit.CanMove())
                ShowMovementRange();
            else
                Debug.Log("This unit has already moved!");
        }

        // Only show attack targets for player units.
        if (!selectedUnit.IsEnemy() && currentMode == UnitActionMode.Attack)
        {
            if (selectedUnit.CanAct())
                ShowAttackTargets();
        }
    }

    // Method: ShowMovementRange
    // Displays possible tiles to move unit
    private void ShowMovementRange()
    {
        highlightTilemap.ClearAllTiles();

        // Calculate every reachable tile using movement costs.
        List<Vector3Int> reachableCells = pathfinder.GetReachableCells(selectedUnit.CurrentCell, selectedUnit.movementRange, selectedUnit);

        // Highlight reachable tiles.
        foreach (Vector3Int cell in reachableCells)
        {
            highlightTilemap.SetTile(cell, movementHighlight);
        }
    }

    // Method: TryMoveSelectedUnit
    // Moves unit to selected tile, clear selected unit
    private void TryMoveSelectedUnit(Vector3Int targetCell)
    {
        if (selectedUnit == null || !selectedUnit.CanMove())
        {
            Debug.Log("This unit cannot move again this turn!");
            return;
        }

        if (!highlightTilemap.HasTile(targetCell))
            return;

        List<Vector3Int> path = pathfinder.FindPath(
            selectedUnit.CurrentCell,
            targetCell,
            selectedUnit
        );

        if (path == null)
        {
            Debug.Log("No valid path found.");
            return;
        }

        selectedUnit.MoveTo(path);

        highlightTilemap.ClearAllTiles();

        currentMode = UnitActionMode.None;
    }

    private void ShowAttackTargets()
    {
        if (selectedUnit == null || !selectedUnit.CanAct()) return;

        UnitController[] units = FindObjectsByType<UnitController>();

        foreach (UnitController target in units)
        {
            if (target == null || !target.IsEnemy()) continue;

            int distance = GetDistance(selectedUnit.CurrentCell, target.CurrentCell);

            if (distance == 1)
            {
                highlightTilemap.SetTile(target.CurrentCell,attackHighlight);
            }
        }
    }

    private void TryAttackTarget(UnitController target)
    {
        if (selectedUnit == null || target == null || !selectedUnit.CanAct()) return;

        int distance = GetDistance(selectedUnit.CurrentCell, target.CurrentCell);

        if (distance != 1)
        {
            Debug.Log("Enemy is not in attack range.");
            return;
        }

        battleManager.Attack(selectedUnit, target);

        ClearSelection();
    }

    public void ClearSelection()
    {
        ClearHighlights();

        selectedUnit = null;
        currentMode = UnitActionMode.None;

        if (unitStatsDisplay != null) unitStatsDisplay.ClearDisplay();
    }

    private void ClearHighlights()
    {
        highlightTilemap.ClearAllTiles();
    }

    private int GetDistance(Vector3Int a, Vector3Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }
}
