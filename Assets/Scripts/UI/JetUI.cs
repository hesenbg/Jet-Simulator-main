using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class JetUI : MonoBehaviour
{
    [Header("Conditions")]
    [SerializeField] TextMeshProUGUI JetSpeed;

    [SerializeField] TextMeshProUGUI JetAltitute;

    [SerializeField] TextMeshProUGUI GForce;

    [SerializeField] TextMeshProUGUI AOA;

    [SerializeField] TextMeshProUGUI AfterburnerReady;

    [SerializeField] TextMeshProUGUI FlaresReady;

    [Header("Lock system")]
    [SerializeField] RectTransform CenterLock;

    [SerializeField] RectTransform TargetLock;

    [SerializeField] Color BaseTargetLockColor;

    [SerializeField] Color LockedTargetColor;

    [SerializeField] Image TargetLockImage;

    [Header("Player propeties")]
    [SerializeField] Canvas PlayerNames;
    [SerializeField] RectTransform NamePrefab;

    Dictionary<Transform, RectTransform> NameTags = new Dictionary<Transform, RectTransform>();

    [Header("Radar")]
    [SerializeField] GameObject JetIconParent;

    [SerializeField] GameObject JetIconPrefab;

    [SerializeField] float Scale;

    [SerializeField] float MaxDistanceBetweenIcons;

    [SerializeField] Dictionary<Transform, RectTransform> JetIcons = new Dictionary<Transform, RectTransform>();

    public float AngleOffset;

    private void Start()
    {
        GameEvent_Data.Instance.OnPlayerDespawn += OnPlayerLeft;

        GameEvent_Data.Instance.OnPlayerSpawned += OnPlayerJoined;
    }

    private void OnDestroy()
    {
        if (GameEvent_Data.Instance == null)
            return;

        GameEvent_Data.Instance.OnPlayerDespawn -= OnPlayerLeft;

        GameEvent_Data.Instance.OnPlayerSpawned -= OnPlayerJoined;
    }

    public void EnableUI()
    {
        gameObject.SetActive(true);
    }

    public void DisableUI()
    {
        gameObject.SetActive(false);
    }

    private void OnPlayerLeft(Transform transform, bool IsLocal)
    {
        if (JetIcons.TryGetValue(transform, out RectTransform JetIcon))
        {
            Destroy(JetIcon.gameObject);

            JetIcons.Remove(transform);
        }

        if (NameTags.TryGetValue(transform, out RectTransform NameTag))
        {
            Destroy(NameTag.gameObject);

            NameTags.Remove(transform);
        }
    }

    private void OnPlayerJoined(Transform transform, bool IsLocal)
    {
        if (JetIcons.ContainsKey(transform))
            return;

        RectTransform JetIconTransform = Instantiate(JetIconPrefab, JetIconParent.transform).GetComponent<RectTransform>();
        JetIcons.Add(transform, JetIconTransform);
    }

    private void UpdateJetConditions()
    {
        if (GameEvent_Data.Instance.JetData == null || GameEvent_Data.Instance.CurrentPhase != GamePhase.InGame)
            return;

        JetSpeed.text = Mathf.RoundToInt(GameEvent_Data.Instance.JetData.GetSpeed).ToString() + " km/h";

        JetAltitute.text = Mathf.RoundToInt(GameEvent_Data.Instance.JetData.GetAltitute).ToString() + " m";

        GForce.text = GameEvent_Data.Instance.JetData.GetGForce.ToString("F1") + " G";

        AOA.text = GameEvent_Data.Instance.JetData.GetAOA.ToString("F1") + "°";

        AfterburnerReady.text = GameEvent_Data.Instance.GetJetParameters().CurrentAfterburnerState.ToString();
    }

    private void UpdateLockSystemUI()
    {
        if (GameEvent_Data.Instance.GetLockedJet == null)
        {
            TargetLock.gameObject.SetActive(false);
            return;
        }

        if (GameEvent_Data.Instance.GetLockedJet.State == LockState.NoLock || GameEvent_Data.Instance.GetLockedJet == null)
        {
            TargetLockImage.color = BaseTargetLockColor;
            return;
        }
        else if (GameEvent_Data.Instance.GetLockedJet.State == LockState.Locked)
        {
            TargetLockImage.color = LockedTargetColor;
        }

        TargetLockImage.color = GameEvent_Data.Instance.GetLockedJet.State == LockState.Locked ? LockedTargetColor : BaseTargetLockColor;

        LockState state = GameEvent_Data.Instance.GetLockedJet.State;

        if (state == LockState.Locked || state == LockState.Locking)
            TargetLock.gameObject.SetActive(true);

        else
        {
            TargetLock.gameObject.SetActive(false);
            return;
        }

        Vector3 screenPos = Camera.main.WorldToScreenPoint(GameEvent_Data.Instance.GetLockedJet.transform.position);

        screenPos.z = 0;

        TargetLock.gameObject.SetActive(true);
        TargetLock.position = screenPos;
    }

    private void UpdateJetIcons()
    {
        Transform local = GameEvent_Data.Instance.GetLocalTransform();
        foreach (Transform tr in GameEvent_Data.Instance.PlayerInstances)
        {
            if (tr == null || !JetIcons.TryGetValue(tr, out RectTransform rt))
                continue;

            Vector2 offset = new Vector2(
                (tr.position.x - local.position.x) / Scale,
                (tr.position.z - local.position.z) / Scale
            );
            if (offset.magnitude > MaxDistanceBetweenIcons)
                offset = offset.normalized * MaxDistanceBetweenIcons;

            rt.localPosition = offset;
            rt.localRotation = Quaternion.Euler(0, 0, -tr.eulerAngles.y + AngleOffset);
        }
    }

    private void UpdateJetNames()
    {
        Transform local = GameEvent_Data.Instance.GetLocalTransform();
        Camera cam = Camera.main;

        foreach (Transform tr in GameEvent_Data.Instance.PlayerInstances)
        {
            if (tr == null || tr == local)
                continue;

            if (tr.parent == null || !tr.parent.TryGetComponent(out NetworkedPlayer player))
                continue;

            if (!NameTags.TryGetValue(tr, out RectTransform nameTag))
            {
                nameTag = Instantiate(NamePrefab, PlayerNames.transform);
                NameTags.Add(tr, nameTag);
            }

            TextMeshProUGUI nameText = nameTag.GetComponentInChildren<TextMeshProUGUI>();

            if (nameText.text != player.PlayerName)
                nameText.text = player.PlayerName;

            Vector3 screenPos = cam.WorldToScreenPoint(tr.position);

            if (screenPos.z <= 0)
            {
                nameTag.gameObject.SetActive(false);
                continue;
            }

            nameTag.gameObject.SetActive(true);
            screenPos.z = 0;
            nameTag.position = screenPos;
        }
    }

    private void Update()
    {
        UpdateLockSystemUI();

        UpdateJetConditions();

        UpdateJetIcons();

        UpdateJetNames();
    }
}