using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            NoteMovement.TryHit(NoteSide.Red);
        }

        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            NoteMovement.TryHit(NoteSide.Blue);
        }
    }
}