using UnityEngine;

public class PlayerBootstraper : MonoBehaviour
{
    private PlayerUIController ui;
    private PlayerController controller;

    private Character character;
    private Weapon weapon;

    private void Awake()
    {
        ui = GetComponent<PlayerUIController>();
        controller = GetComponent<PlayerController>();

        ui.enabled = false;
        controller.enabled = false;
    }

    private async void Start()
    {
        ui.enabled = true;
        await ui.WaitUntilReady();

        controller.enabled = true;

        controller.Initialize(character, weapon);

        GameEventsManager.TriggerOnPlayerControllerActivated(controller);
    }

    public void Initialize(Character character, Weapon weapon)
    {
        this.character = character;
        this.weapon = weapon;
    }
}
