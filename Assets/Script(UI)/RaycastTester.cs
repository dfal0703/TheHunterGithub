using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class RaycastTester : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            List<RaycastResult> results = new List<RaycastResult>();
            PointerEventData pointerData = new PointerEventData(EventSystem.current)
            {
                position = Input.mousePosition
            };
            EventSystem.current.RaycastAll(pointerData, results);

            Debug.Log($"Raycast hits at {Input.mousePosition}:");
            foreach (var result in results)
            {
                CanvasGroup cg = result.gameObject.GetComponent<CanvasGroup>();
                bool blocksRaycasts = cg != null && cg.blocksRaycasts;

                Debug.Log($"- {result.gameObject.name} (CanvasGroup.blocksRaycasts: {blocksRaycasts})");
            }
        }
    }
}