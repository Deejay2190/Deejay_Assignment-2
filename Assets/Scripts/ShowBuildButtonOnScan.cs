using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ShowBuildButtonOnScan : MonoBehaviour
{
    public ARTrackedImageManager manager;
    public GameObject buildButton;

    void OnEnable() => manager.trackablesChanged.AddListener(OnChanged);
    void OnDisable() => manager.trackablesChanged.RemoveListener(OnChanged);

    void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> e)
    {
        foreach (var img in e.added)
            if (img.trackingState == TrackingState.Tracking) buildButton.SetActive(true);

        foreach (var img in e.updated)
            if (img.trackingState == TrackingState.Tracking) buildButton.SetActive(true);
    }
}
