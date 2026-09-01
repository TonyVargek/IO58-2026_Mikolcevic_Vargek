using System.Collections.Generic;
using UnityEngine;

public class LongestRoadManager : MonoBehaviour
{
    public static LongestRoadManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void Recalculate()
    {
        foreach (Player player in GameManager.Instance.Players)
        {
            player.LongestRoadLength = CalculateLongestRoad(player);
        }

        UpdateLongestRoadHolder();
    }

    private int CalculateLongestRoad(Player player)
    {
        int longest = 0;

        foreach (HexEdge edge in FindObjectsByType<HexEdge>())
        {
            if (edge.Road == null || edge.Road.Owner != player)
                continue;

            int lengthFromA = SearchRoad(
                edge,
                player,
                edge.A,
                new HashSet<HexEdge>());

            int lengthFromB = SearchRoad(
                edge,
                player,
                edge.B,
                new HashSet<HexEdge>());

            longest = Mathf.Max(
                longest,
                lengthFromA,
                lengthFromB);
        }

        return longest;
    }

    private int SearchRoad(
        HexEdge edge,
        Player player,
        HexVertex vertex,
        HashSet<HexEdge> visited)
    {
        if (edge.Road == null || edge.Road.Owner != player)
            return 0;

        if (visited.Contains(edge))
            return 0;

        visited.Add(edge);

        // An opponent's settlement breaks the road.
        if (vertex.Settlement != null &&
            vertex.Settlement.Owner != player)
        {
            return 1;
        }

        int longest = 0;

        foreach (HexEdge nextEdge in vertex.Edges)
        {
            if (nextEdge == edge)
                continue;

            if (nextEdge.Road == null ||
                nextEdge.Road.Owner != player)
                continue;

            HexVertex nextVertex =
                nextEdge.A == vertex
                    ? nextEdge.B
                    : nextEdge.A;

            int length = SearchRoad(
                nextEdge,
                player,
                nextVertex,
                new HashSet<HexEdge>(visited));

            longest = Mathf.Max(longest, length);
        }

        return 1 + longest;
    }

    private void UpdateLongestRoadHolder()
    {
        Player currentHolder = null;

        foreach (Player player in GameManager.Instance.Players)
        {
            if (player.HasLongestRoad)
            {
                currentHolder = player;
                break;
            }
        }

        // Nobody currently has Longest Road.
        if (currentHolder == null)
        {
            Player firstHolder = null;
            int longest = 4;

            foreach (Player player in GameManager.Instance.Players)
            {
                if (player.LongestRoadLength > longest)
                {
                    longest = player.LongestRoadLength;
                    firstHolder = player;
                }
            }

            if (firstHolder != null)
            {
                firstHolder.HasLongestRoad = true;
                firstHolder.VictoryPoints += 2;

                Debug.Log(
                    $"{firstHolder.Name} now has the Longest Road " +
                    $"with {firstHolder.LongestRoadLength} roads.");
                
                GameManager.Instance.CheckForWinner();
            }

            return;
        }

        // Current holder keeps the card unless someone has a strictly
        // longer road.
        Player newHolder = currentHolder;

        foreach (Player player in GameManager.Instance.Players)
        {
            if (player == currentHolder)
                continue;

            if (player.LongestRoadLength >
                currentHolder.LongestRoadLength)
            {
                newHolder = player;
            }
        }

        // Nobody beat the current holder.
        if (newHolder == currentHolder)
            return;

        // Transfer the card.
        currentHolder.HasLongestRoad = false;
        currentHolder.VictoryPoints -= 2;

        newHolder.HasLongestRoad = true;
        newHolder.VictoryPoints += 2;

        Debug.Log(
            $"{newHolder.Name} took the Longest Road " +
            $"with {newHolder.LongestRoadLength} roads.");
        
        GameManager.Instance.CheckForWinner();
    }
}