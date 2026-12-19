namespace Advize_PlantEasily;

using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using static ModContext;
using static ModUtils;

[HarmonyPatch]
static class InteractPatches
{
    // A pick is confirmed asynchronously by the pickable's owner, and may never be (already picked, no access).
    // Entries expire so that a later pick by another player cannot trigger a replant paid from our inventory.
    private const float ReplantIntentLifetime = 5f;
    private static readonly Dictionary<int, float> _replantIntents = [];

    private static void RememberReplantIntent(Pickable pickable) => _replantIntents[pickable.GetInstanceID()] = Time.time + ReplantIntentLifetime;

    private static bool ConsumeReplantIntent(Pickable pickable)
    {
        int id = pickable.GetInstanceID();
        return _replantIntents.TryGetValue(id, out float expiry) && _replantIntents.Remove(id) && Time.time <= expiry;
    }

    private static void DropExpiredReplantIntents()
    {
        if (_replantIntents.Count == 0) return;

        List<int> expired = null;
        foreach (KeyValuePair<int, float> kvp in _replantIntents)
        {
            if (Time.time > kvp.Value)
                (expired ??= []).Add(kvp.Key);
        }
        expired?.ForEach(id => _replantIntents.Remove(id));
    }

    [HarmonyPatch(typeof(Player), nameof(Player.Interact))]
    static void Prefix(Player __instance, GameObject go, bool hold, bool alt)
    {
        if (!config.ModActive || (!config.EnableBulkHarvest && !config.ReplantOnHarvest) || __instance.InAttack() || __instance.InDodge() || (hold && Time.time - __instance.m_lastHoverInteractTime < 0.2f))
            return;

        if (go.GetComponentInParent<Interactable>() is not Interactable interactable)
            return;

        DropExpiredReplantIntents();

        if (config.ReplantOnHarvest && interactable is Pickable pickable)
        {
            string prefabName = Utils.GetPrefabName(pickable.gameObject);

            if (ReplantDB.Registry.ContainsKey(prefabName))
                RememberReplantIntent(pickable);
        }

        if (!config.EnableBulkHarvest || (!ZInput.GetKey(config.KeyboardHarvestModifierKey, false) && !alt))
            return;

        if (interactable is not Pickable && interactable is not Beehive)
            return;

        foreach (Interactable extraInteractable in FindResourcesInRadius(go))
        {
            if (config.ReplantOnHarvest && extraInteractable is Pickable extraPickable)
            {
                string pickablePrefabName = Utils.GetPrefabName(extraPickable.gameObject);

                if (ReplantDB.Registry.ContainsKey(pickablePrefabName))
                    RememberReplantIntent(extraPickable);
            }

            extraInteractable.Interact(__instance, hold, alt);
        }
    }

    [HarmonyPatch(typeof(Pickable), nameof(Pickable.SetPicked))]
    static void Prefix(Pickable __instance, bool picked)
    {
        if (!config.ModActive || !config.ReplantOnHarvest || _replantIntents.Count == 0 || !picked || !ConsumeReplantIntent(__instance))
            return;

        string plantPrefabKey = GetReplantPrefabKey(__instance);

        if (!ReplantDB.Registry.TryGetValue(plantPrefabKey, out ReplantDB replantEntry))
            return;

        if (!PrefabRefs.TryGetValue(replantEntry.PlantName, out GameObject prefab))
            return;

        Player player = Player.m_localPlayer;
        Piece piece = prefab.GetComponent<Piece>();

        if (!player.HaveRequirements(piece, Player.RequirementMode.CanBuild) && !player.m_noPlacementCost)
            return;

        PlacementController.PlacePiece(player, __instance.gameObject, piece.gameObject);
        player.ConsumeResources(piece.m_resources, 0);
    }
}
