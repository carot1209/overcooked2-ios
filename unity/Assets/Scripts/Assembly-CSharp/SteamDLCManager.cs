using System.Collections.Generic;
using Steamworks;

public class SteamDLCManager : DLCManagerBase
{
	private AppId_t m_appId;

	private HashSet<AppId_t> m_allDlcIds = new HashSet<AppId_t>();

	protected Callback<DlcInstalled_t> m_dlcInstalledCallback;

	private void Awake()
	{
	}

	protected override void Initialise()
	{
		base.Initialise();
		m_playerManager.EngagementChangeCallback += OnEngagementChanged;
	}

	protected override void Cleanup()
	{
		m_playerManager.EngagementChangeCallback -= OnEngagementChanged;
	}

	public override bool ShowDLCStorePage(DLCFrontendData data)
	{
		return false;
	}

	public override void RefreshDLC()
	{
		base.RefreshDLC();
		if (DLCManagerBase.DLCUpdatedEvent != null)
		{
			DLCManagerBase.DLCUpdatedEvent();
		}
	}

	private void OnDlcInstalled(DlcInstalled_t param)
	{
		RefreshDLC();
	}

	private void OnEngagementChanged(EngagementSlot slot, GamepadUser userBefore, GamepadUser userAfter)
	{
		if (slot == EngagementSlot.One && userBefore == null && userAfter != null)
		{
			RefreshDLC();
		}
	}
}
