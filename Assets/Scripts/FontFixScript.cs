using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FontFIxScript : MonoBehaviour
{
    public Font[] fonts;
 
    void Start()
    {
        for(int i = 0; i < fonts.Length; i++)
        {
            fonts[i].material.mainTexture.filterMode = FilterMode.Point;
        }
    }

    
    void Update()
    {
        
    }
}
