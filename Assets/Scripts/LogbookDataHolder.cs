using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LogbookDataHolder : MonoBehaviour
{
    public static LogbookAsset nextLogbookAsset;
    public LogbookAsset asset;

    private void Awake() {
        nextLogbookAsset = asset;
    }
}
