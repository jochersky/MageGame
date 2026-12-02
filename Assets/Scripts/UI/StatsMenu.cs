using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatsMenu : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI runStatsText;
    [SerializeField] private TextMeshProUGUI miscStatsText;
    
    public void Load(ref SaveSystem.SaveData data)
    {
        GameSaveData profileData = data.gameSaveData;
        
        // TODO: save these values at the end of a run
        
        runStatsText.text = "";
        runStatsText.text += $"~ Attempted: {profileData.attemptedRuns}\n";
        runStatsText.text += "~ Successful: \n";
        runStatsText.text += $"   * Warden: {profileData.wardenSuccesses}\n";
        runStatsText.text += $"   * Pyromancer: {profileData.pyromancerSuccesses}\n";
        runStatsText.text += $"   * Hound: {profileData.houndSuccesses}\n";
        runStatsText.text += $"~ Embers deposited: {profileData.totalEmbersDeposited}\n";
        runStatsText.text += $"~ Total time: {GetFormattedTime(profileData.totalPlayTime)}\n";
        
        miscStatsText.text = "";
        miscStatsText.text += $"~ Enemies Slain: {profileData.totalEnemiesSlain}\n";
        miscStatsText.text += $"~ Damage Taken: {profileData.totalDamageTaken}\n";
        miscStatsText.text += $"~ Money Collected: {profileData.totalMoneyCollected}\n";
        miscStatsText.text += $"~ Money Spent: {profileData.totalMoneySpent}\n"; 
        miscStatsText.text += $"~ Wishes Made: {profileData.totalWishesMade}\n";
    }

    private string GetFormattedTime(float time)
    {
        int roundedSeconds = (int)time;
        int mins = (int)roundedSeconds / 60;
        int hours = mins / 60;
        roundedSeconds -= mins * 60;
        mins -= hours * 60;
        // hours:mins:roundedSeconds -> 00:00:00.00
        return $"{(hours > 0 ? hours + ":" : "")}{(mins < 10 ? "0" + mins + ":" : mins + ":")}{(roundedSeconds < 10 ? "0" + roundedSeconds : roundedSeconds)}";
    }
}
