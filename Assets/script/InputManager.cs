using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            bool hitLongNote = LongNoteMovement.TryStartHold(NoteSide.Red);

            if (!hitLongNote)
            {
                NoteMovement.TryHit(NoteSide.Red);
            }
        }

        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            bool hitLongNote = LongNoteMovement.TryStartHold(NoteSide.Blue);

            if (!hitLongNote)
            {
                NoteMovement.TryHit(NoteSide.Blue);
            }
        }
    }
}