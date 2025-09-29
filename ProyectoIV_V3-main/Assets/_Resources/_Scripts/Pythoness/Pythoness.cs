using UnityEngine;
using System.Collections;
using System.Linq;
using RL.PlayerController;

public class Pythoness : HealthComponent
{
    public enum PythonessState
    {
        Waiting,
        Moving,
        Showing,
    }

    public enum CardType
    {
        Freeloader = 0,
        DevastatingBlow = 1,
        Lighthammer = 2,
        Projectile = 3,
        Lucky = 4,
        Vampire = 5
    }

    public PythonessState state = PythonessState.Waiting;

    private DungeonRoom parentRoom;

    [Header("Camera Movement Settings")]
    public float cameraMoveDuration = 2f;
    public AnimationCurve heightCurve = AnimationCurve.EaseInOut(0, 0, 1, 0);
    public Transform cameraTargetPosition;      // Punto al que mover la c�mara

    [SerializeField] private Transform[] cardsSpawnPositions;
    [SerializeField] private Material[] cardsMats;
    [SerializeField] private GameObject cardPrefab;
    public CardType[] cardsTypes = new CardType[3];
    public SO_Habilidades[] playerAbilities;

    private bool _hasSelectedCard = false;

    [HideInInspector] public PythonessCard[] cards;

    public PythonessCard selectedCard;
    public int retiredCardIndex;
    public bool[] hasBeenRetired = new bool[3];

    private Rigidbody _rb;


    private Animator _animator;
    PythonessAnimationsHandler _pythonessAnimationsHandler;

    private void Start()
    {
        parentRoom = GetComponentInParent<DungeonRoom>();

        cards = new PythonessCard[cardsSpawnPositions.Length];
        
        _animator = GetComponentInChildren<Animator>();
        
        ChooseCardsAbilities(); 
    }

    private void ChooseCardsAbilities()
    {
        int[] result = Enumerable
            .Range(0, 6)
            .OrderBy(x => Random.value)
            .Take(3)
            .ToArray();

        for (int i = 0; i < result.Length; i++)
        {
            cardsTypes[i] = (CardType)result[i];
        }
    }
    protected override void Die()
    {
        if (state != PythonessState.Waiting)
            return;

        //TODO : FREEZEAR AL JUGADOR

        StartCoroutine(MoveCameraToPythoness());
    }

    public IEnumerator MoveCameraToPythoness()
    {
        PlayerDependencies.Instance.playerController._PitonisaOn = true;
        Debug.Log("Moving camera to pythoness...");

        state = PythonessState.Moving;
        GetComponent<BoxCollider>().enabled = false;
        Destroy(GetComponent<Rigidbody>());

        Transform cam = Camera.main.transform;
        Vector3 startPos = cam.position;
        Quaternion startRot = cam.rotation;

        Vector3 endPos = cameraTargetPosition.position;
        Quaternion endRot = Quaternion.LookRotation(cameraTargetPosition.forward);

        yield return StartCoroutine(DoMove(cam, startPos, endPos, startRot, endRot, cameraMoveDuration));

        //_animator.SetTrigger("ShowCards");
        ShowCards();

        yield return new WaitUntil(() => _hasSelectedCard == true);

        yield return StartCoroutine(DoMove(cam, endPos, startPos, endRot, startRot, cameraMoveDuration));
        PlayerDependencies.Instance.playerController._PitonisaOn = false;

        GetComponent<BoxCollider>().enabled = true;
        Rigidbody rb = gameObject.AddComponent<Rigidbody>();

        rb.isKinematic = true;

        //TODO : UNFREEZEAR AL JUGADOR
    }

    private IEnumerator DoMove(Transform cam,
                               Vector3 fromPos, Vector3 toPos,
                               Quaternion fromRot, Quaternion toRot,
                               float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float t = elapsed / duration;

            Vector3 pos = Vector3.Lerp(fromPos, toPos, t);
            pos += Vector3.up * heightCurve.Evaluate(t);
            cam.position = pos;

            cam.rotation = Quaternion.Slerp(fromRot, toRot, t);

            elapsed += Time.deltaTime;
            yield return null;
        }

        cam.position = toPos + Vector3.up * heightCurve.Evaluate(1f);
        cam.rotation = toRot;
    }

    public void ShowCards()
    {
        for (int i = 0; i < 3; i++) 
        {
            GameObject newCard = Instantiate(cardPrefab,
                cardsSpawnPositions[i]);
            PythonessCard pyCard = newCard.GetComponent<PythonessCard>();
            cards[i] = pyCard;

            pyCard.cardIndex = i;
            pyCard.SpawnCard();
            
            newCard.GetComponentInChildren<Renderer>().material = cardsMats[(int)cardsTypes[i]];
            pyCard.cardType = cardsTypes[i];
        }
        
        state = PythonessState.Showing;
    }

    public void RetireCard(int index)
    {
        // Check if all cards have already been retired
        bool allRetired = cards.All(c => c.hasBeenRetired);

        if (allRetired)
        {
            _animator.SetTrigger("HideCards");
            _hasSelectedCard = true;
            return;
        }

        // If the targeted card is already retired, move to the next index
        if (cards[index].hasBeenRetired)
        {
            index = (index + 1) % cards.Length;
        }

        // Retire the selected card
        cards[index].RetireCard();
    }

    public void ApplyAbility(int abilityIndex)
    {
        PlayerDependencies.Instance.playerHabilidades.InstanceHabilidad(playerAbilities[abilityIndex]);
    }


    public void BlockCards() 
    {
        foreach (PythonessCard card in cards) 
        {
            card.canBeChosen = false;
        }
    }
}