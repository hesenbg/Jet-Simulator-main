using System;
using System.Collections.Generic;
using UnityEngine;

public class LobbyUI : MonoBehaviour
{
    [Header("Instances")]
    [SerializeField] LobbyLogic lobby;

    [Header("UI Components")]
    [SerializeField] RectTransform RedTeamNameParent;
    [SerializeField] RectTransform BlueTeamNameParent;

    [SerializeField] List<LobbySlot> RedTeamSlots;
    [SerializeField] List<LobbySlot> BlueTeamSlots;

    bool HasGameStarted;

    private void Start()
    {
        lobby = GetComponent<LobbyLogic>();

        GameEvent_Data.Instance.OnLocalPlayerJoined += OnJoined;

        RedTeamSlots.Clear();
        RedTeamSlots.AddRange(RedTeamNameParent.GetComponentsInChildren<LobbySlot>(true));

        BlueTeamSlots.Clear();
        BlueTeamSlots.AddRange(BlueTeamNameParent.GetComponentsInChildren<LobbySlot>(true));
    }

    private void OnJoined()
    {
        HasGameStarted = true;
    }

    private void UpdateSides()
    {
        // blue side
        int i = 0;
        foreach (var pair in lobby.BlueSide)
        {
            if (i >= BlueTeamSlots.Count)
                break;

            BlueTeamSlots[i].EnableData(pair.Value.Name.ToString(), pair.Value.IsReady ? "Ready" : "Not Ready");
            i++;
        }

        for (; i < BlueTeamSlots.Count; i++)
            BlueTeamSlots[i].EnableEmpty();

        // red side
        int y = 0;
        foreach (var pair in lobby.RedSide)
        {
            if (y >= RedTeamSlots.Count)
                break;

            RedTeamSlots[y].EnableData(pair.Value.Name.ToString(), pair.Value.IsReady ? "Ready" : "Not Ready");
            y++;
        }

        for (; y < RedTeamSlots.Count; y++)
            RedTeamSlots[y].EnableEmpty();
    }

    private void FixedUpdate()
    {
        if (HasGameStarted)
            UpdateSides();
    }
}