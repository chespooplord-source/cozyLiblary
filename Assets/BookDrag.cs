
using UnityEngine;

public class BookDrag : MonoBehaviour
{
    Rigidbody2D rb;
    Camera cam;
    bool dragging;
    bool waitingForLanding;

    RigidbodyType2D oldType;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;
    }

    void OnMouseDown()
    {
        dragging = true;
        waitingForLanding = false;

        oldType = rb.bodyType;
        rb.bodyType = RigidbodyType2D.Kinematic;

        SoundManager.instance.PlayGrab();
    }

    void OnMouseDrag()
    {
        if (!dragging) return;

        Vector3 mouse = Input.mousePosition;
        mouse.z = transform.position.z - cam.transform.position.z;

        Vector3 pos = cam.ScreenToWorldPoint(mouse);
        rb.position = pos;

        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0)
            rb.rotation += scroll * 150f;
    }

    void OnMouseUp()
    {
        dragging = false;
        waitingForLanding = true;

        rb.bodyType = oldType;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (waitingForLanding)
        {
            SoundManager.instance.PlayLand();
            waitingForLanding = false;
        }
    }
}
