using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    private static int sortingOrder;
    private const float DISAPPEAR_TIMER_MAX = 1f;
    private TextMeshPro textMesh;
    float disappearTimer;
    private Color textColor;
    private Vector3 moveVector;
    public static DamagePopup Create(Vector2 position, float damageAmount, bool isCriticalHit)
    {
        Transform damagePopupTransform = Instantiate(GameAssets.I.pfDamagePopup, position, Quaternion.identity);
        DamagePopup damagePopup = damagePopupTransform.GetComponent<DamagePopup>();
        damagePopup.Setup(damageAmount, isCriticalHit);
        return damagePopup;
    }
    private void Awake()
    {
        textMesh = GetComponent<TextMeshPro>();
    }
    public void Setup(float damageAmount, bool isCriticalHit)
    {
        textMesh.text = ((int)damageAmount).ToString();
        if (!isCriticalHit)
        {
            textMesh.fontSize = 10;
            textColor = Color.yellow;
        }
        else
        {
            textMesh.fontSize = 14;
            textColor = Color.red;
        }
        textMesh.color = textColor;
        disappearTimer = 1f;

        sortingOrder++;
        textMesh.sortingOrder = sortingOrder;
        moveVector = new Vector3(0.7f, 1) * 2f;
    }

    private void Update()
    {
        transform.position += moveVector * Time.deltaTime;
        moveVector -= moveVector * Time.deltaTime;

        if(disappearTimer > DISAPPEAR_TIMER_MAX * 0.5f)
        {
            float increaseScaleAmount = 0.5f;
            transform.localScale += Vector3.one * increaseScaleAmount * Time.deltaTime;
        }
        else
        {
            float decreaseScaleAmount = 0.5f;
            transform.localScale -= Vector3.one * decreaseScaleAmount * Time.deltaTime;
        }
        disappearTimer -= Time.deltaTime;
        if(disappearTimer < 0)
        {
            float disappearSpeed = 3f;
            textColor.a -= disappearSpeed * Time.deltaTime;
            textMesh.color = textColor; ;
            if(textColor.a <0)
            {
                Destroy(gameObject);
            }
        }
    }
}
