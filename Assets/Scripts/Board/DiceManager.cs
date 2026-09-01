using UnityEngine;

public class DiceManager : MonoBehaviour
{
    public static DiceManager Instance;

    public int LastRoll { get; private set; }

    public bool HasRolledThisTurn { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public int RollDice()
    {
        if (HasRolledThisTurn)
            return LastRoll;

        int die1 = Random.Range(1, 7);
        int die2 = Random.Range(1, 7);

        LastRoll = die1 + die2;
        HasRolledThisTurn = true;

        if (LastRoll == 7)
        {
            Debug.Log("Rolled 7! Move the robber.");

            GameManager.Instance.BeginRobberPhase();
        }
        else
        {
            GameManager.Instance.BeginBuildingPhase();

            ResourceManager.Instance.DistributeResources(LastRoll);
        }

        Debug.Log($"Rolled {die1} + {die2} = {LastRoll}");

        return LastRoll;
    }

    public void NewTurn()
    {
        HasRolledThisTurn = false;
    }

    public void RollButton()
    {
        RollDice();

        GameManager.Instance.RefreshUI();
    }
}