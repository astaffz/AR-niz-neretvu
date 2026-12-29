using System;
using UnityEngine;

public class POIFocus : MonoBehaviour
{
    [SerializeField] private float transitionLength = 0.6f;
    [SerializeField] private float zoomLevel = 2f;

    public Transform CurrentView => currentView;
    public static event Action<POIFocus> FocusChanged;
    public static event Action<POIFocus> MoveFinished;

    private Vector3 homePosition, homeScale;
    private Quaternion homeRotation;

    private Vector3 transitionStartPosition, transitionStartScale;
    private Quaternion transitionStartRotation;

    private Vector3 transitionEndPosition, TransitionEndScale;
    private Quaternion transitionEndRotation;


    private Vector3 focusPosition;
    private Quaternion focusRotation;

    private Transform currentView;
    private float transitionProgress;

    

    private void Awake()
    {
        homePosition = transform.localPosition;
        homeRotation = transform.localRotation;
        homeScale = transform.localScale;

        BeginMove();
        transitionProgress = 1f;
    }

    public void Focus(Transform view)
    {
        if (currentView == view)
            return;
        Vector3 viewPosition = transform.InverseTransformPoint(view.position);
        Quaternion viewRotation = Quaternion.Inverse(transform.rotation) * view.rotation;

        Transform cam = Camera.main.transform;
        focusRotation = cam.rotation * Quaternion.Inverse(viewRotation);
        focusPosition = cam.position - focusRotation * (viewPosition * homeScale.x * zoomLevel);

        currentView = view;
        BeginMove();
        FocusChanged?.Invoke(this);
    }
    public void Back()
    {
        currentView = null;
        BeginMove();
        FocusChanged?.Invoke(this);
    }

    private void BeginMove()
    {
        transitionStartPosition = transform.position;
        transitionStartRotation = transform.rotation;
        transitionStartScale = transform.localScale;
        transitionProgress = 0f;
    }

    private void LateUpdate()
    {
        bool wasMoving = transitionProgress < 1f;
        transitionProgress = Mathf.MoveTowards(transitionProgress, 1f, Time.deltaTime / transitionLength);
        float t = Mathf.SmoothStep(0f, 1f, transitionProgress);

        Vector3 goalPosition = focusPosition;
        Quaternion goalRotation = focusRotation;
        Vector3 goalScale = homeScale * zoomLevel;

        if (currentView == null)
        {
            goalPosition = transform.parent.TransformPoint(homePosition);
            goalRotation = transform.parent.rotation * homeRotation;
            goalScale = homeScale;
        }
        transform.position = Vector3.Lerp(transitionStartPosition, goalPosition, t);
        transform.rotation = Quaternion.Slerp(transitionStartRotation, goalRotation, t);
        transform.localScale = Vector3.Lerp(transitionStartScale, goalScale, t);

        if (wasMoving && transitionProgress >= 1f)
            MoveFinished?.Invoke(this);
    }
}
