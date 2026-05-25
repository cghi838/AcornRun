using System;
using UnityEngine;

public class MoveImage : MonoBehaviour
{
    public bool moveHorizontal = false;
    public bool moveVertical = true;

    public float minX;

    [SuffixLabel("min")]
    public float xRangeMin;

    [SuffixLabel("max")]
    public float xRangeMax;

    public float minY;

    [SuffixLabel("min")]
    public float yRangeMin;

    [SuffixLabel("max")]
    public float yRangeMax;

    private float maxY;
    private float maxX;

    [SuffixLabel("sec")]
    public float moveMaxDuration = 0f;

    Vector3 moveFrom;
    Vector3 moveTo;
    float moveDuration = 0f;

    private Func<Vector3, bool> CheckRangeFunc; // Use chosen concept #8 (Func)

    // Start is called before the first frame update
    void Start()
    {
        moveFrom = transform.position;
        moveTo = transform.position;
        moveMaxDuration = UnityEngine.Random.Range(1f, 2f);

        if (moveHorizontal)
        {
            maxX = UnityEngine.Random.Range(xRangeMin, xRangeMax);
            moveFrom.x = minX;
            moveTo.x = maxX;
            CheckRangeFunc = (pos) => pos.x < minX || pos.x > maxX; // Use chosen concept #4 (lambda) to define Func
        }

        if (moveVertical)
        {
            maxY = UnityEngine.Random.Range(yRangeMin, yRangeMax);
            moveFrom.y = minY;
            moveTo.y = maxY;
            CheckRangeFunc = CheckRangeY; // Use chosen concept #8 (Func) to assign function
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (CheckRangeFunc == null) return;
        // Safety check in case neither horizontal nor vertical is enabled
        if (CheckRangeFunc == null) return;

        // Use chosen concept #8 (Func) to minimize code
        if (moveDuration >= moveMaxDuration || CheckRangeFunc(transform.position))
        {
            moveDuration = 0f;
            Vector3 temp = moveFrom;
            moveFrom = moveTo;
            moveTo = temp;
        }

        moveDuration += Time.deltaTime;
        Vector3 pos = Vector3.Lerp(moveFrom, moveTo, moveDuration);
        transform.position = pos;
    }

    private bool CheckRangeY(Vector3 pos)
    {
        return pos.y < minY || pos.y > maxY;
    }
}