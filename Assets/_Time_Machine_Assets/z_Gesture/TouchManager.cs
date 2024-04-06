using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TouchManager : MonoBehaviour
{
    public Material material;
    public float startWidth = 0.2f;
    public float endWidth = 0.0f;
    public Color startColour = Color.white;
    public Color endColour = Color.clear;

    public GameObject circle;

    [Space]
    public GameObject collisionDetector;
    private GameObject cd;

    public LineRenderer lr;
    //public LineRenderer lr2;

    private SpriteRenderer sr;
    private Color circleOwnColor;

    private bool canMove = false;
    private bool canEnd = false;

    private void Awake()
    {
        lr.enabled = false;
        lr.positionCount = 2;
        lr.material = material;
        lr.startWidth = startWidth;
        lr.endWidth = endWidth;
        lr.startColor = startColour;
        lr.endColor = endColour;
        lr.numCapVertices = 20;

        //lr2.enabled = false;
        //lr2.positionCount = 2;
        //lr2.material = material;
        //lr2.startWidth = startWidth;
        //lr2.endWidth = endWidth;
        //lr2.startColor = startColour;
        //lr2.endColor = endColour;
        //lr2.numCapVertices = 20;

    }

    private void Update()
    {
        OneFingerDrag();
    }
    //private void Gesture()
    //{
    //    if (Input.touchCount == 1)
    //    {
    //        Touch touch = Input.GetTouch(0);
    //        TouchPhase phase = touch.phase;

    //        if (phase == TouchPhase.Began)
    //        {
    //            Vector3 touchPos = Camera.main.ScreenToWorldPoint(touch.position);
    //            Vector2 touchPos2D = new Vector2(touchPos.x, touchPos.y);

    //            RaycastHit2D hit = Physics2D.Raycast(touchPos2D, Vector2.zero);

    //            if (hit.collider != null)
    //            {
    //                if (hit.collider.gameObject == circle)
    //                {
    //                    Began(circle);
    //                    canMove = true;
    //                    canEnd = true;
    //                }
    //                else if (hit.collider.gameObject == circle1)
    //                {
    //                    Began(circle1);
    //                    canMove = true;
    //                    canEnd = true;
    //                }
    //                else if (hit.collider.gameObject == circle2)
    //                {
    //                    Began(circle2);
    //                    canMove = true;
    //                    canEnd = true;
    //                }
    //            }
    //        }

    //        if (phase == TouchPhase.Moved && canMove == true)
    //        {
    //            Moved(touch.position);
    //        }

    //        if (phase == TouchPhase.Ended && canEnd)
    //        {
    //            Ended();
    //        }
    //    }
    //    else if (Input.touchCount == 2)
    //    {
    //        Touch touch1 = Input.GetTouch(0);
    //        Touch touch2 = Input.GetTouch(1);

    //        TouchPhase phase1 = touch1.phase;
    //        TouchPhase phase2 = touch2.phase;

    //        if (phase1 == TouchPhase.Began && phase2 == TouchPhase.Began)
    //        {
    //            Vector3 touch1Pos = Camera.main.ScreenToWorldPoint(touch1.position);
    //            Vector3 touch2Pos = Camera.main.ScreenToWorldPoint(touch2.position);

    //            Vector2 touch1Pos2D = new Vector2(touch1Pos.x, touch1Pos.y);
    //            Vector2 touch2Pos2D = new Vector2(touch2Pos.x, touch2Pos.y);

    //            RaycastHit2D hit1 = Physics2D.Raycast(touch1Pos2D, Vector2.zero);
    //            RaycastHit2D hit2 = Physics2D.Raycast(touch2Pos2D, Vector2.zero);

    //            if (hit1.collider != null && hit2.collider != null)
    //            {
    //                if (hit1.collider.gameObject == circle && hit2.collider.gameObject == circle)
    //                {
    //                    TwofingerBegan(circle);
    //                    canMove = true;
    //                    canEnd = true;

    //                    print("Two finger from circle 1");
    //                }
    //                else if (hit1.collider.gameObject == circle1 && hit2.collider.gameObject == circle1)
    //                {
    //                    TwofingerBegan(circle1);
    //                    canMove = true;
    //                    canEnd = true;

    //                    print("Two finger from circle 2");
    //                }
    //                else if (hit1.collider.gameObject == circle2 && hit2.collider.gameObject == circle2)
    //                {
    //                    TwofingerBegan(circle2);
    //                    canMove = true;
    //                    canEnd = true;

    //                    print("Two finger from circle 3");
    //                }
    //            }
    //        }

    //        if (phase1 == TouchPhase.Moved && phase2 == TouchPhase.Moved)
    //        {
    //            TwofingerMoved(touch1.position, touch2.position);
    //        }

    //        if (phase1 == TouchPhase.Ended || phase2 == TouchPhase.Ended)
    //        {
    //            TwofingerEnded();
              
    //        }
    //    }
    //}

    private void OneFingerDrag()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            TouchPhase phase = touch.phase;

            if (phase == TouchPhase.Began)
            {
                Vector3 touchPos = Camera.main.ScreenToWorldPoint(touch.position);
                Vector2 touchPos2D = new Vector2(touchPos.x, touchPos.y);

                RaycastHit2D hit = Physics2D.Raycast(touchPos2D, Vector2.zero);
                if (hit.collider != null)
                {
                    if (hit.collider.gameObject == circle)
                    {
                        Began(touch.position);
                        canMove = true;
                        canEnd = true;
                    }
                }
            }

            if (phase == TouchPhase.Moved && canMove == true)
            {
                Moved(touch.position);
            }

            if (phase == TouchPhase.Ended && canEnd)
            {
                Ended();
            }
        }
    }

    private void TwoFingerDrag()
    {
        if (Input.touchCount == 2)
        {
         
            Touch touch1 = Input.GetTouch(0);
            Touch touch2 = Input.GetTouch(1);

            TouchPhase phase1 = touch1.phase;
            TouchPhase phase2 = touch2.phase;

            if (phase1 == TouchPhase.Began || phase2 == TouchPhase.Began)
            {
                Vector3 touch1Pos = Camera.main.ScreenToWorldPoint(touch1.position);
                Vector3 touch2Pos = Camera.main.ScreenToWorldPoint(touch2.position);

                Vector2 touch1Pos2D = new Vector2(touch1Pos.x, touch1Pos.y);
                Vector2 touch2Pos2D = new Vector2(touch2Pos.x, touch2Pos.y);

                RaycastHit2D hit1 = Physics2D.Raycast(touch1Pos2D, Vector2.zero);
                RaycastHit2D hit2 = Physics2D.Raycast(touch2Pos2D, Vector2.zero);

                if (hit1.collider != null && hit2.collider != null)
                {
                    if (hit1.collider.gameObject == circle && hit2.collider.gameObject == circle)
                    {
                        TwofingerBegan(circle);
                        canMove = true;
                        canEnd = true;

                        print("Two finger from circle 1");
                    }
                }
            }

            if (phase1 == TouchPhase.Moved && phase2 == TouchPhase.Moved && canMove == true)
            {
                TwofingerMoved(touch1.position);
            }

            if (phase1 == TouchPhase.Ended || phase2 == TouchPhase.Ended && canEnd == true) 
            {
                TwofingerEnded();
            }
        }
    }

    private void Began(Vector3 position)
    {
        sr = circle.GetComponent<SpriteRenderer>();
        circleOwnColor = sr.color;
        sr.color = startColour;

        // We offset by forward so it's within the cameras viewpoint, else it wouldn't be renderered.

        Vector3 startPos = circle.transform.position;
        startPos.y = circle.transform.position.y + 1;
        startPos.z = circle.transform.position.z;

        Vector3 endPos = Camera.main.ScreenToWorldPoint(position) + Vector3.forward;
        endPos.z = circle.transform.position.z;

        lr.SetPosition(0, startPos);
        lr.SetPosition(1, endPos);
        lr.enabled = true;

        cd = Instantiate(collisionDetector, lr.GetPosition(1), Quaternion.identity);
    }

    private void Moved(Vector3 position)
    {
        Vector3 endPos = Camera.main.ScreenToWorldPoint(position) + Vector3.forward;
        endPos.z = circle.transform.position.z;

        lr.SetPosition(1, endPos);

        cd.transform.position = lr.GetPosition(1);
    }

    private void Ended()
    {
        //attackGesture.gestureEnded = true;
        //attackGesture.gestureStarted = false;

        //We've let go, so hide the drag line.
        lr.enabled = false;
        sr.color = circleOwnColor;

        canMove = false;
        canEnd = false;
        Destroy(cd);
    }

    private void TwofingerBegan(GameObject circle)
    {
        sr = circle.GetComponent<SpriteRenderer>();
        circleOwnColor = sr.color;
        sr.color = startColour;

        // We offset by forward so it's within the cameras viewpoint, else it wouldn't be renderered.

        Vector3 startPosLine1 = circle.transform.position;
        startPosLine1.y = circle.transform.position.y + 0.5f;

        Vector3 startPosLine2 = circle.transform.position;
        startPosLine2.y = circle.transform.position.y - 0.5f;

        lr.SetPosition(0, startPosLine1);
        lr.SetPosition(1, startPosLine1);
        lr.enabled = true;

        //lr2.SetPosition(0, startPosLine2);
        //lr2.SetPosition(1, startPosLine2);
        //lr2.enabled = true;
    }

    private void TwofingerMoved(Vector3 position1)
    {
        Vector3 endPosLine1 = Camera.main.ScreenToWorldPoint(position1) + Vector3.forward;
        Vector3 endPosLine2 = Camera.main.ScreenToWorldPoint(position1) + Vector3.forward;

        endPosLine1.z = circle.transform.position.z;
        endPosLine2.z = circle.transform.position.z;

        endPosLine1.y = endPosLine1.y + 0.5f;
        endPosLine2.y = endPosLine2.y - 0.5f;

        lr.SetPosition(1, endPosLine1);
        //lr2.SetPosition(1, endPosLine2);
    }

    private void TwofingerEnded()
    {
        //We've let go, so hide the drag line.
        lr.enabled = false;
        //lr2.enabled = false;
        sr.color = circleOwnColor;

        canMove = false;
        canEnd = false;
    }
}
