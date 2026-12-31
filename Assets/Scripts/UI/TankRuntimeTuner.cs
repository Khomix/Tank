using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Runtime config editor for playtesting (F1 to toggle).
/// Edits the ScriptableObject assets directly, so all systems pick up changes on the next frame.
/// </summary>
public class TankRuntimeTuner : MonoBehaviour
{
    private bool visible;
    private TankMovementConfig movement;
    private TankAimConfig aim;
    private TankConfig combat;
    private CameraConfig camera;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (Object.FindFirstObjectByType<TankRuntimeTuner>() == null)
            new GameObject("TankRuntimeTuner").AddComponent<TankRuntimeTuner>();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.f1Key.wasPressedThisFrame)
            visible = !visible;
    }

    private void OnGUI()
    {
        if (!visible) return;

        CacheConfigs();
        GUILayout.BeginArea(new Rect(12, 12, 320, Screen.height - 24), GUI.skin.box);
        GUILayout.Label("TANK CONFIG (F1 to hide)");
        GUILayout.Space(6);

        if (movement == null && aim == null && combat == null && camera == null)
        {
            GUILayout.Label("No configs found in scene.");
            GUILayout.EndArea();
            return;
        }

        if (movement != null)
        {
            GUILayout.Label("--- Movement ---");
            movement.moveSpeed = Slider("Move speed", movement.moveSpeed, 1f, 20f);
            movement.reverseSpeed = Slider("Reverse speed", movement.reverseSpeed, 1f, 15f);
            movement.turnSpeed = Slider("Turn speed", movement.turnSpeed, 20f, 300f);
            movement.acceleration = Slider("Acceleration", movement.acceleration, 2f, 40f);
        }

        if (aim != null)
        {
            GUILayout.Label("--- Aim sensitivity ---");
            aim.mouseSensitivity = Slider("Mouse sens", aim.mouseSensitivity, 0.05f, 1.5f);
            aim.turretSpeed = Slider("Turret key speed", aim.turretSpeed, 20f, 240f);
            aim.barrelSpeed = Slider("Barrel key speed", aim.barrelSpeed, 10f, 120f);
        }

        if (combat != null)
        {
            GUILayout.Label("--- Combat ---");
            combat.burstSize = Mathf.RoundToInt(Slider("Burst size", combat.burstSize, 1f, 20f));
            combat.fireRate = Slider("Fire rate", combat.fireRate, 1f, 15f);
            combat.reloadTime = Slider("Reload time", combat.reloadTime, 0f, 8f);
            combat.projectileSpeed = Slider("Shell speed", combat.projectileSpeed, 5f, 80f);
            combat.damage = Mathf.RoundToInt(Slider("Damage", combat.damage, 1f, 100f));
        }

        if (camera != null)
        {
            GUILayout.Label("--- Camera ---");
            Vector3 o = camera.offset;
            o.x = Slider("Offset X", o.x, -20f, 20f);
            o.y = Slider("Offset Y", o.y, 2f, 20f);
            o.z = Slider("Offset Z", o.z, -25f, 25f);
            camera.offset = o;
            camera.followRotation = GUILayout.Toggle(camera.followRotation, "Follow tank rotation");
            camera.allowOrbitAndZoom = GUILayout.Toggle(camera.allowOrbitAndZoom, "Allow RMB orbit / zoom");
            if (GUILayout.Button("Reset camera orbit"))
                Object.FindFirstObjectByType<TankFollowCamera>()?.ResetOrbit();
        }

        GUILayout.EndArea();
    }

    private static float Slider(string label, float value, float min, float max)
    {
        GUILayout.Label($"{label}: {value:F2}");
        return GUILayout.HorizontalSlider(value, min, max);
    }

    private void CacheConfigs()
    {
        TankController controller = Object.FindFirstObjectByType<TankController>();
        TankShooter shooter = Object.FindFirstObjectByType<TankShooter>();
        TankFollowCamera follow = Object.FindFirstObjectByType<TankFollowCamera>();

        movement = controller != null ? controller.MovementConfig : null;
        aim = controller != null ? controller.AimConfig : null;
        combat = shooter != null ? shooter.CombatConfig : null;
        camera = follow != null ? follow.Config : null;
    }
}
