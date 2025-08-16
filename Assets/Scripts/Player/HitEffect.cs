using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitEffect : MonoBehaviour
{
    private void Awake()
    {
        Destroy(this.gameObject, 0.5f);
    }
}
