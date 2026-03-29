using System.Numerics;
using Godot;

public partial class Player : Area2D
{
    [Signal]
    public delegate void HitEventHandler(); // a pointer that will allow the method to be referenced and invoked via its signature -> good for events, callbacks

    [Export] // to access a value in the inspector
    public int Speed { get; set; } = 400; // How fast the player will move (pixels/sec).

    public Godot.Vector2 ScreenSize; // Size of the game window.

    // called whenever a node enters the scene tree _ means
    public override void _Ready()
    {
        Hide(); // player will be hidden on start
        ScreenSize = GetViewportRect().Size;
    }

    // called every frame, use to update 
    public override void _Process(double delta) // delta is frame length - ⌛ that prev. frame took to complete
    {
        var velocity = Godot.Vector2.Zero; // player's movement vector

        if (Input.IsActionPressed("move_right"))
        {
            velocity.X += 1;
        }
        if (Input.IsActionPressed("move_left"))
        {
            velocity.X -= 1;
        }
        if (Input.IsActionPressed("move_up"))
        {
            velocity.Y -= 1;
        }
        if (Input.IsActionPressed("move_down"))
        {
            velocity.Y += 1;
        }

        var animatedSprite2D = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

        if (velocity.Length() > 0)
        {
            velocity = velocity.Normalized() * Speed;
            animatedSprite2D.Play();
        } 
        else
        {
            animatedSprite2D.Stop();
        }

        // clamping aka restricting values into a given range
        Position += velocity * (float)delta;
        Position = new Godot.Vector2(
            x: Mathf.Clamp(Position.X, 0, ScreenSize.X),
            y: Mathf.Clamp(Position.Y, 0, ScreenSize.Y)
        );

        // change sprite direction based on movement
        if (velocity.X != 0)
        {
            animatedSprite2D.Animation = "walk";
            animatedSprite2D.FlipV = false;
            animatedSprite2D.FlipH = velocity.X < 0;
        }
        else if (velocity.Y != 0)
        {
            animatedSprite2D.Animation = "up";
            animatedSprite2D.FlipV = velocity.Y > 0;
        }
    }

    // new game
    public void Start(Godot.Vector2 position)
    {
        Position = position;
        Show();
        GetNode<CollisionShape2D>("CollisionShape2D").Disabled = false;
    }

    // connecting hit signal to the player
    private void OnBodyEntered(Node2D body)
    {
        Hide(); // player will disappear after being hit
        EmitSignal(SignalName.Hit);
        // defer the disabling of the player's collision shape until the end of the frame, this is so hit signal does not get triggered constantly, and so it does not disable in the middle of engine collision processing (will cause an error)
        GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
    }
}
