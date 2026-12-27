class FocusUpgradeController : UpgradeControllerBase
{
    public override void Initialize()
    {
        base.Initialize();
        _upgradeEnum = UpgradeEnums.FocusUpgrade;
    }
}
