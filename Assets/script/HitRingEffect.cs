using System.Collections;
using UnityEngine;

public class HitRingEffect : MonoBehaviour
{
    [Header("Ring Visuals")]
    public Transform redRing;
    public Transform blueRing;

    [Header("Effect")]
    public float pulseScale = 1.12f;
    public float pulseTime = 0.08f;

    private Vector3 redOriginalScale;
    private Vector3 blueOriginalScale;

    private Coroutine redCoroutine;
    private Coroutine blueCoroutine;

    private void Awake()
    {
        if (redRing != null)
        {
            redOriginalScale = redRing.localScale;
        }

        if (blueRing != null)
        {
            blueOriginalScale = blueRing.localScale;
        }
    }

    public void Play(NoteSide side)
    {
        if (side == NoteSide.Red)
        {
            if (redRing == null) return;

            if (redCoroutine != null)
            {
                StopCoroutine(redCoroutine);
            }

            redCoroutine = StartCoroutine(Pulse(redRing, redOriginalScale));
        }
        else
        {
            if (blueRing == null) return;

            if (blueCoroutine != null)
            {
                StopCoroutine(blueCoroutine);
            }

            blueCoroutine = StartCoroutine(Pulse(blueRing, blueOriginalScale));
        }
    }

    private IEnumerator Pulse(Transform target, Vector3 originalScale)
    {
        target.localScale = originalScale * pulseScale;

        yield return new WaitForSeconds(pulseTime);

        target.localScale = originalScale;
    }
}