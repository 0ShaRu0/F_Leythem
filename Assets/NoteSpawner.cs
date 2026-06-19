using UnityEngine;

public class NoteSpawner : MonoBehaviour
{
    [Header("Prefab")]
    public NoteMovement notePrefab;

    [Header("Center")]
    public Transform centerPoint;

    [Header("Hit Ring Auto")]
    public SpriteRenderer innerCircleRenderer;
    public SpriteRenderer outerCircleRenderer;

    [Header("Hit Ring Manual")]
    public float hitInnerRadius = 1.8f;
    public float hitOuterRadius = 2.2f;

    [Header("Judgement")]
    public float perfectWindow = 0.15f;
    public float goodPadding = 0.35f;

    [Header("Destroy")]
    public float destroyAtCenterDistance = 0.15f;

    [Header("Spawn")]
    public float spawnDistance = 6f;
    public float noteSpeed = 3f;
    public float spawnInterval = 1f;

    [Header("Parent")]
    public Transform noteParent;

    private float timer = 0f;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnRandomNote();
        }
    }

    private float GetRadiusFromSprite(SpriteRenderer sr)
    {
        return Mathf.Max(sr.bounds.extents.x, sr.bounds.extents.y);
    }

    private void SpawnRandomNote()
    {
        NoteSide side;

        if (Random.value > 0.5f)
        {
            side = NoteSide.Red;
        }
        else
        {
            side = NoteSide.Blue;
        }

        float angle;

        if (side == NoteSide.Red)
        {
            angle = Random.Range(20f, 160f);
        }
        else
        {
            angle = Random.Range(200f, 340f);
        }

        float rad = angle * Mathf.Deg2Rad;

        Vector2 center = centerPoint.position;

        Vector2 spawnPosition = center + new Vector2(
            Mathf.Cos(rad),
            Mathf.Sin(rad)
        ) * spawnDistance;

        float innerRadius = hitInnerRadius;
        float outerRadius = hitOuterRadius;

        if (innerCircleRenderer != null)
        {
            innerRadius = GetRadiusFromSprite(innerCircleRenderer);
        }

        if (outerCircleRenderer != null)
        {
            outerRadius = GetRadiusFromSprite(outerCircleRenderer);
        }

        if (innerRadius > outerRadius)
        {
            float temp = innerRadius;
            innerRadius = outerRadius;
            outerRadius = temp;
        }

        NoteMovement note;

        if (noteParent != null)
        {
            note = Instantiate(notePrefab, noteParent);
        }
        else
        {
            note = Instantiate(notePrefab);
        }

        note.Init(
            side,
            spawnPosition,
            center,
            innerRadius,
            outerRadius,
            perfectWindow,
            goodPadding,
            destroyAtCenterDistance,
            noteSpeed
        );
    }
}