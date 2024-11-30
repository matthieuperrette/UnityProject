using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class MenuAnimation : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private GameObject parent;
    private Transform transformParent;
    private Graphic uiGraphic;
    public float dureeAnimation;
    private Vector3 posDebut;
    public Vector3 posFin;
    private Vector3 scaleDebut;
    public Vector3 scaleFin = new Vector3(1.5f, 1.5f, 1f);
    private Color couleurDebut;
    public Color couleurFin;
    private float tempsEcoulee = 0.0f;
    private bool isAnimating = false;
    private bool inverse = false;

    void Start()
    {
        parent = gameObject;
        transformParent = parent.transform;
        uiGraphic = GetComponent<Graphic>();
        posDebut = transform.position;
        scaleDebut = transform.localScale;
        couleurDebut = uiGraphic.color; 
    }

    void Update()
    {
        if (isAnimating)
        {
            tempsEcoulee += Time.deltaTime;
            float t = Mathf.Clamp01(tempsEcoulee / dureeAnimation);

            if (!inverse)
            {
                transformParent.position = Vector3.Lerp(posDebut, posDebut + posFin, t);
                transformParent.localScale = Vector3.Lerp(scaleDebut, scaleFin, t);
                uiGraphic.color = Color.Lerp(couleurDebut, couleurFin, t);
            }
            else
            {
                transformParent.position = Vector3.Lerp(posDebut + posFin, posDebut, t);
                transformParent.localScale = Vector3.Lerp(scaleFin, scaleDebut, t);
                uiGraphic.color = Color.Lerp(couleurFin, couleurDebut,  t);
            }
            if (t >= 1.0f) //fin de l'animation
            {
                isAnimating = false;
                tempsEcoulee = 0.0f;
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isAnimating || inverse)
        {
            inverse = false;
            StartAnimation();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isAnimating || !inverse)
        {
            inverse = true;
            StartAnimation();
        }
    }

    public void StopAnimating()
    {
        isAnimating = false;
        uiGraphic.color = couleurDebut;
        transformParent.position = posDebut;
        transformParent.localScale = scaleDebut;
    }
    
    // Méthode pour lancer l'animation
    public void StartAnimation()
    {
        //elapsedTime = animationDuration * Mathf.Clamp01(elapsedTime / animationDuration);
        isAnimating = true;
    }
}