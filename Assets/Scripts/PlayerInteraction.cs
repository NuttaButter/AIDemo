using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private PathGrid globalPathGrid;
    [SerializeField] private Transform activeEnemyList;
    [SerializeField] private GameObject AoETower;
    [SerializeField] private GameObject sniperTower;
    [SerializeField] private GameObject guardTower;
    private InputAction spawnEnemyAction, toggleAoETower, toggleSniperTower, toggleGuardTower;

    void Awake()
    {
        spawnEnemyAction = InputSystem.actions.FindAction("Player/Jump");
        toggleAoETower = InputSystem.actions.FindAction("Player/Crouch");
        toggleSniperTower = InputSystem.actions.FindAction("Player/Previous");
        toggleGuardTower = InputSystem.actions.FindAction("Player/Next");
    }

    void OnEnable()
    {
        if (spawnEnemyAction != null)
        {
            spawnEnemyAction.Enable();
            spawnEnemyAction.performed += SpawnEnemyPressed;
            spawnEnemyAction.canceled += SpawnEnemyReleased;
        }
        if (toggleAoETower != null)
        {
            toggleAoETower.Enable();
            toggleAoETower.performed += toggleAoEPressed;
            toggleAoETower.canceled += toggleAoEReleased;
        }
        if (toggleSniperTower != null)
        {
            toggleSniperTower.Enable();
            toggleSniperTower.performed += toggleSniperPressed;
            toggleSniperTower.canceled += toggleSniperReleased;
        }
        if (toggleGuardTower != null)
        {
            toggleGuardTower.Enable();
            toggleGuardTower.performed += toggleGuardPressed;
            toggleGuardTower.canceled += toggleGuardReleased;
        }
    }

    void OnDisable()
    {
        spawnEnemyAction?.Disable();
        spawnEnemyAction.performed -= SpawnEnemyPressed;
        toggleAoETower?.Disable();
        toggleAoETower.performed -= toggleAoEPressed;
        toggleSniperTower?.Disable();
        toggleSniperTower.performed -= toggleSniperPressed;
        toggleGuardTower?.Disable();
        toggleGuardTower.performed -= toggleGuardPressed;
    }
    private void SpawnEnemyPressed(InputAction.CallbackContext context)
    {
        GameObject newEnemy = Instantiate(enemyPrefab, activeEnemyList);
        newEnemy.GetComponent<PathfindingAgent>().pathGrid = globalPathGrid;
    }

    private void SpawnEnemyReleased(InputAction.CallbackContext context)
    {
        return;
    }

    private void toggleAoEPressed(InputAction.CallbackContext context)
    {
        AoETower.SetActive(!AoETower.activeSelf);
    }

    private void toggleAoEReleased(InputAction.CallbackContext context)
    {
        return;
    }

    private void toggleSniperPressed(InputAction.CallbackContext context)
    {
        sniperTower.SetActive(!sniperTower.activeSelf);
    }

    private void toggleSniperReleased(InputAction.CallbackContext context)
    {
        return;
    }

    private void toggleGuardPressed(InputAction.CallbackContext context)
    {
        guardTower.SetActive(!guardTower.activeSelf);
    }

    private void toggleGuardReleased(InputAction.CallbackContext context)
    {
        return;
    }
}
