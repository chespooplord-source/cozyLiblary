
using UnityEngine;

public class CatClick : MonoBehaviour
{
    void OnMouseDown()
    {
        SoundManager.instance.PlayMeow();
    }
}
