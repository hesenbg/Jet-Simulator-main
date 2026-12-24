using TMPro;
using UnityEngine;

public class DeadScreenUI : MonoBehaviour
{
    [SerializeField] Settings data;

    [SerializeField] RectTransform fill;

    [SerializeField] TextMeshProUGUI Eliminated;

    [SerializeField] TextMeshProUGUI Distance;

    [SerializeField] TextMeshProUGUI Damage;

    [SerializeField] float MinFill;

    [SerializeField] float MaxFill;

    private float respawnTimer;

    private void OnEnable()
    {
        ResetTimer();
    }

    private void Update()
    {
        respawnTimer = Mathf.Max(0f, respawnTimer - Time.deltaTime);

        float progress = 1f - Mathf.Clamp01(respawnTimer / data.RespawnTime);

        fill.offsetMax = new Vector2(-Mathf.Lerp(MinFill, MaxFill, progress), fill.offsetMax.y);

        Eliminated.text = GameEvent_Data.Instance.LastDeathData.Eliminated;

        Distance.text = GameEvent_Data.Instance.LastDeathData.Distance.ToString() + "km";

        Damage.text = GameEvent_Data.Instance.LastDeathData.Damage.ToString();
    }

    public void Respawn()
    {
        if (respawnTimer > 0f)
            return;

        GameEvent_Data.Instance.SpawnPlayer();

        ResetTimer();
    }

    private void ResetTimer()
    {
        respawnTimer = data.RespawnTime;

        fill.offsetMax = new Vector2(-MinFill, fill.offsetMax.y);
    }

}