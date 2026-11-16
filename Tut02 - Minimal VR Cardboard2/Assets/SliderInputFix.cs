using UnityEngine;
public class SliderInputFix : MonoBehaviour
{
    // Absorbs OnMove broadcast so Slider doesn't throw errors
    void OnMove() { }
}