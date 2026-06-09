using System;
using UnityEngine;
using UnityEngine.Events;

public enum MoveState
{
    Walking,
    Sprinting
}

[Serializable]
public class Stamina
{
    public Action<float> onStaminaChanged;
    public Action<MoveState> onStateChanged;

    private float value = 1f;
    [SerializeField] private float drainRate = 0.1f;
    [SerializeField] private float recoverRate = 0.05f;
    [SerializeField] private float sprintStartThreshold = 0.5f;

    private MoveState state = MoveState.Walking;

    private void SetStamina(float s)
    {
        value = Mathf.Clamp(s, 0f, 1f);
    }

    public void Update()
    {
        switch (state)
        {
            case MoveState.Walking:
                SetStamina(value + recoverRate * Time.deltaTime);
                break;
            case MoveState.Sprinting:
                SetStamina(value - drainRate * Time.deltaTime);
                if (value <= 0f)
                {
                    SetState(MoveState.Walking);
                }
                break;
        }
        onStaminaChanged?.Invoke(value);
    }

    public void TryStartSprint()
    {
        if (state == MoveState.Sprinting) return;
        if (value > sprintStartThreshold)
        {
            SetState(MoveState.Sprinting);
        }
    }

    public void StartWalk()
    {
        if (state == MoveState.Walking) return;
        SetState(MoveState.Walking);
    }

    private void SetState(MoveState state)
    {
        this.state = state;
        onStateChanged?.Invoke(this.state);
    }

}