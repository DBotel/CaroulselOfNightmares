using UnityEngine;
using DG.Tweening;
using System.Collections;

public class PythonessCard : MonoBehaviour
{
    [HideInInspector] public bool canBeChosen = false;

    private Animator _animator;
    private Pythoness _pythoness;

    public int cardIndex;
    public bool hasBeenRetired;
    
    public Pythoness.CardType cardType;

    private void Awake()
    {
        _animator = GetComponentInChildren<Animator>();
        _pythoness = GetComponentInParent<Pythoness>();
    }

    public void SpawnCard() 
    {
        transform.localPosition= Vector3.zero;
        Vector3 finalPosition = new Vector3(transform.position.x, transform.position.y + 2.4f, transform.position.z);
        transform
            .DOMove(finalPosition, 1f)
            .OnComplete(() =>
            {
                ChangeToChooseState();
            });
    }

    private void ChangeToChooseState() 
    {
        _animator.SetBool("Idle", true);
        canBeChosen = true;
    }
    private IEnumerator HasSelectedCard() 
    {
        _animator.SetBool("Idle", false);

        yield return new WaitForSeconds(1);

        _animator.SetBool("Idle", true);

        Vector3 finalPosition = new Vector3(transform.position.x, transform.position.y - 2.4f, transform.position.z);
        transform
            .DOMove(finalPosition, 1f)
            .OnComplete(() =>
            {
                ChangeToChooseState();
                _pythoness.selectedCard = this;
                hasBeenRetired = true;
                _pythoness.ApplyAbility(cardIndex);
                _pythoness.RetireCard(cardIndex);
                Destroy(gameObject);
            });


    }

    public void RetireCard() 
    {
        Vector3 finalPosition = new Vector3(transform.position.x, transform.position.y - 2.4f, transform.position.z);
        transform
            .DOMove(finalPosition, 1f)
            .OnComplete(() =>
            {
                ChangeToChooseState();
                hasBeenRetired = true;
                _pythoness.RetireCard(cardIndex);
                Destroy(gameObject);
            });
    }

    public void OnClicked()
    {
        Debug.LogError("Detectado!");
        if (!canBeChosen) return;

        _pythoness.BlockCards();

        StartCoroutine(HasSelectedCard());
    }

}

