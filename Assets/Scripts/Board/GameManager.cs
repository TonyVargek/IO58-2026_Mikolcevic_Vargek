using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField]
    private GameUI gameUI;
    
    [SerializeField]
    private HexBoard board;

    public TurnState CurrentState { get; private set; }

    public List<Player> Players { get; private set; }

    public Player CurrentPlayer => Players[currentPlayerIndex];

    private int currentPlayerIndex;

    public int InitialPlacementRound { get; private set; }
    private int initialPlacementTurn;

    public HexVertex InitialSettlementVertex { get; private set; }

    public TradeOffer CurrentTradeOffer { get; private set; }

    private bool gameOver;

    private DevelopmentCardDeck developmentCardDeck;
    public bool HasDevelopmentCards =>
        developmentCardDeck != null &&
        developmentCardDeck.RemainingCards > 0;

    private int turnNumber;
    public int CurrentTurnNumber => turnNumber;

    private bool hasPlayedDevelopmentCard;
    public bool HasPlayedDevelopmentCard =>
    hasPlayedDevelopmentCard;

    private int roadBuildingRoadsRemaining;

    private int yearOfPlentyResourcesRemaining;

    public int YearOfPlentyResourcesRemaining =>
        yearOfPlentyResourcesRemaining;

    private bool monopolyResourceSelected;

    private void Awake()
    {
        Instance = this;

        developmentCardDeck = new DevelopmentCardDeck();

        turnNumber = 1;
        hasPlayedDevelopmentCard = false;

        InitialPlacementRound = 1;
        initialPlacementTurn = 0;
        CurrentState = TurnState.InitialSettlement;

        Players = new List<Player>
        {
            new Player("Player 1", PlayerColor.Red),
            new Player("Player 2", PlayerColor.Blue),
            new Player("Player 3", PlayerColor.White),
            new Player("Player 4", PlayerColor.Orange)
        };

        currentPlayerIndex = 0;

        CurrentState = TurnState.InitialSettlement;

        //TestGiveRoadBuilding();//////////////////////////////////
        //TestBankTrade();
        //TestPorts();

        gameUI.Refresh();
    }

    public void NextTurn()
    {
        if (gameOver)
            return;

        currentPlayerIndex++;
        turnNumber++;
        hasPlayedDevelopmentCard = false;

        if (currentPlayerIndex >= Players.Count)
            currentPlayerIndex = 0;

        Debug.Log($"Current Player: {CurrentPlayer.Name} ({CurrentPlayer.PlayerColor})");
        DiceManager.Instance.NewTurn();
        CurrentState = TurnState.WaitingForRoll;
        gameUI.Refresh();
    }

    public void SetTradeOffer(TradeOffer offer)
    {
        CurrentTradeOffer = offer;

        Debug.Log(
            $"{offer.Sender.Name} posted a trade offer.");

        Debug.Log("About to call gameUI.ShowTradeOffer().");

        gameUI.ShowTradeOffer(offer);
    }

    public void ClearTradeOffer()
    {
        CurrentTradeOffer = null;
    }

    public void RefreshUI()
    {
        gameUI.Refresh();
    }

    public void BeginBuildingPhase()
    {
        CurrentState = TurnState.Building;
        RefreshUI();
    }

    public void BeginRobberPhase()
    {
        BeginRobberMovement();
    }

    public void BeginTrading()
    {
        if (CurrentState != TurnState.Building)
            return;

        CurrentState = TurnState.Trading;
        RefreshUI();
    }

    public void InitialSettlementPlaced(HexVertex vertex)
    {
        InitialSettlementVertex = vertex;

        if (InitialPlacementRound == 2)
        {
            vertex.GiveStartingResources(CurrentPlayer);
        }

        CurrentState = TurnState.InitialRoad;
        RefreshUI();
    }

    public void InitialRoadPlaced()
    {
        InitialSettlementVertex = null;
        AdvanceInitialPlacement();
    }

    private void AdvanceInitialPlacement()
    {
        if (InitialPlacementRound == 1)
        {
            initialPlacementTurn++;

            if (initialPlacementTurn >= Players.Count)
            {
                InitialPlacementRound = 2;
                initialPlacementTurn = Players.Count - 1;
            }
            else
            {
                currentPlayerIndex = initialPlacementTurn;
            }
        }
        else
        {
            initialPlacementTurn--;

            if (initialPlacementTurn < 0)
            {
                // Initial placement is finished.
                currentPlayerIndex = 0;
                CurrentState = TurnState.WaitingForRoll;

                DiceManager.Instance.NewTurn();
                RefreshUI();
                return;
            }

            currentPlayerIndex = initialPlacementTurn;
        }

        CurrentState = TurnState.InitialSettlement;
        RefreshUI();
    }

    public void BeginRobberMovement()
    {
        CurrentState = TurnState.MoveRobber;

        Debug.Log("Move the robber.");
        RefreshUI();
    }

    public void MoveRobberTo(HexTile tile)
    {
        if (CurrentState != TurnState.MoveRobber)
            return;

        board.MoveRobber(tile);

        Debug.Log($"Robber moved to {tile.name}.");

        List<Player> possibleVictims = GetPossibleVictims(tile);

        if (possibleVictims.Count == 0)
        {
            Debug.Log("No opponent with resources to steal.");

            CurrentState = TurnState.Building;
            RefreshUI();
            return;
        }

        if (possibleVictims.Count == 1)
        {
            StealResourceFrom(possibleVictims[0]);

            CurrentState = TurnState.Building;
            RefreshUI();
            return;
        }

        CurrentState = TurnState.ChoosingVictim;

        gameUI.ShowVictimSelection(possibleVictims);
    }

    private List<Player> GetPossibleVictims(HexTile tile)
    {
        Player currentPlayer = CurrentPlayer;

        List<Player> possibleVictims = new();

        foreach (HexVertex vertex in tile.Vertices)
        {
            if (vertex.Settlement == null)
                continue;

            Player owner = vertex.Settlement.Owner;

            if (owner == currentPlayer)
                continue;

            if (!owner.HasAnyResources())
                continue;

            if (!possibleVictims.Contains(owner))
                possibleVictims.Add(owner);
        }

        return possibleVictims;
    }

    public void StealResourceFrom(Player victim)
    {
        if (!victim.HasAnyResources())
        {
            Debug.Log($"{victim.Name} has no resources to steal.");
            return;
        }

        ResourceType stolenResource = victim.TakeRandomResource();

        CurrentPlayer.AddResource(stolenResource, 1);

        Debug.Log(
            $"{CurrentPlayer.Name} stole 1 {stolenResource} from {victim.Name}.");

        RefreshUI();
    }

    public void CheckForWinner()
    {
        if (gameOver)
            return;

        foreach (Player player in Players)
        {
            if (player.VictoryPoints >= 10) //zasad stavit 3 za testiranje
            {
                gameOver = true;

                Debug.Log($"{player.Name} wins with {player.VictoryPoints} Victory Points!");

                gameUI.ShowWinner(player);

                return;
            }
        }
    }

    public void ReplayGame()
    {
        Debug.Log("Starting a new game.");

        gameOver = false;

        currentPlayerIndex = 0;

        InitialPlacementRound = 1;
        initialPlacementTurn = 0;

        CurrentState = TurnState.InitialSettlement;

        Players = new List<Player>
        {
            new Player("Player 1", PlayerColor.Red),
            new Player("Player 2", PlayerColor.Blue),
            new Player("Player 3", PlayerColor.White),
            new Player("Player 4", PlayerColor.Orange)
        };

        DiceManager.Instance.NewTurn();

        board.Generate();

        gameUI.HideWinner();
        gameUI.HideVictimSelection();
        gameUI.Refresh();
    }

    public void TryAcceptTrade(Player acceptingPlayer)
    {
        if (CurrentTradeOffer == null)
        {
            return;
        }

        TradeOffer offer = CurrentTradeOffer;

        if (CurrentState != TurnState.Trading)
        {
            Debug.Log("The game is not currently in the trading phase.");
            return;
        }

        if (acceptingPlayer == offer.Sender)
        {
            Debug.Log("The player who made the offer cannot accept their own trade.");
            return;
        }

        foreach (var pair in offer.RequestedResources)
        {
            if (pair.Value <= 0)
                continue;

            if (!acceptingPlayer.CanAfford(pair.Key, pair.Value))
            {
                Debug.Log(
                    $"{acceptingPlayer.Name} cannot accept the trade. " +
                    $"They do not have enough {pair.Key}.");

                return;
            }
        }

        Debug.Log(
            $"{acceptingPlayer.Name} has enough resources to accept the trade.");

        foreach (var pair in offer.OfferedResources)
        {
            if (pair.Value <= 0)
                continue;

            if (!offer.Sender.CanAfford(pair.Key, pair.Value))
            {
                Debug.Log(
                    $"{offer.Sender.Name} can no longer fulfill the trade. " +
                    $"They do not have enough {pair.Key}.");

                return;
            }
        }

        Debug.Log("Both players can fulfill the trade.");

                // Remove resources from sender
        foreach (var pair in offer.OfferedResources)
        {
            if (pair.Value <= 0)
                continue;

            offer.Sender.SpendResource(pair.Key, pair.Value);
        }

        // Remove resources from accepting player
        foreach (var pair in offer.RequestedResources)
        {
            if (pair.Value <= 0)
                continue;

            acceptingPlayer.SpendResource(pair.Key, pair.Value);
        }

        // Give offered resources to accepting player
        foreach (var pair in offer.OfferedResources)
        {
            if (pair.Value <= 0)
                continue;

            acceptingPlayer.AddResource(pair.Key, pair.Value);
        }

        // Give requested resources to sender
        foreach (var pair in offer.RequestedResources)
        {
            if (pair.Value <= 0)
                continue;

            offer.Sender.AddResource(pair.Key, pair.Value);
        }

        Debug.Log(
            $"{acceptingPlayer.Name} accepted the trade with {offer.Sender.Name}.");
        
        ClearTradeOffer();

        gameUI.HideTradeOffer();

        CurrentState = TurnState.Building;

        RefreshUI();
    }

    public void DeclineTradeOffer()
    {
        if (CurrentTradeOffer == null)
        {
            Debug.Log("There is no active trade offer.");
            return;
        }

        Debug.Log("Trade offer was declined.");

        ClearTradeOffer();

        CurrentState = TurnState.Building;

        gameUI.HideTradeOffer();
        RefreshUI();
    }

    public void BuyDevelopmentCard()
    {
        if (CurrentState != TurnState.Building)
        {
            Debug.Log("You can only buy a development card while building.");
            return;
        }

        Player player = CurrentPlayer;

        if (!player.CanAffordDevelopmentCard())
        {
            Debug.Log(
                $"{player.Name} cannot buy a development card. " +
                "They need 1 Sheep, 1 Wheat, and 1 Ore.");

            return;
        }

        DevelopmentCardType? drawnCardType =
            developmentCardDeck.DrawCard();

        if (drawnCardType == null)
        {
            Debug.Log("There are no development cards left.");
            return;
        }

        DevelopmentCard card =
            new DevelopmentCard(
                drawnCardType.Value,
                turnNumber);

        player.Resources[ResourceType.Sheep]--;
        player.Resources[ResourceType.Wheat]--;
        player.Resources[ResourceType.Ore]--;

        player.AddDevelopmentCard(card);

        Debug.Log(
            $"{player.Name} bought a development card: {card.Type}");

        CheckForWinner();

        RefreshUI();
    }

    public void PlayDevelopmentCard(DevelopmentCard card)
    {
        if (card == null)
            return;

        Player player = CurrentPlayer;

        // The card must belong to the current player.
        if (!player.DevelopmentCards.Contains(card))
        {
            Debug.Log("This player does not own that development card.");
            return;
        }

        // Cannot play a card bought this turn.
        if (!card.CanBePlayed(turnNumber))
        {
            Debug.Log(
                $"{player.Name} cannot play {card.Type}. " +
                "It was bought this turn.");

            return;
        }

        // Only one development card per turn.
        if (hasPlayedDevelopmentCard)
        {
            Debug.Log(
                $"{player.Name} has already played a development card this turn.");

            return;
        }

        // Mark the card as played.
        hasPlayedDevelopmentCard = true;

        Debug.Log(
            $"{player.Name} played development card: {card.Type}");

        player.RemoveDevelopmentCard(card);

        if (card.Type == DevelopmentCardType.Knight)
        {
            player.PlayedKnight();

            Debug.Log(
                $"{player.Name} has played {player.KnightsPlayed} Knight(s).");

            UpdateLargestArmy();

            BeginRobberMovement();
            return;
        }

        if (card.Type == DevelopmentCardType.RoadBuilding)
        {
            roadBuildingRoadsRemaining = 2;

            CurrentState = TurnState.RoadBuilding;

            Debug.Log(
                $"{player.Name} played Road Building. " +
                "Place up to 2 roads.");

            RefreshUI();
            return;
        }

        if (card.Type == DevelopmentCardType.YearOfPlenty)
        {
            yearOfPlentyResourcesRemaining = 2;

            CurrentState = TurnState.YearOfPlenty;

            Debug.Log(
                $"{player.Name} played Year of Plenty. " +
                "Choose 2 resources.");

            gameUI.ShowYearOfPlenty();

            RefreshUI();
            return;
        }

        if (card.Type == DevelopmentCardType.Monopoly)
        {
            monopolyResourceSelected = false;

            CurrentState = TurnState.Monopoly;

            Debug.Log(
                $"{player.Name} played Monopoly. " +
                "Choose a resource type.");

            gameUI.ShowMonopoly();

            RefreshUI();
            return;
        }

        RefreshUI();
    }

    public void SelectYearOfPlentyResource(ResourceType resourceType)
    {
        if (CurrentState != TurnState.YearOfPlenty)
            return;

        Player player = CurrentPlayer;

        player.AddResource(resourceType, 1);

        yearOfPlentyResourcesRemaining--;

        Debug.Log(
            $"{player.Name} received 1 {resourceType} " +
            $"from Year of Plenty. " +
            $"{yearOfPlentyResourcesRemaining} choice(s) remaining.");

        if (yearOfPlentyResourcesRemaining <= 0)
        {
            yearOfPlentyResourcesRemaining = 0;

            CurrentState = TurnState.Building;

            gameUI.HideYearOfPlenty();

            Debug.Log("Year of Plenty finished.");
        }

        RefreshUI();
    }

    private void UpdateLargestArmy()
    {
        Player currentHolder = null;

        foreach (Player player in Players)
        {
            if (player.HasLargestArmy)
            {
                currentHolder = player;
                break;
            }
        }

        // Nobody currently has Largest Army.
        if (currentHolder == null)
        {
            Player newHolder = null;
            int highestKnights = 2;

            foreach (Player player in Players)
            {
                if (player.KnightsPlayed > highestKnights)
                {
                    highestKnights = player.KnightsPlayed;
                    newHolder = player;
                }
            }

            if (newHolder != null)
            {
                newHolder.HasLargestArmy = true;
                newHolder.VictoryPoints += 2;

                Debug.Log(
                    $"{newHolder.Name} now has the Largest Army " +
                    $"with {newHolder.KnightsPlayed} Knights.");

                Instance.RefreshUI();
                Instance.CheckForWinner();
            }

            return;
        }

        // Current holder keeps Largest Army unless
        // another player has strictly more Knights.
        Player newHolderAfterTransfer = currentHolder;

        foreach (Player player in Players)
        {
            if (player == currentHolder)
                continue;

            if (player.KnightsPlayed >
                currentHolder.KnightsPlayed)
            {
                newHolderAfterTransfer = player;
            }
        }

        // Nobody beat the current holder.
        if (newHolderAfterTransfer == currentHolder)
            return;

        // Transfer Largest Army.
        currentHolder.HasLargestArmy = false;
        currentHolder.VictoryPoints -= 2;

        newHolderAfterTransfer.HasLargestArmy = true;
        newHolderAfterTransfer.VictoryPoints += 2;

        Debug.Log(
            $"{newHolderAfterTransfer.Name} took the Largest Army " +
            $"with {newHolderAfterTransfer.KnightsPlayed} Knights.");
    }

    public void RoadBuildingRoadPlaced()
    {
        roadBuildingRoadsRemaining--;

        Debug.Log(
            $"Road Building road placed. " +
            $"{roadBuildingRoadsRemaining} road(s) remaining.");

        if (roadBuildingRoadsRemaining <= 0)
        {
            roadBuildingRoadsRemaining = 0;

            CurrentState = TurnState.Building;

            Debug.Log("Road Building finished.");
        }

        RefreshUI();
    }

    public void SelectMonopolyResource(ResourceType resourceType)
    {
        if (CurrentState != TurnState.Monopoly)
            return;

        if (monopolyResourceSelected)
            return;

        monopolyResourceSelected = true;

        Player player = CurrentPlayer;
        int totalStolen = 0;

        foreach (Player otherPlayer in Players)
        {
            if (otherPlayer == player)
                continue;

            int amount = otherPlayer.Resources[resourceType];

            if (amount <= 0)
                continue;

            otherPlayer.SpendResource(resourceType, amount);

            totalStolen += amount;

            Debug.Log(
                $"{otherPlayer.Name} gave {amount} {resourceType} " +
                $"to {player.Name} because of Monopoly.");
        }

        if (totalStolen > 0)
        {
            player.AddResource(resourceType, totalStolen);
        }

        Debug.Log(
            $"{player.Name} received {totalStolen} {resourceType} " +
            "from Monopoly.");

        CurrentState = TurnState.Building;

        gameUI.HideMonopoly();

        RefreshUI();
    }

    public bool TryBankTrade(
        Player player,
        ResourceType giveResource,
        ResourceType receiveResource)
    {
        if (giveResource == receiveResource)
        {
            Debug.Log(
                "Bank trade failed: you cannot trade a resource for itself.");

            return false;
        }

        int rate = player.GetBankTradeRate(giveResource);

        if (!player.CanAfford(giveResource, rate))
        {
            Debug.Log(
                $"Player {player.Name} cannot trade with the bank. " +
                $"They need {rate} {giveResource}.");

            return false;
        }

        player.SpendResource(giveResource, rate);
        player.AddResource(receiveResource, 1);

        Debug.Log(
            $"Player {player.Name} traded {rate} {giveResource} " +
            $"for 1 {receiveResource} with the bank.");

        RefreshUI();

        return true;
    }
}