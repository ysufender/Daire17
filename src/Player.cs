using System.Diagnostics;
using System;

using Godot;

public partial class Player : CharacterBody3D {
	[Export] public float CameraSensitivity = 0.002f;
    [Export] public float MaxPitch = Mathf.DegToRad(80f);
    [Export] public float CameraWeight = 10f;

    private float targetYaw;
    private float targetPitch;

	[Export] private Camera3D FPCamera;
    [Export] private StateMachine PlayerStateMachine;
    [Export] private SubViewportContainer Inventory;

    [Export] private RayCast3D AimCast;
    [Export] private Node3D AimMarker;
    [Export] private float SurfaceOffset = 0.02f;

#if DEBUG
    [Export] private Label FPCamDebug;
    [Export] private Label StateDebug;
    [Export] private Label VelocityDebug;
#endif

    public override void _Ready() {
        this.AimMarker.TopLevel = true;
        this.AimMarker.Visible = true;

        Input.MouseMode = Input.MouseModeEnum.Captured;

        targetYaw   = Rotation.Y;
        targetPitch = FPCamera.Rotation.X;
    }

    public override void _Process(double delta) {
#if DEBUG
        FPCamDebug.Visible = GlobalSettings.DebugActive;
        StateDebug.Visible = GlobalSettings.DebugActive;
        VelocityDebug.Visible = GlobalSettings.DebugActive;

        FPCamDebug.Text = $"Angle: {FPCamera.Rotation.X}";
        StateDebug.Text = $"State: {this.PlayerStateMachine.CurrentState.GetName()}";
        VelocityDebug.Text = $"Velocity: {this.Velocity}";
#endif

        this.PlayerStateMachine.UpdateStateMachine(delta);

        if (this.AimCast.IsColliding()) {
            var hitPos = this.AimCast.GetCollisionPoint();
            var hitNormal = this.AimCast.GetCollisionNormal();

            this.AimMarker.Visible = true;
            this.AimMarker.GlobalPosition = hitPos + hitNormal * this.SurfaceOffset;

            var refUp = Vector3.Up;
            if (Math.Abs(hitNormal.Dot(Vector3.Up)) > 0.99f) {
                refUp = Vector3.Forward;
            }
            this.AimMarker.LookAt(this.AimMarker.GlobalPosition + hitNormal, refUp);


            if (Input.IsActionJustPressed("interact")) {
                if (this.AimCast.GetCollider() is Interactible interactible) {
                    interactible.InteractionRequest(this);
                }
                else {
                    Debug.Assert(false, "Unreachable");
                }
            }
        }
        else {
            this.AimMarker.Visible = false;
        }

        float t = 1f - Mathf.Exp(-CameraWeight * (float)delta);

        var rot = this.Rotation;
        rot.Y = Mathf.LerpAngle(rot.Y, targetYaw, t);
        this.Rotation = rot;

        var camRot = this.FPCamera.Rotation;
        camRot.X = Mathf.Lerp(camRot.X, targetPitch, t);
        this.FPCamera.Rotation = camRot;
    }

	public override void _PhysicsProcess(double delta) {
        this.PlayerStateMachine.UpdateStateMachinePhysics(delta);
	}

    public override void _UnhandledInput(InputEvent @event) {
        if (@event is InputEventMouseMotion m && Input.MouseMode == Input.MouseModeEnum.Captured) {
            targetYaw -= m.Relative.X * CameraSensitivity;
            targetPitch = Mathf.Clamp(targetPitch - m.Relative.Y * CameraSensitivity, -MaxPitch, MaxPitch);
        }

        PlayerStateMachine.InputStateMachine(@event);
    }

    public void AddItem(int id) {
        ItemView item = GD.Load<PackedScene>("res://scenes/system/ItemView.tscn").Instantiate<ItemView>();
        item.Init(id);
        this.Inventory.AddChild(item);
    }
}
