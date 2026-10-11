using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class ShipPlayer : Ship
{
    const int orderLayer = 3;
    private InputAction moveAction;
    private InputAction shootNormalAction;
    private InputAction shootSkillAction;
    private InputAction shootUltimateAction;
    private MissionSession session;
    protected override int layer => 3;
    public void Initialize(MissionSession session)
    {
        this.session = session;
    }

    public override void MakeDamage(int damage, bool skipInv)
    {
        if (session.IsRunning)
            base.MakeDamage(damage, skipInv);
    }
    

    protected override void Awake()
    {
        base.Awake();
        CreateInputActions();
        RegisterInputCallbacks();
    }

    public override void LoadShipData(ShipData shipData)
    {
        base.LoadShipData(shipData);
        obTag = ObjectTag.Player;
    }

    private void OnEnable()
    {
        moveAction.Enable();
        shootNormalAction.Enable();
        shootSkillAction.Enable();
        shootUltimateAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        shootNormalAction.Disable();
        shootSkillAction.Disable();
        shootUltimateAction.Disable();
        movementController.Stop();
    }

    private void FixedUpdate()
    {
        movementController.Move(moveAction.ReadValue<Vector2>());
    }

    private void OnDestroy()
    {
        UnregisterInputCallbacks();

        moveAction.Dispose();
        shootNormalAction.Dispose();
        shootSkillAction.Dispose();
        shootUltimateAction.Dispose();
    }

    private void CreateInputActions()
    {
        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        shootNormalAction = new InputAction(
            "Shoot Normal",
            InputActionType.Button,
            "<Keyboard>/j");

        shootSkillAction = new InputAction(
            "Shoot Skill",
            InputActionType.Button,
            "<Keyboard>/k");

        shootUltimateAction = new InputAction(
            "Shoot Ultimate",
            InputActionType.Button,
            "<Keyboard>/l");
    }

    private void RegisterInputCallbacks()
    {
        shootNormalAction.performed += OnSkillNormal;
        shootSkillAction.performed += OnSkillSkill;
        shootUltimateAction.performed += OnSkillUltimate;
    }

    private void UnregisterInputCallbacks()
    {
        shootNormalAction.performed -= OnSkillNormal;
        shootSkillAction.performed -= OnSkillSkill;
        shootUltimateAction.performed -= OnSkillUltimate;
    }

    private void OnSkillNormal(InputAction.CallbackContext context)
    {
        TryUseSkill(shipData.skillNormal.skillPrefab, shipData.skillNormal.cooldown, ref normalReadyTime);
        session.NormalReadyTime = normalReadyTime;
    }

    private void OnSkillSkill(InputAction.CallbackContext context)
    {
        TryUseSkill(shipData.skillUpgrade.skillPrefab, shipData.skillUpgrade.cooldown, ref skillReadyTime);
        session.SkillReadyTime = skillReadyTime;
    }

    private void OnSkillUltimate(InputAction.CallbackContext context)
    {
        TryUseSkill(shipData.skillUltimate.skillPrefab, shipData.skillUltimate.cooldown, ref ultimateReadyTime);
        session.UltimateReadyTime = ultimateReadyTime;
    }
}
