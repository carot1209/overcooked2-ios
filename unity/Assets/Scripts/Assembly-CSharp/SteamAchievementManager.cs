using Steamworks;

public class SteamAchievementManager : AchievementManager
{
	private AppId_t m_appId;

	protected Callback<UserStatsReceived_t> m_userStatsRecievedResult;

	protected Callback<UserStatsStored_t> m_userStatsStoredResult;

	protected Callback<UserAchievementStored_t> m_achievementResult;

	public override void Init()
	{
	}

	private void OnUserStatsReceived(UserStatsReceived_t param)
	{
	}

	private void OnUserStatsStored(UserStatsStored_t param)
	{
	}

	private void OnAchievementStored(UserAchievementStored_t param)
	{
	}

	protected override void Unlock(int trophyId)
	{
	}
}
