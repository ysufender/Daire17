using System.Diagnostics;
using System;

using Godot;

public partial class DevConsole : Control {
    [Export] LineEdit CommandLine;
    [Export] RichTextLabel CommandHistory;

    [Export] Player player;

    public override void _Ready() {
        this.Visible = false;
    }

    public override void _Process(double delta) {
        if (this.Visible && Input.IsActionJustPressed("enter")) {
            if (this.CommandLine.Text.Length != 0) {
                this.InterpretCommand();
            }
        }
        else if (Input.IsActionJustPressed("console")) {
            this.Visible = true;
            Input.MouseMode = Input.MouseModeEnum.Visible; 

            this.GetTree().Paused = true;
        }
    }

    private void PushHistory(string text) {
        this.CommandHistory.AddText($"\n{text}");
    }

    private void InterpretCommand() {
        string command = this.CommandLine.Text.Trim();
        string[] tokens = command.Split(" ");
        this.PushHistory($">>> {command}");

        switch (tokens[0]) {
            case "exit": InterpretExitCommand(tokens.AsSpan(1)); break;
            case "set": InterpretSetCommand(tokens.AsSpan(1)); break;
            default: this.PushHistory("Unknown Command."); break;
        }

        this.CommandLine.Text = "";
    }

    private void InterpretSetCommand(ReadOnlySpan<string> args) {
        if (args.Length != 2) {
            this.PushHistory("Usage: set <var> <val>");
            return;
        }

        var val = this.InterpretLiteral(args[1]);
        if (val == null) {
            return;
        }

        switch (args[0]) {
            case "debug":
                if (val is bool) {
                    GlobalSettings.DebugActive = (bool)val;
                }
                else { this.PushHistory("Invalid typed argument."); }
                break;

            default:
                this.PushHistory($"Unknown variable '{args[0]}'");
                break;
        }
    }

    private void InterpretExitCommand(ReadOnlySpan<string> args) {
        if (args.Length != 1) {
            this.PushHistory("Usage: exit <arg>");
            return;
        }
        
        switch (args[0]) {
            case "console":
                this.Visible = false;
                Input.MouseMode = Input.MouseModeEnum.Captured;
                this.GetTree().Paused = false;
                break;

            default: this.PushHistory($"Unknown Argument '{args[0]}'."); break;
        }
    }

    private object InterpretLiteral(string literal) {
        switch (literal) {
            case "on": return true;
            case "off": return false;
            default: this.PushHistory($"Invalid value '{literal}'"); return null;
        }
    }
}
