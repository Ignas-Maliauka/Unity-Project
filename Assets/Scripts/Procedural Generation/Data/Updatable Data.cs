using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdatableData : ScriptableObject
{
#if UNITY_EDITOR
    public event System.Action onValuesUpdated;
    public bool autoUpdate;

    public void notifyOfUpdatedValues()
    {
        UnityEditor.EditorApplication.update -= notifyOfUpdatedValues;
        if (onValuesUpdated != null)
        {
            onValuesUpdated();
        }
    }

    protected virtual void OnValidate()
    {
        //UnityEditor.EditorApplication.delayCall += _OnValidate;
        if (autoUpdate)
        {
            UnityEditor.EditorApplication.update += notifyOfUpdatedValues;
        }
    }
#endif
}
