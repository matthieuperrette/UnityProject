using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuAnimation : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private GameObject parent;
    private Transform transformParent;
    private Graphic uiGraphic;
    public float animationDuration;
    private Vector3 startPosition;
    public Vector3 endPosition;
    private Vector3 startScale;
    public Vector3 endScale = new Vector3(1.5f, 1.5f, 1f);
    private Color startColor;
    public Color endColor;
    private float elapsedTime = 0.0f;
    private bool isAnimating = false;
    private bool reversed = false;

    void Start()
    {
        parent = gameObject;
        transformParent = parent.transform;
        uiGraphic = GetComponent<Graphic>();
        startPosition = transform.position;
        startScale = transform.localScale;
        startColor = uiGraphic.color; 
    }

    void Update()
    {
        if (isAnimating)
        {
            // Avancer le temps
            elapsedTime += Time.deltaTime;

            // Calculer le pourcentage d'avancement (t)
            float t = Mathf.Clamp01(elapsedTime / animationDuration);

            if (!reversed)
            {
                // Interpoler position, rotation, échelle, et couleur vers "end"
                transformParent.position = Vector3.Lerp(startPosition, startPosition + endPosition, t);
                transformParent.localScale = Vector3.Lerp(startScale, endScale, t);
                uiGraphic.color = Color.Lerp(startColor, endColor, t);
            }
            else
            {
                // Interpoler position, rotation, échelle, et couleur vers "start"
                transformParent.position = Vector3.Lerp(startPosition + endPosition, startPosition, t);
                transformParent.localScale = Vector3.Lerp(endScale, startScale, t);
                uiGraphic.color = Color.Lerp(endColor, startColor,  t);
            }

            // Arrêter l'animation une fois terminée
            if (t >= 1.0f)
            {
                isAnimating = false;
                elapsedTime = 0.0f;
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Déclencher l'animation au survol
        if (!isAnimating || reversed)
        {
            reversed = false;
            StartAnimation();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // Revenir à l'état initial lorsque la souris quitte l'objet
        if (!isAnimating || !reversed)
        {
            reversed = true;
            StartAnimation();
        }
    }

    public void stopAnimating()
    {
        isAnimating = false;
        uiGraphic.color = startColor;
        transformParent.position = startPosition;
        transformParent.localScale = startScale;
    }
    
    // Méthode pour lancer l'animation
    public void StartAnimation()
    {
        //elapsedTime = animationDuration * Mathf.Clamp01(elapsedTime / animationDuration);
        isAnimating = true;
    }
}