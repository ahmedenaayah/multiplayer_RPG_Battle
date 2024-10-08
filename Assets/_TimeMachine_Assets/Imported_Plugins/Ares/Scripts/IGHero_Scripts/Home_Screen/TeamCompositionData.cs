using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "TeamCompositionData", menuName = "IGHero/TeamData")]
/// <summary>Represents a team composition data object.</summary>

public class TeamCompositionData : ScriptableObject
{
    [SerializeField] private List<TeamInfo> teamInfos = new List<TeamInfo>();
    [SerializeField] private TeamData[] teamData;

    public TeamData[] TeamDatas => teamData;
    public List<TeamInfo> TeamInfos => teamInfos;

    /// <summary>Represents a team in a game.</summary>
    public enum Team
    {
        FullIgHeroTeam, AmnesiaAgents, TigerTeam, ComBaTTeam, MissingMacro, DendroDisappeared, NeutroNowhere, None
    }

    /// <summary>Adds a team to the list of team infos.</summary>
    /// <param name="teamInfo">The team info to add.</param>
    public void SetTeam(TeamInfo teamInfo)
    {
        teamInfos.Add(teamInfo);
    }
    [System.Serializable]
    /// <summary>Represents a team's data.</summary>
    public class TeamData
    {
        [SerializeField] private int heroID;
        [SerializeField] private Sprite heroImage;
        [SerializeField] private Sprite heroDarkImage;
        [SerializeField] private Sprite heroIcon;
        [SerializeField] private Sprite heroDarkIcon;

        public int HeroID => heroID;
        public Sprite HeroImage => heroImage;
        public Sprite HeroDarkImage => heroDarkImage;
        public Sprite HeroIcon => heroIcon;
        public Sprite HeroDarkIcon => heroDarkIcon;
    }
    [System.Serializable]
    /// <summary>Represents information about a team.</summary>
    public class TeamInfo
    {
        [SerializeField] private int teamID;
        [SerializeField] private Sprite teamIcon;
        [SerializeField] private Sprite batch;

        [SerializeField] private string teamName;
        public Team team;
        [SerializeField] private string teamDescription;
        [SerializeField] private string heroesExcludeDescription;
        [SerializeField] private List<int> heroesExclude;
        [SerializeField] private int finalBossVillainId;
        [SerializeField] private List<int> maxVillainOccuranceIds;

        /// <summary>Initializes a new instance of the TeamInfo class.</summary>
        /// <param name="teamID">The ID of the team.</param>
        /// <param name="teamName">The name of the team.</param>
        /// <param name="teamDescription">The description of the team.</param>
        /// <param name="heroesExcludeDescription">The description of the heroes excluded from the team.</param>
        /// <param name="heroesExclude">The list of IDs of the heroes excluded from the team.</param>
        /// <param name="finalBossVillainId">The ID of the final boss villain.</param>
        /// <param name="maxVillainOccuranceIds">The list of IDs of the villains
        public TeamInfo(int teamID, string teamName, string teamDescription, string heroesExcludeDescription, List<int> heroesExclude, int finalBossVillainId, List<int> maxVillainOccuranceIds)
        {
            this.teamName = teamName;
            this.teamDescription = teamDescription;
            this.heroesExcludeDescription = heroesExcludeDescription;
            this.heroesExclude = heroesExclude;
            this.finalBossVillainId = finalBossVillainId;
            this.maxVillainOccuranceIds = maxVillainOccuranceIds;
            this.teamID = teamID;
        }

        public string TeamName => teamName;
        public string TeamDescription => teamDescription;
        public string HeroesExcludeDescription => heroesExcludeDescription;
        public List<int> HeroesExclude => heroesExclude;
        public int FinalBossVillainId => finalBossVillainId;
        public List<int> MaxVillainOccuranceIds => maxVillainOccuranceIds;

        public int TeamID => teamID;

        public Sprite Batch => batch;
        public Sprite TeamIcon => teamIcon;
    }

}
