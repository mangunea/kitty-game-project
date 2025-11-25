using Godot;
using System;

public partial class Player : CharacterBody2D
{
	public const float Speed = 40.0f;
	public const float JumpVelocity = -200.0f;

	//create value for the animation sprite2D
	private AnimatedSprite2D anim;

    public override void _Ready()
    {
        anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
    }

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}
		// Handle Jump.
		if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}

		// Get the input direction and handle the movement/deceleration.
		Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		if (direction != Vector2.Zero)
		{
			velocity.X = direction.X * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);

		}

		Velocity = velocity;
		MoveAndSlide();
		UpdateAnimation();
	}

	//handle changing the animation when a button is pressed
	private void UpdateAnimation()
    {
        if (Input.IsActionPressed("ui_left")) //if clicked left then change animation 
        {
            anim.Play("walkleft");
        }
		else if (Input.IsActionPressed("ui_right")) //if clicked right then change animation
        {
            anim.Play("walk right");
        }
		else //if nothing is pressed then stay idle
        {
            anim.Play("idle");
        }
    }
}
