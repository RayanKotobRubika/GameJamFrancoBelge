using UnityEngine;
using DG.Tweening;
using System.Collections;

public class WaterPuddle : MonoBehaviour
{
    [SerializeField] float finalScale = 0.6f;
    [SerializeField] float scaleDuration = 0.6f;
    [SerializeField] float unscaleDuration = 1.2f;
    [SerializeField] float lifetime = 0.6f;

    [HideInInspector] public bool isDone = false;

    void Start()
    {
        gameObject.transform.DOScale(0, 0);
        StartCoroutine(PuddleLife());   
    }

IEnumerator PuddleLife()
    {
        gameObject.transform.DOScale(finalScale, scaleDuration);

        yield return new WaitForSeconds(lifetime);

        gameObject.transform.DOScale(0, unscaleDuration).OnComplete(() => Destroy(gameObject));
        isDone = true;
    }
}
