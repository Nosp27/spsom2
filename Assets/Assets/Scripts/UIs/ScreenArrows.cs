using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScreenArrows : MonoBehaviour
{
    class Arrow
    {
        public RectTransform point;
        public Image rendering;

        public Arrow(GameObject go)
        {
            point = go.GetComponent<RectTransform>();
            rendering = go.GetComponentInChildren<Image>();
        }

        public void PointTo(Camera cam, Transform pointTo)
        {
            var screenPoint = cam.WorldToScreenPoint(pointTo.position);
            var offScreen = screenPoint.x < 0 || screenPoint.x > Screen.width || screenPoint.y < 0 ||
                            screenPoint.y > Screen.height;
            rendering.enabled = offScreen;
            screenPoint.x = Mathf.Clamp(screenPoint.x, 0, Screen.width);
            screenPoint.y = Mathf.Clamp(screenPoint.y, 0, Screen.height);
            var rotation = Quaternion.LookRotation(
                Vector3.forward, screenPoint - (Vector3)Screen.safeArea.center
            );
            point.position = screenPoint;
            point.rotation = rotation;
        }

        public void SetVisible(bool on)
        {
            point.gameObject.SetActive(on);
        }
    }

    public int maxArrows = 5;
    private Arrow[] arrows;
    public GameObject arrowPrefab;

    private List<Transform> aims = new();
    private Camera mainCam;

    private void Start()
    {
        mainCam = Camera.main;
        arrows = new Arrow[maxArrows];
        for (int i = 0; i < maxArrows; i++)
        {
            var ins = Instantiate(arrowPrefab, transform);
            arrows[i] = new Arrow(ins);
        }
    }

    void Update()
    {
        // foreach (var t in FindObjectsByType<BoxCollider>(FindObjectsSortMode.None))
        // {
        //     Track(t.transform);
        // }
        
        int i = 0;
        for (;;)
        {
            if (i >= aims.Count)
            {
                break;
            }

            if (!aims[i])
            {
                Untrack(i);
            }
            else
            {
                arrows[i].PointTo(mainCam, aims[i]);
                i++;
            }
        }
    }

    public void Track(Transform t)
    {
        if (aims.Count == maxArrows)
        {
            Debug.LogWarning("Too many objects to track");
        }

        if (aims.Contains(t))
        {
            return;
        }

        aims.Add(t);
        arrows[aims.Count - 1].SetVisible(true);
    }

    public void Untrack(int i)
    {
        aims.RemoveAt(i);
        arrows[i].SetVisible(false);
    }
}