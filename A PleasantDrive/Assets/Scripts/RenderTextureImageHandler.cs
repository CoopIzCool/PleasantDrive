using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RenderTextureImageHandler : MonoBehaviour
{
    
    // Start is called before the first frame update
    void Start()
    {
        RectTransform rectTransform = GetComponent<RectTransform>();
        rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Screen.width);
        rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Screen.height);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
