using Assets.Scripts.Cards;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Playables;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpUI : MonoBehaviour
{
    public List<UpgradeCard> allCards;
    public Button[] cardButtons;
    public Image[] cardImages;
    public Text[] cardTexts;

    public Button[] cardButtonsAlt;
    public Image[] cardImagesAlt;
    public Text[] cardTextsAlt;

    public Sprite yinYangBall1Sprite;
    public Sprite ReimuSigilSprite;
    public Sprite BarrierSprite;

    void InitializeCards()
    {
        allCards = new List<UpgradeCard>
    {
        new UpgradeCard
        {
            cardName = "YinYangBall_0",
            sprite = yinYangBall1Sprite,
            description = "Шар инь-янь, который стреляет во врагов самонаводящимися снарядами",
            level = 1,
            abilityType = AbilityType.YinYangBall,
            nextLevels = new int[] {2},
            isUnlocked = false
        },
        new UpgradeCard
        {
            cardName = "YinYangBall_1",
            sprite = yinYangBall1Sprite,
            description = "Выбрать улучшение",
            level = 2,
            abilityType = AbilityType.YinYangBall,
            nextLevels = new int[] {3,5},
            isUnlocked = false
        },
        new UpgradeCard
        {
            cardName = "YinYangBall_A1",
            sprite = yinYangBall1Sprite,
            description = "Получить еще один шар, но снаряды не наводятся",
            level = 3,
            abilityType = AbilityType.YinYangBall,
            nextLevels = new int[] {4},
            isUnlocked = false
        },
        new UpgradeCard
        {
            cardName = "YinYangBall_A2",
            sprite = yinYangBall1Sprite,
            description = "Лазер из шаров",
            level = 4,
            abilityType = AbilityType.YinYangBall,
            nextLevels = new int[] {},
            isUnlocked = false
        },
        new UpgradeCard
        {
            cardName = "YinYangBall_B1",
            sprite = yinYangBall1Sprite,
            description = "Получить еще два шара, которые наносят только контактный урон",
            level = 5,
            abilityType = AbilityType.YinYangBall,
            nextLevels = new int[] {6},
            isUnlocked = false
        },
        new UpgradeCard
        {
            cardName = "YinYangBall_B2",
            sprite = yinYangBall1Sprite,
            description = "Полуучить еще 2 шара, шары образуют паутину",
            level = 6,
            abilityType = AbilityType.YinYangBall,
            nextLevels = new int[] {},
            isUnlocked = false
        },
        
        new UpgradeCard
        {
            cardName = "ReimuSigil_0",
            sprite = ReimuSigilSprite,
            description = "Выстреливает божественной печатью",
            level = 1,
            abilityType = AbilityType.ReimuSigil,
            nextLevels = new int[] {2},
            isUnlocked = false
        },
        new UpgradeCard
        {
            cardName = "ReimuSigil_1",
            sprite = ReimuSigilSprite,
            description = "Выбрать улучшение",
            level = 2,
            abilityType = AbilityType.ReimuSigil,
            nextLevels = new int[] {3,5},
            isUnlocked = false
        },
        new UpgradeCard
        {
            cardName = "ReimuSigil_A1",
            sprite = ReimuSigilSprite,
            description = "Печать немного уменьшается, вместе со взрывом, а скорость её полёта увеличивается",
            level = 3,
            abilityType = AbilityType.ReimuSigil,
            nextLevels = new int[] {4},
            isUnlocked = false
        },
        new UpgradeCard
        {
            cardName = "ReimuSigil_A2",
            sprite = ReimuSigilSprite,
            description = "Печать выстреливается чаще, и каждые 10 раз, появляется усиленная версия",
            level = 4,
            abilityType = AbilityType.ReimuSigil,
            nextLevels = new int[] {},
            isUnlocked = false
        },
        new UpgradeCard
        {
            cardName = "ReimuSigil_B1",
            sprite = ReimuSigilSprite,
            description = "У печати увеличивается радиус взрыва, она наносит полный урон всем противникам, попавшим в радиус, и летит от игрока медленнее",
            level = 5,
            abilityType = AbilityType.ReimuSigil,
            nextLevels = new int[] {6},
            isUnlocked = false
        },
        new UpgradeCard
        {
            cardName = "ReimuSigil_B2",
            sprite = ReimuSigilSprite,
            description = "Печать выстреливается реже, и имеет большой радиус, в эпицентре наносит огромный урон",
            level = 6,
            abilityType = AbilityType.ReimuSigil,
            nextLevels = new int[] {},
            isUnlocked = false
        },

         new UpgradeCard
        {
            cardName = "ReimuBarrier_0",
            sprite = BarrierSprite,
            description = "Получить барьер, который отталкивает противников",
            level = 1,
            abilityType = AbilityType.Barrier,
            nextLevels = new int[] {2},
            isUnlocked = false
        },
        new UpgradeCard
        {
            cardName = "ReimuBarrier_1",
            sprite = BarrierSprite,
            description = "Выбрать улучшение",
            level = 2,
            abilityType = AbilityType.Barrier,
            nextLevels = new int[] {3,5},
            isUnlocked = false
        },
        new UpgradeCard
        {
            cardName = "ReimuBarrier_A1",
            sprite = BarrierSprite,
            description = "Барьер отталкивает сильнее, а также наносит урон при отталкивании",
            level = 3,
            abilityType = AbilityType.Barrier,
            nextLevels = new int[] {4},
            isUnlocked = false
        },
        new UpgradeCard
        {
            cardName = "ReimuBarrier_A2",
            sprite = BarrierSprite,
            description = "При отталкивании барьер оставляет после себя торнадо, которое наносит урон и замедляет",
            level = 4,
            abilityType = AbilityType.Barrier,
            nextLevels = new int[] {},
            isUnlocked = false
        },
        new UpgradeCard
        {
            cardName = "ReimuBarrier_B1",
            sprite = BarrierSprite,
            description = "Барьер также пассивно замедляет всех противников вокруг героя",
            level = 5,
            abilityType = AbilityType.Barrier,
            nextLevels = new int[] {6},
            isUnlocked = false
        },
        new UpgradeCard
        {
            cardName = "ReimuBarrier_B2",
            sprite = BarrierSprite,
            description = "Барьер блокирует одно получение урона раз в 3 минуты и сильно отталкивает",
            level = 6,
            abilityType = AbilityType.Barrier,
            nextLevels = new int[] {},
            isUnlocked = false
        }
    };
    }

    public void ShowCards(List<UpgradeCard> cards)
    {
        for (int i = 0; i < cardButtonsAlt.Length; i++)
        {
            cardButtonsAlt[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < cardButtons.Length; i++)
        {            
            if (i < cards.Count)
            {
                cardButtons[i].gameObject.SetActive(true);
                cardImages[i].sprite = cards[i].sprite;
                cardTexts[i].text = cards[i].description;
                cardButtons[i].onClick.RemoveAllListeners();

                UpgradeCard selectedCard = cards[i];
                cardButtons[i].onClick.AddListener(() => OnCardSelected(selectedCard));
            }
            else
            {
                cardButtons[i].gameObject.SetActive(false);
            }
        }
    }

    void OnCardSelected(UpgradeCard selectedCard)
    {        
        selectedCard.isUnlocked = true;

        //Если есть альтернатива прокачки
        if (selectedCard.nextLevels.Length > 1)
        {
            for (int i = 0; i < cardButtons.Length; i++)
            {
                cardButtons[i].gameObject.SetActive(false);
            }

            for (int i = 0; i < cardButtonsAlt.Length; i++)
            {
                UpgradeCard nextCard = allCards.Find(card =>
                   card.abilityType == selectedCard.abilityType && card.level == selectedCard.nextLevels[i]);
                if (nextCard != null)
                {
                    cardButtonsAlt[i].gameObject.SetActive(true);

                    cardImagesAlt[i].sprite = nextCard.sprite;
                    cardTextsAlt[i].text = nextCard.description;
                    cardButtonsAlt[i].onClick.RemoveAllListeners();
                    cardButtonsAlt[i].onClick.AddListener(() => OnCardSelected(nextCard));
                }
            }
        }
        else
        {
            // Применяем способность к игроку
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            AbilitySystem abilitySystem = player.GetComponent<AbilitySystem>();
            abilitySystem.ApplyAbilityToPlayer(selectedCard);
            // Скрываем UI
            gameObject.SetActive(false);
            GameManager.Instance.ResumeGame();
        }
    }
    public List<UpgradeCard> GetAvailableCards(AbilityType ability)
    {
        //инициализация всех карт
        if (allCards == null || allCards.Count == 0)
            InitializeCards();

        List<UpgradeCard> available = new List<UpgradeCard>();

        // Находим текущий уровень способности
        UpgradeCard currentCard = allCards.Find(card =>
            card.abilityType == ability && card.level == GetCurrentLevel(ability));

        if (currentCard == null)
        {
            // Если способности нет - предлагаем уровень 1
            UpgradeCard level1Card = allCards.Find(card =>
                card.abilityType == ability && card.level == 1);
            if (level1Card != null) available.Add(level1Card);
        }
        else
        {
            // Добавляем следующий уровень из nextLevels
            if (currentCard.nextLevels.Length == 1)
            {
                UpgradeCard nextCard = allCards.Find(card =>
                    card.abilityType == ability && card.level == currentCard.nextLevels[0]);
                if (nextCard != null) available.Add(nextCard);
            }
        }

        return available;
    }
    public List<UpgradeCard> GetAllAvailableCards()
    {
        List<UpgradeCard> available = new List<UpgradeCard>();

        // Для каждой способности получаем доступные карточки
        foreach (AbilityType ability in System.Enum.GetValues(typeof(AbilityType)))
        {
            available.AddRange(GetAvailableCards(ability));
        }

        return available;
    }

    private int GetCurrentLevel(AbilityType ability)
    {
        // Возвращает текущий уровень способности (максильный из прокачанных)
        List<UpgradeCard> playerCards = allCards.Where(card =>
            card.abilityType == ability && card.isUnlocked).ToList();
        return playerCards.Count > 0 ? playerCards.Max(card => card.level) : 0;
    }

    public List<UpgradeCard> GetRandomCards(int count, List<UpgradeCard> availableCards)
    {
        List<UpgradeCard> randomCards = new List<UpgradeCard>();

        for (int i = 0; i < count && availableCards.Count > 0; i++)
        {
            int randomIndex = Random.Range(0, availableCards.Count);
            randomCards.Add(availableCards[randomIndex]);
            availableCards.RemoveAt(randomIndex);
        }

        return randomCards;
    }
}
