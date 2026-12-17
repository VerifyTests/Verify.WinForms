public static class ModuleInit
{
    #region enable

    [ModuleInitializer]
    public static void Init() =>
        VerifyWinForms.Initialize();

    #endregion

    [ModuleInitializer]
    public static void InitOther()
    {
        VerifierSettings.AddExtraSettings(_ => _.OmitTrailingIndentSpace = true);
        VerifierSettings.UniqueForRuntime();
        VerifierSettings.UseSsimForPng();
        VerifierSettings.InitializePlugins();
    }
}
