using UnityEngine;
using DG.Tweening;

public class SpiritualBoost : MonoBehaviour
{
    //valeur du boost
    public float TheBoost = 50f;

    //cible 
    public Transform Target;

    private void Start()
    {
        //on recupère le joueur comme étant la cible
        Target = GameObject.FindGameObjectWithTag("Player").transform;

        // Effet de pulsation pour le boost spirituel
        transform.DOScale(transform.localScale * 1.1f, 0.5f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetLink(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        //si le joueur touche le boost il reçoit son effet 
        if (collision.transform.tag == "Player")
        {
            Boost();
        }
    }

    //fonction pour le boost
    public void Boost()
    {
        Target.GetComponent<Animator>().SetTrigger("Boost");
        if (Target.GetComponent<Player>().currentMana <= 50)
        {
            Target.GetComponent<Player>().currentMana += TheBoost;
        }
        else
        {
            Target.GetComponent<Player>().currentMana = 100;
        }
        Debug.Log("Le joueur a reçu " + TheBoost + " points d'energie spirituel");
        Destroy(gameObject);
    }
}
