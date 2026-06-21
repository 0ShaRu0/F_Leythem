using UnityEngine;

public class LongNoteSpawner : MonoBehaviour
{
    [Header("Prefab")]
    public LongNoteMovement longNotePrefab;

    [Header("Center")]
    public Transform centerPoint;

    [Header("Hit Ring Auto")]
    public SpriteRenderer innerCircleRenderer;
    public SpriteRenderer outerCircleRenderer;

    [Header("Hit Ring Manual")]
    public float hitInnerRadius = 1.8f;
    public float hitOuterRadius = 2.2f;

    [Header("Judgement")]
    public float perfectWindow = 0.2f;
    public float goodPadding = 0.4f;

    [Header("Long Note Shape")]
    public float longLength = 4f;
    public float lineWidth = 0.45f;
    public float curveAmount = 1.2f;

    [Header("Spawn")]
    public float spawnDistance = 7f;
    public float noteSpeed = 3f;
    public float spawnInterval = 4f;

    [Header("Parent")]
    public Transform noteParent;

    private float timer = 0f;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnLongNote();
        }
    }

    private float GetRadiusFromSprite(SpriteRenderer sr)
    {
        return Mathf.Max(sr.bounds.extents.x, sr.bounds.extents.y);
    }

    private void SpawnLongNote()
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
            angle = Random.Range(30f, 150f);
        }
        else
        {
            angle = Random.Range(210f, 330f);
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

        LongNoteMovement note;

        if (noteParent != null)
        {
            note = Instantiate(longNotePrefab, noteParent);
        }
        else
        {
            note = Instantiate(longNotePrefab);
        }

        int curveDirection = Random.value > 0.5f ? 1 : -1;

        float selectedCurveAmount;

        // 50% 확률로 1번 유형, 50% 확률로 2번 유형
        if (Random.value > 0.5f)
        {
            selectedCurveAmount = 0f; // 1번 유형: 직선 롱노트
        }
        else
        {
            selectedCurveAmount = curveAmount; // 2번 유형: 휘어진 롱노트
        }

        note.Init(
            side,
            spawnPosition,
            center,
            innerRadius,
            outerRadius,
            perfectWindow,
            goodPadding,
            longLength,
            selectedCurveAmount,
            curveDirection,
            lineWidth,
            noteSpeed
        );
    }
}